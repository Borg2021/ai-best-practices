# API 接口设计

## 统一响应格式

```json
{ "code": 200, "message": "操作成功", "data": {} }
```

错误码：`400` 参数错误 | `401` 未登录 | `403` 无权限 | `404` 资源不存在 | `500` 服务器错误

---

## 认证接口

### POST /api/auth/login
**请求**
```json
{ "username": "admin", "password": "xxx" }
```
**响应**
```json
{ "code": 200, "message": "登录成功", "data": { "token": "eyJ...", "refreshToken": "...", "expiresIn": 3600, "role": "Admin" } }
```

### POST /api/auth/refresh
刷新 Access Token

### POST /api/auth/logout
退出登录，Token 加入黑名单

---

## 任务管理

### POST /api/tasks
创建搬运任务 | **权限**：Admin, Operator
```json
{
  "wmsTaskId": "WMS-042",
  "type": "Pickup",
  "fromRow": 10, "fromCol": 5, "fromLayer": 3,
  "toRow": 20, "toCol": 15, "toLayer": 1,
  "priority": "Normal"
}
```
**响应 201**：`{ "code": 201, "data": { "taskId": 88, "assignedStacker": 3 } }`
**响应 201（全忙）**：`{ "code": 201, "data": { "taskId": 88, "assignedStacker": null } }`

### GET /api/tasks
查询任务列表 | **权限**：全部
**Query**：`status`、`stackerId`、`priority`、`page`、`pageSize`、`dateFrom`、`dateTo`

### GET /api/tasks/{id}
查询单个任务详情

### POST /api/tasks/{id}/cancel
取消任务（仅 Queued 状态） | **权限**：Admin, Operator

---

## 堆垛机管理

### GET /api/stackers
获取所有堆垛机实时状态（从 Redis 读取） | **权限**：全部
**响应 < 50ms**

### GET /api/stackers/{id}
单台堆垛机详情 + 当前任务 + 最近 10 条告警 | **权限**：全部

### POST /api/stackers/{id}/command
下发指令 | **权限**：Admin
```json
{ "command": "EmergencyStop" }
// 有效值: EmergencyStop / Home / Inch / Reset
// inch 需附加参数: { "command": "Inch", "direction": "Forward", "distance": 0.5 }
```
**响应**：`{ "code": 200, "message": "急停指令已下发" }`

### POST /api/stackers/{id}/mode
切换模式 | **权限**：Admin
```json
{ "mode": "Manual" }
// 有效值: Auto / Manual
```

---

## 告警管理

### GET /api/alerts
查询告警列表 | **权限**：全部
**Query**：`severity`、`stackerId`、`acknowledged`、`page`、`pageSize`

### POST /api/alerts/{id}/acknowledge
确认告警 | **权限**：Admin, Operator

---

## WebSocket 端点

| 端点 | 推送内容 | 频率 |
|------|----------|------|
| `/ws/live` | 所有堆垛机状态（位置、载货、模式、状态、速度） | 500ms |
| `/ws/alerts` | 实时告警推送（新告警、告警确认、告警消除） | 事件驱动 |
