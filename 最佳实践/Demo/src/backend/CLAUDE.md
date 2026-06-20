# 后端子模块约定 — TaskScheduler

## 唯一入口
- `TaskSchedulerService.AssignAndExecuteAsync()` 是分配和执行的**唯一入口**
- 禁止在 Controller 或其他 Service 中直接修改 Task.Status
- 禁止绕过 SemaphoreSlim 直接操作任务队列

## 依赖边界
- 路径计算 → **只能**调 `PathPlannerService.CalculatePath()`，禁止手写算法
- PLC 通信 → **只能**走 `IPlcDriver` 接口，禁止直接 new S7Driver/OpcUaDriver
- 数据库 → 通过 DI 注入的 `AppDbContext`，禁止 new DbContext

## 并发约定
- 分配流程受 `_lock`（SemaphoreSlim(1,1)）保护
- 禁止在锁内做 IO 操作（网络、文件）
- 若需批量分配，先收集候选列表，释放锁后再逐个调用 PLC

## 变更时需同步更新
- `docs/design/architecture.md` — 如果新增 Service 或改变依赖关系
- `docs/design/core-model.md` — 如果状态机转移规则有变
- `CHANGELOG.md` — 每次 feat/fix 发布时
