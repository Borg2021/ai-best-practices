# 数据库设计

## ER 图

```mermaid
erDiagram
    Stacker ||--o{ Task : "1对N"
    Task ||--o{ AlertLog : "1对N"
    User ||--o{ OperationLog : "1对N"
    Stacker ||--o{ MaintenanceLog : "1对N"

    Stacker {
        int Id PK
        string Name "3号堆垛机"
        string PlcIp "192.168.10.103"
        string PlcProtocol "S7"
        float CurrentRow
        float CurrentCol
        string Mode "Auto/Manual"
        string Status "Idle/Running/Error..."
        float LoadWeight
        int TotalRunHours
        datetime LastMaintenanceAt
    }

    Task {
        int Id PK
        int StackerId FK "可空，排队中未分配"
        string WmsTaskId "WMS 原始任务 ID"
        string Type "Pickup/Place"
        float FromRow, FromCol, FromLayer
        float ToRow, ToCol, ToLayer
        string Priority "Normal/Urgent/Critical"
        string Status "Queued/Running/Completed/Failed/Aborted..."
        string ActualPath JSON "实际路径坐标序列"
        int RetryCount
        datetime CreatedAt, CompletedAt
    }

    User {
        int Id PK
        string Username
        string PasswordHash "bcrypt"
        string Role "Admin/Operator/Viewer"
        bool IsActive
    }

    OperationLog {
        int Id PK
        int UserId FK
        int StackerId FK "可空"
        string Action "EmergencyStop/Home/Inch..."
        string Description
        bool Success
        datetime CreatedAt
    }

    AlertLog {
        int Id PK
        int TaskId FK "可空"
        int StackerId
        string Severity "Warning/Critical/Fatal"
        string Title
        string Description
        bool Acknowledged
        int AcknowledgedBy FK-User "可空"
        datetime CreatedAt
    }

    MaintenanceLog {
        int Id PK
        int StackerId FK
        string Type "Scheduled/Forced"
        string Description
        datetime CreatedAt
    }
```

## 表结构详情

### Stackers（堆垛机）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| Name | nvarchar(50) | NOT NULL | 如"3号堆垛机" |
| PlcIp | nvarchar(50) | NOT NULL | PLC IP 地址 |
| PlcProtocol | nvarchar(20) | NOT NULL | S7 / OPC UA / Modbus |
| CurrentRow | float | NOT NULL, DEFAULT 0 | 当前行位置 |
| CurrentCol | float | NOT NULL, DEFAULT 0 | 当前列位置 |
| CurrentLayer | int | NOT NULL, DEFAULT 0 | 当前层 |
| Mode | nvarchar(20) | NOT NULL, DEFAULT 'Auto' | Auto / Manual |
| Status | nvarchar(20) | NOT NULL, DEFAULT 'Idle' | Idle / Running / Paused / Error / EmergencyStop / Offline |
| LoadWeight | float | NOT NULL, DEFAULT 0 | 载重 kg |
| TotalRunHours | int | NOT NULL, DEFAULT 0 | 累计运行小时 |
| LastMaintenanceAt | datetime2 | NULL | 上次保养时间 |

### Tasks（任务）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| StackerId | int | FK → Stackers, NULL | 分配的堆垛机 |
| WmsTaskId | nvarchar(100) | NOT NULL | WMS 原始 ID |
| Type | nvarchar(20) | NOT NULL | Pickup / Place |
| FromRow/FromCol/FromLayer | float/float/int | NOT NULL | 源坐标 |
| ToRow/ToCol/ToLayer | float/float/int | NOT NULL | 目标坐标 |
| Priority | nvarchar(20) | NOT NULL, DEFAULT 'Normal' | Normal / Urgent / Critical |
| Status | nvarchar(20) | NOT NULL, DEFAULT 'Queued' | Queued / Running / Completed / Failed / Paused / Aborted / Cancelled |
| ActualPath | nvarchar(MAX) | NULL | JSON 格式的路径坐标序列 |
| RetryCount | int | NOT NULL, DEFAULT 0 | |
| CreatedAt | datetime2 | NOT NULL | |
| CompletedAt | datetime2 | NULL | |

### Users（用户）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| Username | nvarchar(50) | UNIQUE, NOT NULL | 登录账号 |
| PasswordHash | nvarchar(256) | NOT NULL | bcrypt |
| Role | nvarchar(20) | NOT NULL | Admin / Operator / Viewer |
| IsActive | bit | NOT NULL, DEFAULT 1 | |

### OperationLogs（操作日志）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| UserId | int | FK → Users, NOT NULL | 操作人 |
| StackerId | int | FK → Stackers, NULL | 目标堆垛机 |
| Action | nvarchar(50) | NOT NULL | EmergencyStop / Home / Inch / Reset |
| Description | nvarchar(500) | NULL | |
| Success | bit | NOT NULL | |
| CreatedAt | datetime2 | NOT NULL | |

### AlertLogs（告警日志）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| TaskId | int | FK → Tasks, NULL | 关联任务 |
| StackerId | int | NOT NULL | 堆垛机编号 |
| Severity | nvarchar(20) | NOT NULL | Warning / Critical / Fatal |
| Title | nvarchar(200) | NOT NULL | |
| Description | nvarchar(MAX) | NULL | |
| Acknowledged | bit | NOT NULL, DEFAULT 0 | |
| AcknowledgedBy | int | FK → Users, NULL | 确认人 |
| CreatedAt | datetime2 | NOT NULL | |

### MaintenanceLogs（保养日志）
| 字段 | 类型 | 约束 | 说明 |
|------|------|------|------|
| Id | int | PK, 自增 | |
| StackerId | int | FK → Stackers, NOT NULL | |
| Type | nvarchar(20) | NOT NULL | Scheduled / Forced |
| Description | nvarchar(500) | NULL | |
| CreatedAt | datetime2 | NOT NULL | |

## 索引策略

| 表 | 索引 | 用途 |
|----|------|------|
| Task | (Status, Priority, CreatedAt) | 任务调度队列查询 |
| Task | (WmsTaskId) | WMS 任务ID 回查 |
| AlertLog | (StackerId, CreatedAt DESC) | 按时间查告警 |
| AlertLog | (Acknowledged, Severity) | 未确认致命告警 |
| OperationLog | (CreatedAt DESC) | 审计日志翻页 |
| Stacker | (Status) | 查找空闲堆垛机 |
| Stacker | (Mode) | 查找自动模式堆垛机 |

## 缓存策略（Redis）

| Key | 内容 | 更新方式 |
|-----|------|----------|
| `stacker:{id}:status` | JSON（位置/载货/模式/状态/速度） | PlcStatusPollingService 500ms 写 |
| `stacker:{id}:mode` | Auto/Manual | 手动切换时写 |
| `alert:unacknowledged` | 未确认告警列表 | 告警产生/确认时更新 |
| `token:blacklist:{jti}` | 已注销 Token | 退出时写入，TTL = Token 剩余有效期 |
