# 🏗️ [YOUR_PROJECT_NAME] — [一句话描述]

> [一句话概括项目价值]

<!--
══════════════════════════ 使用说明 ══════════════════════════
1. 全局替换所有 [YOUR_PROJECT_NAME] 为你的项目名
2. 替换 [一句话描述] 为项目的核心定位
3. 替换所有 StackerCraneMS 为你的项目名
4. 把「堆垛机管理调度系统」相关的功能特性替换成你自己的
5. 技术栈表格、快速开始命令、API 速览等，全部按实际填
6. Badge 行可去 GitHub Actions / Coveralls 生成真实 badge
7. FAQ 折叠面板按你们实际常见问题填写
8. 版本记录按你们真实发布节奏填写
9. 许可证按实际选择（MIT / Apache 2.0 / GPL 等）
10. 最终删除本使用说明区块
═══════════════════════════════════════════════════════════════

以下是以「堆垛机管理调度系统（StackerCraneMS）」为示例的完整 README，
你按上面的说明替换为你自己的项目内容即可。
-->

# 🏗️ StackerCraneMS — 堆垛机管理调度系统

> 面向智能仓储的堆垛机实时调度、监控与运维平台

![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![Coverage](https://img.shields.io/badge/coverage-87%25-green)
![License](https://img.shields.io/badge/license-MIT-blue)
![Version](https://img.shields.io/badge/version-v2.3.1-blue)

---

## 📖 目录

- [项目简介](#项目简介)
- [功能特性](#功能特性)
- [技术栈](#技术栈)
- [快速开始](#快速开始)
- [项目结构](#项目结构)
- [配置说明](#配置说明)
- [API 文档](#api-文档)
- [部署指南](#部署指南)
- [常见问题](#常见问题)
- [贡献指南](#贡献指南)
- [版本记录](#版本记录)
- [许可证](#许可证)

---

## 项目简介

**StackerCraneMS** 是一套完整的堆垛机管理系统，覆盖从任务接收、路径规划、指令下发、状态监控到异常告警的全生命周期。

### 适用场景

- 🏭 **自动化立体仓库**：管理 2-20 台堆垛机，日处理订单 10 万+
- 📦 **冷链仓储**：温控环境下的精准存取，支持 FIFO/FEFO 策略
- 🚚 **分拣中心**：与输送线、AGV 协同，实现出入库联动

### 核心指标

| 指标 | 数值 |
|------|------|
| 单机指令响应延迟 | < 50ms |
| 系统最大吞吐量 | 1200 指令/分钟 |
| 支持的通信协议 | Siemens S7、OPC UA、Modbus TCP |
| 界面刷新频率 | 实时 WebSocket 推送 |

---

## 功能特性

### 🎯 核心功能

- **🔄 任务调度引擎** — 支持优先级抢占、波次调度、死锁检测与自动恢复
- **🗺️ 路径规划算法** — A* + 时间窗避碰，支持多台堆垛机协同不撞车
- **📊 实时监控看板** — 3D 货架可视化、设备健康度仪表盘、吞吐量趋势图
- **⚠️ 智能告警中心** — 三级告警（提示/严重/致命），支持钉钉/企微/邮件通知
- **📋 历史追溯** — 完整操作日志、指令回溯、故障录波，支持按时间/设备/类型检索

### 🧩 辅助功能

- 设备台账管理
- 保养计划自动排程
- 权限管理（RBAC，三级角色）
- 数据大屏（适配 1920×1080 / 3840×2160）

---

## 技术栈

| 层级 | 技术 | 版本 |
|------|------|------|
| 前端框架 | Vue 3 + TypeScript | 3.4+ |
| 状态管理 | Pinia | 2.1+ |
| UI 组件库 | Element Plus | 2.6+ |
| 3D 渲染 | Three.js | 0.160+ |
| 实时通信 | WebSocket (SignalR) | — |
| 后端框架 | ASP.NET Core Web API | .NET 8 |
| ORM | Entity Framework Core | 8.0 |
| 数据库 | PostgreSQL | 16 |
| 缓存 | Redis | 7.2 |
| 消息队列 | RabbitMQ | 3.12 |
| 通信中间件 | PLC Connect SDK (自研) | 1.3 |

---

## 快速开始

### 环境要求

- Node.js ≥ 18
- .NET SDK ≥ 8.0
- PostgreSQL ≥ 15
- Redis ≥ 7

### 本地运行

```bash
# 1. 克隆仓库
git clone https://github.com/your-org/StackerCraneMS.git
cd StackerCraneMS

# 2. 启动数据库
docker compose up -d postgres redis

# 3. 启动后端
cd src/backend
cp appsettings.Development.json.example appsettings.Development.json
dotnet restore
dotnet run

# 4. 启动前端
cd ../frontend
npm install
npm run dev

# 5. 打开浏览器
# 前端开发服务器：http://localhost:5173
# Swagger 文档：http://localhost:5000/swagger
```

### 默认账号

| 角色 | 用户名 | 密码 | 权限 |
|------|--------|------|------|
| 管理员 | admin | admin123 | 全部 |
| 操作员 | operator | operator123 | 监控 + 任务管理 |
| 观察者 | viewer | viewer123 | 只读查看 |

> ⚠️ **生产环境请务必修改默认密码！**

---

## 项目结构

```
StackerCraneMS/
├── src/
│   ├── frontend/               # Vue 3 前端
│   │   ├── src/
│   │   │   ├── components/     # 通用组件（堆垛机动画、货架网格等）
│   │   │   ├── views/          # 页面（监控大屏、任务管理、告警中心）
│   │   │   ├── router/         # 路由配置
│   │   │   ├── stores/         # Pinia 状态（设备/任务/告警/用户）
│   │   │   └── api/            # 后端 API 封装
│   │   └── public/
│   ├── backend/                # ASP.NET Core 后端
│   │   ├── Controllers/        # API 控制器
│   │   ├── Services/           # 业务逻辑（调度引擎、路径规划、告警规则）
│   │   ├── Models/             # 数据模型 + DTO
│   │   └── Data/               # EF Core DbContext
│   └── core/common/            # 前后端共享类型定义
├── docs/                       # 文档
│   ├── design/                 # 设计文档（架构、DB、API、状态机）
│   ├── specs/                  # 需求规格
│   └── plans/                  # 迭代计划
├── tests/                      # 测试
│   ├── unit/                   # 单元测试
│   └── integration/            # 集成测试（含硬件模拟器）
└── docker/                     # Docker 部署配置
```

---

## 配置说明

### 堆垛机通信配置（`appsettings.json`）

```json
{
  "PlcConfig": {
    "Protocol": "S7",
    "IpAddress": "192.168.10.100",
    "Rack": 0,
    "Slot": 1,
    "TimeoutMs": 3000,
    "RetryCount": 3
  }
}
```

### 环境变量

| 变量名 | 说明 | 默认值 |
|--------|------|--------|
| `DB_CONNECTION` | PostgreSQL 连接字符串 | `Host=localhost;...` |
| `REDIS_CONNECTION` | Redis 连接字符串 | `localhost:6379` |
| `JWT_SECRET` | JWT 签名密钥 | —（必填） |
| `ALERT_WEBHOOK` | 告警回调 URL | — |

---

## API 文档

在线文档：`http://<host>:5000/swagger`

### 核心接口速览

| 方法 | 路径 | 说明 |
|------|------|------|
| POST | `/api/tasks` | 创建搬运任务 |
| GET | `/api/tasks/{id}/status` | 查询任务状态 |
| GET | `/api/stackers` | 获取所有堆垛机实时状态 |
| POST | `/api/stackers/{id}/command` | 下发单步指令（点动/回零/急停） |
| GET | `/api/alerts?severity=critical` | 查询告警列表 |
| WS | `/ws/live` | 实时状态推送 |

---

## 部署指南

### Docker Compose（推荐）

```bash
cd docker
docker compose up -d
```

包含：前端 Nginx 容器 + 后端 .NET 容器 + PostgreSQL + Redis + RabbitMQ，一键启动。

### 手动部署

详见 [部署文档](./docs/deploy.md)

---

## 常见问题

<details>
<summary><b>Q: 堆垛机离线了怎么恢复？</b></summary>

先检查 PLC 物理连接（ping 192.168.10.x），确认通信模块指示灯正常。然后在管理界面 → 设备管理 → 点击「重连」。若仍失败，查看后端日志 `logs/plc-*.log`。
</details>

<details>
<summary><b>Q: 任务卡在"执行中"不动？</b></summary>

可能是路径死锁。系统每 30 秒自动扫描一次死锁并尝试恢复。可手动进入「任务管理」→ 点击「强制完成」或「重新分配」。
</details>

<details>
<summary><b>Q: 如何接入新的堆垛机型号？</b></summary>

系统通过 PLC Connect SDK 抽象通信层，新设备只需实现 `IPlcDriver` 接口（3 个方法：Connect / ReadStatus / SendCommand），然后在 `appsettings.json` 注册即可。
</details>

---

## 贡献指南

欢迎提交 Issue 和 PR！请遵循以下流程：

1. Fork 本仓库
2. 创建特性分支：`git checkout -b feat/your-feature`
3. 遵循编码规范（见 [CONTRIBUTING.md](./CONTRIBUTING.md)）
4. 提交前运行测试：`dotnet test`
5. 提交 PR 到 `develop` 分支

---

## 版本记录

| 版本 | 日期 | 变更 |
|------|------|------|
| v2.3.1 | 2026-06-15 | 修复多台堆垛机同时回零的并发冲突 |
| v2.3.0 | 2026-05-20 | 新增 3D 货架可视化、FEFO 策略支持 |
| v2.2.0 | 2026-04-10 | 告警中心重构，新增钉钉/企微通知 |
| v2.1.0 | 2026-03-01 | 支持 OPC UA 协议，移除 Modbus 软编码 |
| v2.0.0 | 2026-01-15 | 前后端分离重构，Vue 3 + .NET 8 全新架构 |

[查看完整 Changelog →](./CHANGELOG.md)

---

## 许可证

MIT © 2026 StackerCraneMS Team

---

*如果这个项目对你有帮助，请给一个 ⭐ Star！*
