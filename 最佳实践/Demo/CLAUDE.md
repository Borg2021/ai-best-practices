# 项目背景
本项目是 **堆垛机管理调度系统（StackerCraneMS）**，负责智能仓储中堆垛机的实时调度、路径规划、状态监控与异常告警。核心职责：接收 WMS 搬运任务 → 计算最优路径 → 下发 PLC 指令 → 监控执行状态 → 异常自动恢复。

## 技术栈
- 语言：TypeScript（前端）/ C# 12（后端）
- 框架：Vue 3.4 + ASP.NET Core 8 Web API
- 数据库：PostgreSQL 16 + Redis 7.2 缓存
- 消息队列：RabbitMQ 3.12
- 关键依赖：EF Core 8、Pinia 2.1、Element Plus 2.6、SignalR、Three.js 0.160
- 通信协议：Siemens S7、OPC UA、Modbus TCP（通过 PLC Connect SDK 抽象）

## 编码约定
- 前端：组件文件 PascalCase、函数/变量 camelCase、使用 `<script setup lang="ts">`
- 后端：类/方法 PascalCase、参数 camelCase、异步方法以 Async 结尾
- DTO 优先使用 record 定义
- 注释语言：中文
- **禁止**：any 类型（用 unknown）、空 catch、硬编码密钥、SQL 拼接、静默失败
- **禁止**：跨目录批量修改、擅自重构、混用风格
- 只改必须改的行，不自动格式化、不重排 import
- 文件放已有目录，kebab-case 命名
- 数据库操作必须通过 Service 层，Controller 禁止直接访问 DbContext
- 所有 API 返回统一格式：`{ code: int, message: string, data: T }`
- 详细规范见 docs/design/architecture.md
- 编码铁律见 docs/design/coding-principles.md

## 分层架构（后端）
```
Controller  →  仅做路由 + 参数校验，调用 Service
Service     →  业务逻辑 + 事务管理
Data        →  EF Core DbContext，只做数据访问
Models      →  Domain Model、DTO、枚举
Middleware  →  全局异常拦截、请求日志、JWT 鉴权
```
- Controller 不直接访问 Data 层
- Service 之间不循环依赖，公共逻辑抽到 Utils 或 core/common

## 堆垛机核心约束
- 堆垛机状态变更**必须**通过状态机流转，禁止直接修改 Status 字段
- 状态机定义见 docs/design/core-model.md，当前支持 6 个状态 16 条转移规则
- 下发给 PLC 的指令前**必须**校验当前状态是否允许该操作
- 指令下发后有超时检测（默认 30s），超时触发自动重试（最多 3 次）
- 多台堆垛机的路径计算共用同一张时间窗表，避免碰撞
- 与 PLC 通信的驱动代码只能修改 `src/backend/Services/PlcDrivers/` 目录下的文件

## 常用命令
- 还原依赖：前端 `cd src/frontend && npm ci` / 后端 `dotnet restore`
- 启动后端：`dotnet run --project src/backend`
- 启动前端：`cd src/frontend && npm run dev`
- 运行所有测试：`dotnet test`
- 运行单个测试文件：`dotnet test --filter "FullyQualifiedName~TaskSchedulerServiceTests"`
- 数据库迁移：`dotnet ef database update --project src/backend`
- Swagger 文档：启动后端后访问 `http://localhost:5000/swagger`
- 前端构建：`cd src/frontend && npm run build`

## 测试约定
- 单元测试放 `tests/unit/`，集成测试放 `tests/integration/`
- 测试函数命名：`test_<被测方法>_<场景>_<期望结果>`，场景用中文
- PLC 相关测试使用 `PlcSimulator`，不允许连接真实硬件
- 集成测试依赖 Docker 环境（PostgreSQL + Redis）

## 禁止事项
- ❌ 在 Controller 里写业务逻辑
- ❌ 直接 new DbContext（必须通过 DI 注入）
- ❌ 硬编码 IP 地址、端口、密码（统一走 appsettings.json 或环境变量）
- ❌ 在 `src/core/common/` 里放平台相关代码（那里只放前后端共享的类型定义）
- ❌ 在未经确认的情况下新增 NuGet 包或 npm 依赖
