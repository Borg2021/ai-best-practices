# Sprint 计划 — 当前迭代

## Sprint 1：基础架构（7 月 1 日 — 7 月 14 日）

| 任务 | 负责人 | 估时 | 状态 |
|------|--------|------|------|
| 初始化项目结构 | — | 4h | ☐ |
| 创建 AI 上下文文件（CLAUDE.md + Cursor Rules） | — | 2h | ☐ |
| 搭建 .NET 后端骨架（分层 + EF Core + JWT） | — | 8h | ☐ |
| 搭建 Vue 前端骨架（Router + Pinia + Axios） | — | 8h | ☐ |
| Docker Compose 开发环境 | — | 4h | ☐ |
| 完成需求文档（requirements + use-cases + AC） | — | 6h | ☐ |
| 完成设计文档（architecture + database + api + core-model） | — | 8h | ☐ |

## Sprint 2：任务调度核心（7 月 15 日 — 7 月 28 日）

| 任务 | 负责人 | 估时 | 状态 |
|------|--------|------|------|
| TaskEntity + 枚举定义 | — | 2h | ☐ |
| IPlcDriver 接口 + S7Driver 实现 | — | 8h | ☐ |
| TaskSchedulerService（分配 + 重试 + 并发锁） | — | 12h | ☐ |
| TaskController（POST / GET / Cancel） | — | 4h | ☐ |
| RabbitMQ TaskIngestionService | — | 8h | ☐ |
| 单元测试（10 个测试用例） | — | 4h | ☐ |

## Sprint 3：手动控制 + 实时监控（7 月 29 日 — 8 月 11 日）

| 任务 | 负责人 | 估时 | 状态 |
|------|--------|------|------|
| StackerController（Command + Mode） | — | 6h | ☐ |
| 手动急停/回零/点动前/后端 | — | 8h | ☐ |
| PlcStatusPollingService（BackgroundService） | — | 8h | ☐ |
| SignalR Hub + 前端 WebSocket 看板 | — | 12h | ☐ |
| 操作日志（OperationLog） | — | 4h | ☐ |
| 集成测试 | — | 6h | ☐ |
