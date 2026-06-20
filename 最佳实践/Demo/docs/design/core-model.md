# 堆垛机状态机设计

## 状态流转图

```mermaid
stateDiagram-v2
    [*] --> Idle : 系统启动

    Idle --> Running : 分配任务 (Guard: Auto模式 + 在线 + 无故障)
    Idle --> Idle : 待命

    Running --> Idle : 任务完成
    Running --> Paused : 暂停信号
    Running --> Error : 故障检测 (超时/超载/通信中断)
    Running --> EmergencyStop : 急停指令

    Paused --> Running : 恢复指令
    Paused --> Error : 故障检测
    Paused --> EmergencyStop : 急停指令

    Error --> Idle : 复位 (操作员确认)
    Error --> EmergencyStop : 急停指令

    EmergencyStop --> Idle : 回零完成
    EmergencyStop --> EmergencyStop : 禁止其他操作

    Idle --> Offline : 通信中断
    Running --> Offline : 通信中断
    Paused --> Offline : 通信中断
    Offline --> Idle : 通信恢复 + 状态一致
    Offline --> Error : 通信恢复 + 状态不一致
```

## 状态枚举

| 状态 | 值 | 说明 |
|------|-----|------|
| Idle | 0 | 空闲，等待任务 |
| Running | 1 | 执行任务中 |
| Paused | 2 | 暂停（可恢复） |
| Error | 3 | 故障（需复位） |
| EmergencyStop | 4 | 急停（需回零） |
| Offline | 5 | 通信中断 |

## 状态·操作矩阵

| 状态 | 允许的操作 | 禁止的操作 |
|------|-----------|-----------|
| Idle | 分配任务、点动、切换模式 | 急停（无意义）、回零（已在原点） |
| Running | 暂停、急停 | 点动、分配任务、切换模式 |
| Paused | 恢复、急停 | 点动、分配任务 |
| Error | 急停、复位 | 点动、分配任务、恢复 |
| EmergencyStop | 回零 | 除回零外的全部操作 |
| Offline | 检测重连 | 全部操作指令 |

## 守卫条件

| 转移 | 守卫条件 |
|------|----------|
| Idle → Running | `stacker.Mode == Auto` AND `stacker.IsOnline` AND `stacker.Status != Error` |
| Running → Idle | `task.Status == Completed` |
| Running → Paused | `signal.Type == Pause` AND `stacker.LoadWeight <= 500` |
| Paused → Running | `signal.Type == Resume` AND `stacker.IsOnline` |
| Running → Error | `plc.HeartbeatTimeout` OR `stacker.LoadWeight > 500` OR `plc.ErrorCode != 0` |
| Error → Idle | `user.Role == Admin` AND `resetConfirmed == true` |
| Running/Paused/Error → EmergencyStop | `command.Type == EmergencyStop` AND `user.Role == Admin` |
| EmergencyStop → Idle | `homeCompleted == true`（回零完成后） |
| * → Offline | `plc.HeartbeatTimeout > 3s`（连续 3 次无心跳） |
| Offline → Idle | `plc.IsOnline` AND `plc.Status == systemRecord.Status` |
| Offline → Error | `plc.IsOnline` AND `plc.Status != systemRecord.Status` |

## 状态变更方法

```csharp
// 状态机核心方法（禁止直接赋值 Status 字段）
public Stacker TransitionTo(StackerStatus newStatus, string reason, int userId)
{
    if (!IsValidTransition(CurrentStatus, newStatus))
        throw new InvalidTransitionException(CurrentStatus, newStatus, reason);

    // 检查守卫条件
    CheckGuard(newStatus);

    _currentStatus = newStatus;
    _statusChangedAt = DateTime.UtcNow;

    // 记录操作日志
    _operationLogs.Add(new OperationLog
    {
        Action = $"StatusChange",
        Description = $"{CurrentStatus} → {newStatus}，原因：{reason}",
        UserId = userId,
        Success = true
    });

    return this;
}
```

## 堆垛机限速规则

| 条件 | 限速 |
|------|------|
| 正常 | 100%（最高速 2 m/s） |
| 温度超限（仓库温度 20±5℃ 之外） | 50%（最高速 1 m/s） |
| 载重 > 300kg | 80%（最高速 1.6 m/s） |
| 急停恢复后首次运行 | 30%（最高速 0.6 m/s，持续 5s 后恢复） |
