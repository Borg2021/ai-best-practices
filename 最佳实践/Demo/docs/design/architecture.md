# 系统架构设计

## 整体架构

```
┌──────────────────────────────────────────────────────┐
│                    浏览器（Vue 3）                     │
│  Pinia stores → WebSocket 实时 ↔ SignalR             │
│  Pinia stores → HTTP CRUD ↔ Axios                    │
└──────┬──────────────────────────┬───────────────────┘
       │ HTTP REST + WebSocket    │
       ▼                          ▼
┌──────────────────────────────────────────────────────┐
│              ASP.NET Core 8 Web API                   │
│                                                      │
│  Controllers/           Middleware/                   │
│  ├─ TaskController      ├─ GlobalExceptionFilter      │
│  ├─ StackerController   ├─ JwtAuthMiddleware          │
│  ├─ AlertController     └─ RequestLogMiddleware       │
│  └─ UserController                                   │
│                                                      │
│  Services/                Models/                     │
│  ├─ TaskSchedulerService  ├─ Domain   (Task, Stacker) │
│  ├─ PathPlannerService    ├─ DTO      (record)        │
│  ├─ PlcDriverService      └─ Enum     (TaskStatus...) │
│  ├─ AlertService                                      │
│  ├─ PlcStatusPollingService    ← BackgroundService    │
│  └─ TaskIngestionService       ← RabbitMQ Consumer   │
│                                                      │
│  Data/                  Utils/                        │
│  └─ AppDbContext         └─ TimeWindowTable.cs        │
│                                                      │
│  Services/PlcDrivers/                                 │
│  ├─ IPlcDriver.cs                                     │
│  ├─ S7Driver.cs                                       │
│  └─ OpcUaDriver.cs                                    │
└────────┬──────────────────────────────────────────────┘
         │
    ┌────┴────┬──────────┬───────────┐
    ▼         ▼          ▼           ▼
  PostgreSQL  Redis    RabbitMQ    SignalR
  (任务/日志) (状态)   (WMS 通信)  (实时推送)
```

## 分层约定

| 层 | 职责 | 禁止 |
|----|------|------|
| Controller | 路由 + 参数校验 + 调用 Service | 直接访问 DbContext，写业务逻辑 |
| Service | 业务逻辑 + 事务管理 | 直接操作 Request/Response |
| Data | EF Core DbContext | 写业务逻辑 |
| Middleware | 全局异常拦截、JWT 鉴权、请求日志 | 写业务逻辑 |

## 数据流（以一次取货任务为例）

```
WMS ─→ RabbitMQ ─→ TaskIngestionService ─→ PostgreSQL（任务状态=Queued）
                                              │
TaskSchedulerService ◄────────────────────────┘（轮询取队列任务）
  │
  ├→ PathPlannerService（A* 计算路径 + 时间窗）
  │
  ├→ PlcDriverService（S7 下发移动指令）
  │     │
  │     └→ PLC 返回 Running → 更新 PostgreSQL
  │
  ├→ PlcStatusPollingService（500ms 轮询 PLC 状态）
  │     │
  │     ├→ Redis（写堆垛机状态 JSON）
  │     └→ SignalR Hub → 前端 WebSocket 实时刷新
  │
  └→ PLC 返回 Complete → 更新任务状态 → RabbitMQ → WMS
```

## JWT 认证流程

```
登录 → 验证账密 → 签发 Access Token(1h) + Refresh Token(7d, httpOnly cookie)
请求 → Authorization: Bearer {AccessToken}
      → JwtAuthMiddleware 验证签名 + 注入 ClaimsPrincipal
      → [Authorize(Roles="Admin")] 检查角色
过期 → /api/auth/refresh → 验证 Refresh Token → 签发新 Access Token
```

## 部署拓扑（Docker Compose）

```
┌──────────────────────────────────────────────────┐
│               Nginx (:80)                         │
│   /api/*  →  backend:5000                        │
│   /       →  frontend static files               │
└──────┬───────────────────────────────────────────┘
       │
  ┌────┴────────────────────────────┐
  │  Docker Compose                  │
  │  ├─ frontend  (nginx:alpine)     │
  │  ├─ backend   (mcr.microsoft.com/dotnet/aspnet:8.0)
  │  ├─ postgres  (postgres:16)      │
  │  ├─ redis     (redis:7.2)        │
  │  └─ rabbitmq  (rabbitmq:3.12-management)
  └──────────────────────────────────┘
```
