# 🏗️ StackerCraneMS — 堆垛机管理调度系统

> 面向智能仓储的堆垛机实时调度、监控与运维平台

![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![Coverage](https://img.shields.io/badge/coverage-87%25-green)
![License](https://img.shields.io/badge/license-MIT-blue)

---

## 项目简介

**StackerCraneMS** 是一套完整的堆垛机管理系统，覆盖从任务接收、路径规划、指令下发、状态监控到异常告警的全生命周期。

### 适用场景

- 🏭 **自动化立体仓库**：管理 2-20 台堆垛机，日处理订单 10 万+
- 📦 **冷链仓储**：温控环境下的精准存取，支持 FIFO/FEFO 策略
- 🚚 **分拣中心**：与输送线、AGV 协同，实现出入库联动

## 功能特性

- **🔄 任务调度引擎** — 支持优先级抢占、波次调度、死锁检测与自动恢复
- **🗺️ 路径规划算法** — A* + 时间窗避碰，支持多台堆垛机协同不撞车
- **📊 实时监控看板** — 3D 货架可视化、设备健康度仪表盘
- **⚠️ 智能告警中心** — 三级告警（提示/严重/致命），支持钉钉/企微通知
- **📋 历史追溯** — 完整操作日志、指令回溯、故障录波

## 技术栈

| 层级 | 技术 | 版本 |
|------|------|------|
| 前端框架 | Vue 3 + TypeScript | 3.4+ |
| 状态管理 | Pinia | 2.1+ |
| UI 组件库 | Element Plus | 2.6+ |
| 后端框架 | ASP.NET Core Web API | .NET 8 |
| ORM | Entity Framework Core | 8.0 |
| 数据库 | PostgreSQL | 16 |
| 缓存 | Redis | 7.2 |
| 消息队列 | RabbitMQ | 3.12 |

## 快速开始

```bash
# 1. 启动数据库
docker compose up -d postgres redis

# 2. 启动后端
cd src/backend
dotnet restore
dotnet run
# Swagger: http://localhost:5000/swagger

# 3. 启动前端
cd src/frontend
npm install
npm run dev
# 页面: http://localhost:5173
```

## 项目结构

```
StackerCraneMS/
├── CLAUDE.md                    # Claude Code 全局上下文
├── .cursor/rules/               # Cursor 规则
├── docs/                        # 文档
│   ├── specs/                   # 需求规格
│   ├── design/                  # 设计文档
│   └── plans/                   # 计划文档
├── src/
│   ├── frontend/                # Vue 3 前端
│   ├── backend/                 # ASP.NET Core 后端
│   └── core/common/             # 共享类型
└── tests/                       # 单元 & 集成测试
```

## 文档

- [需求说明](docs/specs/requirements.md)
- [系统架构](docs/design/architecture.md)
- [数据库设计](docs/design/database.md)
- [API 接口](docs/design/api.md)
- [核心模型](docs/design/core-model.md)

## 许可证

MIT © 2026 StackerCraneMS Team
