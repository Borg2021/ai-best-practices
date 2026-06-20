# Changelog

所有版本变更记录遵循 [Conventional Commits](https://www.conventionalcommits.org/zh-hans/) 规范。

## [Unreleased]

### feat
- 初始化项目结构与 AI 上下文文件
- 新增堆垛机任务调度子系统（TaskScheduler）
- 新增 WMS 任务接入（RabbitMQ 消费）
- 新增 PLC 通信驱动抽象层（IPlcDriver）

### docs
- 新增需求规格说明（FR-01 ~ FR-06）
- 新增系统架构设计文档
- 新增数据库设计（ER 图 + 6 张表）
- 新增 API 接口设计（OpenAPI 3.0）
- 新增核心状态机设计（6 状态 16 转移规则）

---

## 版本说明
- `feat`: 新功能
- `fix`: Bug 修复
- `refactor`: 重构（不改变功能）
- `docs`: 文档变更
- `test`: 测试相关
- `chore`: 构建/工具链变更
