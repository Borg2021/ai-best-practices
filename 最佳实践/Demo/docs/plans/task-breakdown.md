# 任务拆解清单 — Sprint 2 详情

## TS-01：TaskEntity + 枚举（2h）

### 子任务
1. 创建 `src/backend/Models/Domain/TaskEntity.cs`（Task + Stacker 实体）
2. 创建 `src/backend/Models/Enums/TaskEnums.cs`（TaskType / TaskPriority / TaskStatus / StackerMode / StackerStatus）
3. 字段与 `docs/design/database.md` 对齐

### 验收标准
- TaskEntity 包含所有字段，状态默认 Queued
- 枚举值与状态机定义一致
- 中文 XML 注释覆盖所有 public 成员

---

## TS-02：IPlcDriver 接口（4h）

### 子任务
1. 创建 `src/backend/Services/PlcDrivers/IPlcDriver.cs`
2. 定义 ConnectAsync / ReadStatusAsync / SendCommandAsync
3. 创建 PlcStatus record 和 PlcCommand record

### 验收标准
- 接口不依赖任何具体协议
- PlcStatus 包含所有轮询字段

---

## TS-03：TaskSchedulerService（12h）

### 子任务
1. AssignAndExecuteAsync 核心方法
2. 最近原则 + 同巷道优先排序
3. SemaphoreSlim 并发锁
4. 3 次重试逻辑（MAX_RETRY_COUNT + RETRY_DELAY_MS 常量）
5. CancellationToken 支持
6. SameAisle / Distance 辅助函数

### 验收标准
- 通过 8 个单元测试
- 状态全部通过 TransitionTo 而非直接赋值
- 异常全部带 ILogger 日志

---

## TS-04：TaskController（4h）

### 子任务
1. POST /api/tasks — 参数校验 + 枚举解析 + 调用 Service
2. GET /api/tasks/{id} — 查询任务详情
3. POST /api/tasks/{id}/cancel — 取消 Queued 任务
4. TaskCreateRequest DTO（DataAnnotation 校验）

### 验收标准
- Controller 无业务逻辑
- 校验失败返回具体原因
- 取消仅限 Queued 状态
