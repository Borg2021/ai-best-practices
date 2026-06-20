# 🎬 Skill 使用最佳实践 — 应用篇

> 用一个完整项目模拟，逐阶段展示：你说什么 → AI 触发什么 Skill → 对话怎么推进。
>
> 示例项目：**TodoMate** — 一个全栈任务管理应用（React + FastAPI + PostgreSQL）

---

## 零、开始之前：你需要知道什么

### 你只需要正常说话

Skill 的最大特点是**你不需要主动调用它**。你正常描述你的需求，AI 会根据场景自动加载对应的 Skill，然后严格按照 Skill 里的流程跟你对话。

### 本文的阅读方式

每条对话示例分三层：

```
💬 你说的话          ← 正常的中文需求描述
🧠 AI 内部发生了什么  ← Skill 自动激活、流程切换
🤖 AI 回复了什么      ← AI 按照 Skill 流程给你的回复
```

下面开始，从零搭建 TodoMate。

---

## 第一阶段：项目启动 + 需求分析

> 激活的 Skill：`using-superpowers`（自动）→ `brainstorming`（自动）

### 1.1 你第一次打开项目

你先在项目目录下启动 Claude Code，目前只有一个 `CLAUDE.md`（按[最佳实践](AI开发系统最佳实践.md)创建的）。

```
💬 你：
  "帮我做一个任务管理应用 TodoMate，用户可以创建任务、
   设置截止日期、标记完成，支持按优先级排序。前后端分离。"

🧠 AI 内部：
  1. using-superpowers 自动生效
  2. 检测到「创造性工作」→ 自动激活 brainstorming
  3. brainstorming 要求：先探索项目上下文 → 逐问题澄清
```

### 1.2 AI 开始探索你的项目

```
🤖 AI：
  🧠 使用 brainstorming 来理清需求。

  我先看看项目的现有结构……
  [读取 CLAUDE.md、检查目录结构]

  你的 CLAUDE.md 里技术栈是 React + FastAPI + PostgreSQL，
  这和 TodoMate 的方向一致。我有几个问题需要澄清——
```

### 1.3 逐问题澄清（一次只问一个）

```
🤖 AI：
  第一个问题：TodoMate 的用户系统怎么处理？

  A. 单用户模式 — 不需要登录，所有任务属于同一个用户
  B. 多用户模式 — 需要注册登录，每个用户看到自己的任务
  C. 先用单用户快速跑通，预留多用户扩展接口

💬 你：
  "C，先用单用户，但接口设计预留 user_id"

🤖 AI：
  明白。下一个问题：任务的「优先级」你希望怎么定义？

  A. 三级：高/中/低，按优先级排序时高优先级置顶
  B. 支持拖拽排序，用户自定义顺序
  C. A + 每个优先级内部按截止日期排序

💬 你：
  "A 就够了，简单点"

🤖 AI：
  好。关于截止日期——
  过期任务怎么处理？自动标记为"已过期"还是只视觉提示？

  A. 只在前端红色高亮显示
  B. 后端定时任务自动标记为过期状态
  C. 查询时动态判断是否过期，不存状态

💬 你：
  "C，动态判断，不存过期状态"
```

### 1.4 AI 提出方案并给出推荐

```
🤖 AI：
  需求清楚了。我总结了两种技术方案：

  ┌─────────────────────────────────────────────────────────┐
  │ 方案 A：最小可行                                          │
  │ • 后端 2 个 API：/tasks CRUD + /tasks?sort=priority      │
  │ • 前端一个 TaskList 组件 + 一个 TaskForm 组件             │
  │ • 不引入状态管理库，用 React 内置 useState               │
  │ • 优点：明天就能跑起来                                    │
  │ • 缺点：后续加功能需要重构组件结构                        │
  ├─────────────────────────────────────────────────────────┤
  │ 方案 B：工程化起步（推荐）                                │
  │ • 后端分层：Controller → Service → Repository            │
  │ • 前端：TanStack Query 管服务端状态、Zustand 管 UI 状态  │
  │ • 数据库 migration 从第一天就用 Alembic                   │
  │ • 优点：后面加筛选/标签/协作不会推倒重来                   │
  │ • 缺点：第一版多写 ~200 行骨架代码                        │
  └─────────────────────────────────────────────────────────┘

  建议选 B。你的技术栈本身就是工程化方向的，
  方案 B 的骨架代码可以让 AI 一次性生成，实际多花不到 10 分钟。

💬 你：
  "同意 B，按这个来"
```

### 1.5 设计确认 → 写设计文档

```
🤖 AI：
  好，我现在把完整设计整理出来，你逐段确认——

  【架构部分】
  - 前端：React 18 + TanStack Query + Zustand + TailwindCSS
  - 后端：FastAPI + SQLAlchemy + Alembic + Pydantic v2
  - API 格式统一为 { code, message, data }
  - 接口清单：GET/POST/PUT/DELETE /api/tasks

  这段 OK 吗？

💬 你：
  "OK"

🤖 AI：
  【数据模型】
  Task 表：id, title, content, priority(high/medium/low),
          due_date, completed_at, created_at, updated_at

  优先级用枚举约束，completed_at 为 NULL 表示未完成。
  索引加在 priority 和 due_date 上。

  OK 吗？

💬 你：
  "没问题"

🤖 AI：
  【错误处理】
  - 404 任务不存在 → { code: 404, message: "任务未找到" }
  - 422 校验失败 → { code: 422, message: "参数校验失败", data: [...] }
  - 500 服务异常 → { code: 500, message: "服务异常" }
  全局异常中间件统一拦截。

  OK 吗？

💬 你：
  "OK"

🤖 AI：
  设计全部确认。我把它写成设计文档——
  [写入 docs/superpowers/specs/2026-06-20-todomate-design.md]

  自检完成：无 TBD、无矛盾、范围适中。

  请你审阅一下这个设计文档，
  确认后我调用 writing-plans 生成实施计划。
```

> **📌 关键节点**：这是 brainstorming 的最后一步。AI 写了设计文档，做了自检，现在**等你审批**。你如果说"继续"，它才会进入下一步。

### 1.6 你审批后 → 自动进入 writing-plans

```
💬 你：
  "看过了，没问题，继续"

🧠 AI 内部：
  brainstorming 终点触发 writing-plans
  writing-plans 要求：按 Task 拆解，每个 Task 有明确的文件、接口、步骤

🤖 AI：
  📝 使用 writing-plans 生成实施计划。

  [生成 Plan，每个 Task 包含：
   - 要创建/修改的文件清单
   - 接口签名（Consumes / Produces）
   - Step-by-step 实施步骤（含测试代码和预期命令输出）]

  Plan 已保存到 docs/superpowers/plans/2026-06-20-todomate.md

  共 6 个 Task：
  Task 1 · 数据库模型 + Migration
  Task 2 · Task CRUD API
  Task 3 · 全局异常中间件
  Task 4 · 前端项目骨架 + API 客户端
  Task 5 · 任务列表 + 新建表单组件
  Task 6 · 优先级排序 + 截止日期

  执行方式？
  1. Subagent-Driven（推荐）— 在当前会话逐 Task 执行 + 逐 Task 审查
  2. Inline Execution — 放到独立会话批量执行

💬 你：
  "1，逐 Task 来"
```

> **阶段 1 总结**：你只做了三件事——描述需求、回答选择题、审批文档。Skill 串联和流程控制全是 AI 自动完成的。

---

## 第二阶段：代码开发

> 激活的 Skill：`subagent-driven-development`（你选的）→ 内含 `test-driven-development` + `requesting-code-review` + `verification-before-completion`

### 2.1 Task 1 启动：数据库模型

```
🤖 AI：
  🏗️ 使用 subagent-driven-development 执行计划。

  开始 Task 1：数据库模型 + Migration

  [派子 Agent，给它：
    - Task 1 的详细 brief（要创建的文件、模型定义）
    - 全局约束（分层架构、命名规范）
    - 报告文件路径]

  --- 子 Agent 在工作（你不会看到这个过程）---
  子 Agent：
    1. 写了 Task 模型（SQLAlchemy）
    2. 用 TDD 先写了测试
    3. 跑了测试看失败
    4. 写了 migration 文件 (Alembic)
    5. 测试通过
    6. 自我检查：发现枚举值没加约束 → 补上了
    7. commit → 写报告
  --- 子 Agent 完成 ---

🤖 AI：
  Task 1 实现完成。派审查 Agent……

  --- 审查 Agent ---
  审查结果：
  ✅ 规格符合：所有字段、索引、约束与设计文档一致
  ✅ 代码质量：模型定义清晰，枚举约束到位
  ⚠️ Minor：建议给 due_date 加 CHECK 约束防 1970 年之前的日期

🤖 AI：
  审查通过（Minor 不影响继续）。
  Task 1 完成 ✓
```

### 2.2 Task 2：CRUD API

```
🤖 AI：
  开始 Task 2：Task CRUD API

  [派子 Agent……]

  --- 子 Agent 提问 ---
  子 Agent：
    "在实现 PUT /api/tasks/{id} 时，是部分更新还是全量替换？
    即要不要支持只改 title 不传其他字段？"

🤖 AI：
  部分更新。用 PATCH 语义，只更新传入的字段。

  --- 子 Agent 继续 ---
  子 Agent：
    - 写了 GET/POST/PATCH/DELETE 四个端点
    - 每个端点 TDD：先写测试 → 看失败 → 实现 → 通过
    - 校验用 Pydantic v2
    - commit

  [审查通过]
  Task 2 完成 ✓
```

> **📌 你注意**：子 Agent 在实现过程中会**主动问问题**。这不是它笨——这正是 Skill 流程要求的：遇到 ambiguity 必须问，不能猜。

### 2.3 Task 3-6 自动推进

```
🤖 AI：
  Task 3 · 全局异常中间件 ✓（审查通过）
  Task 4 · 前端项目骨架 + API 客户端 ✓（审查通过）
  Task 5 · 任务列表 + 新建表单组件 ✓（审查通过——有 1 个 Important issue 已修复）
  Task 6 · 优先级排序 + 截止日期显示 ✓（审查通过）

  全部 6 个 Task 完成，运行全量测试——
```

> **📌 subagent-driven-development 关键特征**：AI 不会每完成一个 Task 就问你"要不要继续"。它一路推到所有 Task 完成或遇到阻塞才停。这是设计如此——你选择了执行计划，它就执行到底。

### 2.4 最终审查 + 完成

```
🤖 AI：
  全量测试：42/42 通过 ✓

  派最终审查 Agent（全分支 diff）……

  最终审查结果：
  ✅ 所有设计文档要求均已实现
  ✅ 无安全漏洞（SQL 注入、XSS）
  ✅ 前端错误处理完整
  Minor：TaskList 组件 180 行，建议后续拆分为子组件

  开发完成。使用 finishing-a-development-branch 处理收尾——

  当前在 feature/todomate 分支。你想怎么处理？
  1. 合并到 main 本地
  2. 推送并创建 Pull Request
  3. 保留分支不动
  4. 丢弃这些工作

💬 你：
  "1，合并到 main"
```

> **阶段 2 总结**：6 个 Task，你全程只需要在子 Agent 提问时回答了一次。其余时间你看着 AI 自动推进。每个 Task 都经过了 TDD + 审查 + 验证三道关。

---

## 第三阶段：遇到 Bug 时

> 激活的 Skill：`systematic-debugging`（自动）

项目跑了两天，你发现一个问题。

### 3.1 提 Bug

```
💬 你：
  "有个 Bug：创建任务时不填截止日期，提交后页面白屏了。"

🧠 AI 内部：
  检测到"Bug/异常行为" → 自动激活 systematic-debugging
  Phase 1：根因调查 — 不能直接猜，不能直接修
```

### 3.2 AI 走 4 阶段排查

```
🤖 AI：
  🐛 使用 systematic-debugging 排查。

  【Phase 1 · 根因调查】
  先看一下浏览器控制台报什么错——

  [查看前端代码中 TaskForm 的提交逻辑]

  找到了：TaskForm 组件第 47 行：
  new Date(dueDate).toISOString()

  当 dueDate 为 undefined 时，new Date(undefined) 返回
  Invalid Date，调用 .toISOString() 抛出 RangeError。
  这个未捕获的异常导致 React 错误边界触发白屏。

  【Phase 2 · 模式分析】
  同类组件 TaskEditForm 里处理了这个问题：
  due_date: dueDate ? new Date(dueDate).toISOString() : null

  跟正确的代码差了一个三元判断。

  【Phase 3 · 假设验证】
  假设：加空值检查就能修复。
  最小验证：在浏览器里手动改 → 页面恢复。

  【Phase 4 · 实施修复】
  先写复现测试——
```

### 3.3 TDD 修 Bug

```
🤖 AI：
  先写复现测试：

  test('不填截止日期时提交不报错', async () => {
    render(<TaskForm />);
    await user.type(screen.getByLabel('标题'), '测试任务');
    // 故意不填日期
    await user.click(screen.getByText('创建'));
    // 不应该白屏，应该正常提交
    expect(screen.queryByText('创建成功')).toBeInTheDocument();
  });

  运行测试 → 确认 FAIL（RangeError） ✓
  这就是 Bug 的精确复现。

  现在改代码：
  - dueDate: new Date(dueDate).toISOString(),
  + dueDate: dueDate ? new Date(dueDate).toISOString() : null,

  测试重新运行 → PASS ✓
  全部测试 42/42 通过 ✓
  手动验证：不填日期提交 → 正常创建任务 ✓

  Bug 已修复。根因：空值防御缺失，
  TaskForm 和 TaskEditForm 之间代码不一致。
```

> **📌 对比没有 Skill 的场景**：如果 AI 不走 systematic-debugging，它很可能直接说"加上空值判断就好了"——然后就修了，不找根因，不写复现测试。表面上修好了，但你不知道 TaskEditForm 里已经有正确的写法，错过了统一两个组件的时机。

---

## 第四阶段：并行处理

> 激活的 Skill：`dispatching-parallel-agents`（手动触发或 AI 判断）

一周后，你积累了好几个问题。

### 4.1 三个不相关的任务

```
💬 你：
  "三个事：
   1. 加一个「批量删除已完成任务」按钮
   2. 任务列表 Loading 时骨架屏不好看，改一下
   3. 后端日志里偶尔报 DB connection timeout，帮我查查"

🧠 AI 内部：
  3 个任务 → 检查是否独立：
  - 批量删除：后端 + 前端，独立功能
  - 骨架屏：纯前端改动，不涉及 API
  - DB timeout：后端基础设施排查
  → 三者互不依赖，可以并行！

🤖 AI：
  三个问题互不相关，我并行处理，同时派 3 个子 Agent——

  Agent 1 → 批量删除功能（brainstorming → TDD → 实现）
  Agent 2 → 骨架屏优化（涉及 TaskList 组件）
  Agent 3 → DB timeout 排查（systematic-debugging 流程）

  [3 个 Agent 同时运行……]

  Agent 1 回报：批量删除 API + 按钮 + 确认弹窗，5 个测试通过
  Agent 2 回报：用 TailwindCSS animate-pulse 重新设计骨架屏
  Agent 3 回报：根因是连接池大小不够（默认 5），
              高峰期请求排队超时。建议改为 20。

  [全部审查通过]

🤖 AI：
  三件事都处理完了。Agent 3 发现的连接池问题要不要
  我直接改数据库配置？
```

> **📌 并行适用条件**：三个任务编辑的文件完全无交集。如果有交集（比如都改 TaskList 组件），就不能并行——AI 会拒绝并行派 Agent。

---

## 第五阶段：日常维护

### 5.1 代码审查

```
💬 你：
  "/code-review"

🤖 AI：
  审查当前 diff（相比 main 分支）……

  Strengths：
  • 新增的批量删除 API 有完整的权限校验
  • 前端组件拆分合理

  Issues：
  Critical: 无
  Important: 无
  Minor:
  • TaskDeleteButton 里 setTimeout(1000) 是魔法数字，
    建议提取为 TOAST_DURATION_MS 常量
  • TaskList 第 32 行的 any 类型应改为 unknown（CLAUDE.md 禁止 any）

  整体：可以合并 ✓
```

### 5.2 代码清理

```
💬 你：
  "/simplify"

[AI 自动应用 Minor findings 中的质量改进]
```

### 5.3 发布文档

```
💬 你：
  "帮我根据最近 3 次 commit 生成 CHANGELOG"

🤖 AI：
  [读取 git log → 生成 Conventional Commits 格式的 CHANGELOG]
```

---

## 第六阶段：一些你在对话中会遇到的典型瞬间

### 6.1 你提得太模糊

```
💬 你：
  "帮我优化一下性能"

🤖 AI：
  🧠 使用 brainstorming。

  你说的性能是指哪个方面？
  A. 任务列表加载慢（接口响应时长）
  B. 创建任务后页面更新卡顿（前端渲染）
  C. 大量任务时滚动不流畅（虚拟列表）
  D. 不确定，需要你帮我排查
```

### 6.2 AI 想跳过流程时

```
💬 你：
  "给 Task 模型加一个 tags 字段"

🤖 AI：
  🧠 使用 brainstorming。

  在改模型之前先确认——
  一个任务可以有多个标签吗？
  标签是自由输入还是从预设列表选？

💬 你：
  "多个标签，自由输入，逗号分隔就行"

🤖 AI：
  OK。这个改动的设计：
  - Task 表加 tags 字段（text[] 或 JSON，存字符串数组）
  - API 的创建/更新接口都支持 tags
  - 前端加一个 TagInput 组件
  - 暂不做按标签筛选（后续再加）

  先确认这个范围再动手，OK 吗？
```

> **📌 你可能觉得**「就加个字段，搞这么正式干嘛」。但 brainstorming 就是这么设计的——它在保护你不被 AI 的"顺手"坑：AI 可能没想到数组字段在不同数据库里的差异，或者直接改了 API 格式导致前端崩了。5 句话的确认值得。

### 6.3 AI 忘了验证时

```
🤖 AI：
  好了，前端样式改完了，TaskList 组件现在支持暗色模式。

💬 你：
  "跑一下测试？"

🤖 AI：
  你说得对，我应该先验证。
  [verification-before-completion 生效]

  运行测试：41/42 FAIL ——
  TaskList 测试里快照不匹配，因为改了 DOM 结构。
  我来修……
```

> **📌** verification-before-completion 是 AI 的自我约束，但偶尔会遗漏。你看到 AI 没跑测试就说"完成了"，一句话就能纠正它。

### 6.4 Bug 修了三次还没好

```
💬 你：
  "还是报那个 timeout 错误，你已经改了三次了。"

🤖 AI：
  你说得对。已经 3 次修复失败——

  systematic-debugging Phase 4.5 规则：
  3+ 次修复失败 → 不是 Bug，是架构问题。

  让我回到 Phase 1 重新审视……
  这三次修复分别是：
  1. 增加数据库连接超时时间
  2. 加了重试逻辑
  3. 用了连接池预热

  这暗示问题不是"连接偶尔慢"而是"连接根本建不起来"。
  我怀疑是 Docker 网络配置问题——你的后端容器和
  数据库容器是否在同一个 Docker 网络上？
```

> **📌** systematic-debugging 的 "3 次失败 = 质疑架构" 规则，能帮你跳出"修了又坏坏了又修"的死循环。

---

## 第七部分：完整对话速查卡片

剪下来贴在显示器旁边（或者存为备忘录）：

```
┌─────────────────────────────────────────────────────────┐
│           🦾 Skill 对话速查卡                             │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  你想做新功能                                            │
│  → 直接说"帮我加 XXX"                                    │
│  → AI 会用 brainstorming 问你问题                         │
│  → 你回答就行，不要催它快写代码                            │
│                                                         │
│  你发现了 Bug                                            │
│  → 描述现象即可                                          │
│  → AI 会用 systematic-debugging 排查                      │
│  → 如果 AI 直接说"试试改 X"，提醒"先找根因"               │
│                                                         │
│  你想审查代码                                            │
│  → 输入 /code-review                                     │
│  → 审查 Bug + 质量                                       │
│                                                         │
│  你想清理代码                                            │
│  → 输入 /simplify                                        │
│  → 只做质量优化，不查 Bug                                 │
│                                                         │
│  多个不相关任务                                          │
│  → 一次性全部描述出来                                     │
│  → AI 会自动判断能不能并行                                 │
│                                                         │
│  AI 说"完成了"但你没看到证据                               │
│  → 问"跑过测试了吗？" 或 "验证一下"                       │
│                                                         │
│  Bug 修了 3 次还没好                                      │
│  → 直接说 "已经 3 次了，回头查架构"                        │
│                                                         │
│  AI 跳过了流程直接写代码                                   │
│  → 说 "先用 brainstorming 想清楚"                         │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

---

## 关键心智模型

```
你的角色：船长
  → 决定目的地（需求）
  → 审批航线（设计）
  → 验收结果（测试通过）

AI 的角色：大副 + 轮机长
  → 大副：用 brainstorming 跟你对齐航线
  → 轮机长：用 TDD + systematic-debugging 执行和排障
  → Skill 是航海手册：规定每一步怎么走

你的 CLAUDE.md：宪法
  → 高于所有 Skill
  → 你在里面写的禁止项，所有 Skill 都要遵守
```

---

*文档版本：v1.0 | 基于 Superpowers Skills v6.0.2 | 更新日期：2026-06-20*

---

> 📎 核心概念：[Skill使用最佳实践.md](Skill使用最佳实践.md) — Skill 清单与组合模式
> 📎 项目模板：[AI开发系统最佳实践.md](AI开发系统最佳实践.md) — 完整项目目录与流程
> 📎 文件点检：[最佳实践.md](最佳实践.md) — 22 个文件的创建时机与方式
