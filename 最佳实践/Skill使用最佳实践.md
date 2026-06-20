# 🦾 Skill 使用最佳实践

> 从入门到熟练，系统掌握 Superpowers Skills — 让 AI 按工程化流程工作，而不是凭直觉乱写。
>
> 适用工具：**Claude Code**（主要）/ Codex / Copilot CLI / Gemini CLI

---

## 一、基础认知

### 1.1 什么是 Skill

Skill 是一套**结构化的指令文件**，你通过 `/skill名` 或 Skill 工具调用它，AI 会加载这个文件并严格按照其中的流程、检查清单和硬性门槛执行。

**Skill ≠ 普通 Prompt。** 普通 Prompt 是一次性的、松散的。Skill 是：
- **可复用** — 任何时候遇到同类场景都能用
- **有结构** — 包含流程、检查清单、红线
- **有门槛** — 违反流程会拒绝继续执行

### 1.2 Skill 的两大类型

| 类型 | 说明 | 特征 | 代表 Skill |
|------|------|------|-----------|
| **🧭 流程型** | 控制 **怎么做**的节奏和步骤 | 刚性门槛、不能跳过步骤 | brainstorming、systematic-debugging、TDD |
| **🔧 实现型** | 执行具体的技术任务 | 灵活适配、按需组合 | writing-plans、subagent-driven-development、code-review |

**核心原则：流程型优先于实现型。** 先确定方法，再动手。

### 1.3 using-superpowers — 所有会话的入口

这是一条 **元规则**，本身也是一个 Skill。它教会 AI **什么时候必须用 Skill**：

> 只要有 1% 的可能性某个 Skill 适用，就必须先调用它。

你会看到 AI 在开始干活前主动调用相关的 Skill，这不是"多此一举"——这是在执行 using-superpowers 里的强制规则。

---

## 二、完整 Skill 清单（速查表）

### 2.1 Superpowers 核心 Skill（流程型）

| Skill | 触发场景 | 一句话 |
|-------|----------|--------|
| `superpowers:brainstorming` | 任何创作性工作**之前** | 先问清需求、设计方案、获得批准，再动手 |
| `superpowers:writing-plans` | 设计方案确定后 | 把设计拆成 bite-size 的 Task 级实施计划 |
| `superpowers:test-driven-development` | 写任何实现代码**之前** | 先写失败测试 → 看它失败 → 写最少代码通过 → 重构 |
| `superpowers:systematic-debugging` | 遇到任何 Bug/测试失败 | 4 阶段排查，找到根因再修复，禁止"试试看" |
| `superpowers:verification-before-completion` | 声称"完成了"**之前** | 用新鲜证据证明完成，而非凭感觉声称 |
| `superpowers:finishing-a-development-branch` | 开发完成后决定下一步 | 提供 4 个结构化选项（合并/PR/保留/丢弃） |
| `superpowers:receiving-code-review` | 收到 Code Review 反馈时 | 验证后再执行，不盲从、不表演性感谢 |

### 2.2 Superpowers 核心 Skill（实现型）

| Skill | 触发场景 | 一句话 |
|-------|----------|--------|
| `superpowers:writing-plans` | brainstorming 完成后 | 写出每个 Task 该改哪个文件、接口签名、测试代码 |
| `superpowers:subagent-driven-development` | 有 Plan 后，在同 Session 执行 | 每个 Task 派一个子 Agent 实现 → 审查 → 再下一个 |
| `superpowers:executing-plans` | 有 Plan 后，放到独立 Session 执行 | 加载 Plan → 逐步执行 → 审查锚点 |
| `superpowers:dispatching-parallel-agents` | 有 2+ 个**独立**任务可并进 | 每个不相关的任务派一个子 Agent 同时跑 |
| `superpowers:requesting-code-review` | 完成一个 Task 或 Feature 后 | 派一个子 Agent 专门审查当前 diff |
| `superpowers:using-git-worktrees` | 开始 feature 开发前需要隔离 | 创建隔离工作区，保护主分支不受影响 |
| `superpowers:writing-skills` | 想写自己的 Skill | 教你如何写出遵循最佳实践的 Skill 文件 |

### 2.3 Claude Code 内置 Skill（工具型）

| Skill | 触发场景 | 一句话 |
|-------|----------|--------|
| `code-review` | 审查当前 diff | 查 Bug + 查冗余 + 可评 PR |
| `simplify` | 清理代码 | 仅做质量优化：复用、简化、去冗余（不查 Bug） |
| `verify` | 验证变更是否生效 | 启动应用、观察行为 |
| `deep-research` | 深度调研 | 多源搜索 → 交叉验证 → 生成引用报告 |
| `run` | 启动项目 | 自动检测项目类型并启动应用 |
| `init` | 初始化新项目 | 生成 CLAUDE.md 和项目文档 |
| `review` | 审查 Pull Request | 审查 PR diff |
| `security-review` | 安全审查 | 专门的安全漏洞检查 |
| `loop` | 定时重复执行 | 轮询部署状态、定时检查等 |
| `claude-api` | Claude API 相关问题 | SDK、定价、Token 计数、模型选择 |
| `fewer-permission-prompts` | 减少权限弹窗 | 分析日志，添加常用命令白名单 |
| `keybindings-help` | 自定义快捷键 | 修改 `~/.claude/keybindings.json` |
| `update-config` | 修改 Claude Code 配置 | 管理 settings.json、hooks、权限等 |

---

## 三、按开发阶段选用（核心工作流）

把你的 6 阶段开发流程和 Skill 一一对应起来：

```
阶段 0 · 项目启动
  └─ using-superpowers  → 每个会话自动生效，无需手动调用

阶段 1 · 需求分析
  └─ brainstorming       → 对话式澄清需求 → 出设计方案 → 你的批准
  └─ writing-plans       → brainstorming 完成后自动调用，生成实施计划

阶段 2 · 系统设计
  └─ brainstorming       → 与阶段 1 是同一个流程的延续
                           （架构、接口、数据模型都在设计文档里覆盖）

阶段 3 · 代码开发
  ├─ using-git-worktrees     → 创建隔离工作区（如需要）
  ├─ test-driven-development → 每个函数：先写测试，再看它失败，再实现
  ├─ subagent-driven-development → 有 Plan 时：逐 Task 派代理实现 + 审查
  ├─ dispatching-parallel-agents  → 有多个独立任务时并行派代理
  └─ executing-plans         → 放到独立 Session 批量执行（备选方案）

阶段 4 · 测试
  ├─ test-driven-development → Bug 修复也一样：先写复现测试
  └─ verification-before-completion → 每次声称"通过了"前跑完整测试
                                      并核实输出

阶段 5 · 文档与维护
  ├─ verification-before-completion → 确保改了文档后构建/链接不坏
  └─ finishing-a-development-branch → 选择合并/PR/保留/丢弃

持续 · 日常
  ├─ systematic-debugging    → 任何异常：走 4 阶段排查，禁止乱试
  ├─ code-review             → 完成一个功能后审查 diff
  ├─ requesting-code-review  → 派子代理做系统性审查
  ├─ receiving-code-review   → 收到 PR 反馈后的正确处理方式
  └─ simplify                → 代码工作了但不够干净时用
```

### 3.1 阶段 1 详解：需求分析（brainstorming）

**这是最重要的 Skill，也是最容易被跳过的。**

你提一个新功能需求，AI 如果直接写代码——它跳过了 brainstorming，违反了流程。正确做法是：

```
你：帮我加一个紧急抢占功能
AI：🧠 使用 brainstorming skill
    先问你：抢占的触发条件是什么？优先级怎么定义？
    一个问题接一个问题，澄清完毕 →
    提出 2-3 种方案，给出推荐 →
    你批准 →
    写出设计文档到 docs/superpowers/specs/ →
    自检 → 你审核文档 →
    调用 writing-plans
```

**你只需要正常提需求，AI 会自己走这个流程。**

### 3.2 阶段 3 详解：代码开发

两条路径，根据有没有 Plan 选择：

**有 Plan（推荐）：**

```
writing-plans 产出 Plan 后
  ↓
AI 会问你：用哪种方式执行？
  1. Subagent-Driven（推荐）→ 同 Session 逐 Task 执行 + 审查
  2. Inline Execution → 独立 Session 批量执行
```

**没有 Plan（小改动）：**

```
直接让 AI 用 test-driven-development：
先写测试 → 看失败 → 写实现 → 看通过 → 重构
```

### 3.3 阶段 4 详解：verification-before-completion

这是最容易忽视的 Skill，但它能防止 AI "幻觉完成"。

**AI 最常见的坏习惯：** 改了代码就说 "好了，完成了"，根本没跑测试。

verification-before-completion 强制它：
1. 确定什么命令能证明完成
2. 跑这个命令
3. 看完整输出
4. 确认通过**之后**才能说"完成了"

你不需要手动调用这个 Skill——它是 AI 的自我约束机制。

---

## 四、按场景速查表

### 4.1 "我要做 X，该用什么 Skill？"

| 你的场景 | 用这个 Skill | 说明 |
|----------|-------------|------|
| 加一个新功能/改现有行为 | `brainstorming` → `writing-plans` → `subagent-driven-development` | 完整的从设计到实现链 |
| 修一个 Bug | `systematic-debugging` → `test-driven-development` | 先找根因，再写测试复现，再修 |
| 测试红了，不知道原因 | `systematic-debugging` | 禁止乱试，按 4 阶段来 |
| 有 3 个不相关的 Bug | `dispatching-parallel-agents` | 每个 Bug 一个子代理同时排查 |
| 写完了一个功能，想合并 | `finishing-a-development-branch` | 结构化选择：合并/PR/保留/丢弃 |
| 收到别人的 Code Review | `receiving-code-review` | 逐条验证，不盲从 |
| 想审查当前改动是否有 Bug | `code-review` | 查 Bug + 质量 |
| 代码能工作但写得丑 | `simplify` | 只做质量优化 |
| 想验证改动是否真正生效 | `verify` | 启动应用观察行为 |
| 想在隔离环境开发 | `using-git-worktrees` | 保护主分支 |
| 想写一个自己的 Skill | `writing-skills` | 教你写 Skill 的最佳实践 |
| 第一次设置 Claude Code | `update-config` | 配置 hooks、权限、环境变量 |
| 权限弹窗太多 | `fewer-permission-prompts` | 自动添加白名单 |
| 想做深度技术调研 | `deep-research` | 多源搜索 → 交叉验证 → 引用报告 |
| 想定时重复执行某个任务 | `loop` | 每 N 分钟执行一次 |
| 启动应用看看效果 | `run` | 自动检测项目类型启动 |

### 4.2 "当前在哪个阶段？该用哪个？"

```
我刚提了一个新需求
  → brainstorming 应该自动激活

AI 在问我设计方案的问题
  → 这是 brainstorming 流程的一部分，回答它

AI 写好了设计文档，让我审批
  → 认真看，确认后 brainstorming 会自动调用 writing-plans

AI 开始写代码了
  → test-driven-development 应该生效
  → 如果 AI 直接写实现跳过测试，提醒它 "先写测试"

代码写完，AI 说完成了
  → verification-before-completion 应该生效
  → 如果 AI 没跑测试就说完成，提醒它 "先验证"

报错了
  → systematic-debugging 应该生效
  → 如果 AI 直接说 "试试改 X"，提醒它 "先排查根因"

全部完成，要合并了
  → finishing-a-development-branch 应该生效
```

---

## 五、Skill 组合模式

### 5.1 新手黄金链（完整开发流程）

这是最核心的一条链，覆盖从需求到合并的全流程：

```
brainstorming → writing-plans → subagent-driven-development
    (设计)         (计划)              (执行)
                                       ├─ test-driven-development (每个 Task)
                                       ├─ requesting-code-review  (每个 Task 后审查)
                                       └─ verification-before-completion (每个 Task 后验证)
                                                      ↓
                            finishing-a-development-branch
                                          (合并/PR)
```

**不需要你手动串联** — brainstorming 的终点自动触发 writing-plans，writing-plans 的终点会问你选哪种执行方式。

### 5.2 调试链

```
发现 Bug → systematic-debugging
              ├─ Phase 1: 根因调查（读错误、复现、查最近变更）
              ├─ Phase 2: 模式分析（找相似的正确代码对比）
              ├─ Phase 3: 假设与验证（最小改动测试假设）
              └─ Phase 4: 实施修复
                   └─ test-driven-development（先写复现测试）
                        └─ verification-before-completion（验证修复）
```

### 5.3 并行加速链

当你有多个**不相关**的问题或任务时：

```
writing-plans（产出 Plan，确认哪些 Task 互相独立）
    ↓
dispatching-parallel-agents
    ├─ Agent 1 → Task 1 (TDD → review → verify)
    ├─ Agent 2 → Task 2 (TDD → review → verify)
    └─ Agent 3 → Task 3 (TDD → review → verify)
    ↓
finishing-a-development-branch
```

**判断能不能并行**：两个 Task 是否编辑同一文件？是否有前后依赖？都不沾边 → 可以并行。

### 5.4 代码质量链

```
code-review（查 Bug + 质量）
    ↓
simplify（清理：去冗余、提复用、降复杂度）
    ↓
verify（确认改了之后应用还能正常运行）
```

---

## 六、Skill 的触发机制（理解 AI 的行为）

### 6.1 自动触发 vs 手动调用

| 类型 | 说明 | 示例 |
|------|------|------|
| **自动触发** | AI 根据场景判断并自动调用 | 你说"加个功能"→ AI 自动调用 brainstorming |
| **手动调用** | 你显式输入 `/skill名` | `/code-review`、`/simplify` |
| **链式触发** | Skill A 的终点自动触发 Skill B | brainstorming 完成后自动调用 writing-plans |

### 6.2 为什么 AI 有时"跳过" Skill

如果你发现 AI 没走流程直接写代码，通常是这些原因：

1. **任务看起来"太简单"** → AI 的理性化陷阱。实际上 brainstorming 要求哪怕一个 TODO 列表也要走流程。
2. **你没有 CLAUDE.md** → AI 没有项目上下文，不知道该用什么规则。
3. **AI 在子代理中运行** → 子代理会跳过 using-superpowers（为了避免嵌套激活）。

### 6.3 你可以随时提醒

```
"用 brainstorming 先想清楚再动手"
"先走 systematic-debugging，不要猜"
"TDD — 先写测试"
"验证过了吗？"
```

---

## 七、常见踩坑

### 7.1 新手最易犯的错误

| ❌ 错误 | ✅ 正确做法 | 对应的 Skill |
|---------|------------|-------------|
| 提了需求，AI 直接写代码 | 让 AI 走 brainstorming：先澄清、出方案、获批准 | brainstorming |
| AI 说"完成了"就信了 | 要求 AI 展示验证证据：测试输出、构建结果 | verification-before-completion |
| Bug 修了 3 次还没好 | 停止修复，回到 Phase 1 重新调查根因 | systematic-debugging |
| AI 先写实现再补测试 | 要求删除实现代码，先写测试看它失败 | test-driven-development |
| 多个功能混在一起让 AI 做 | 拆成独立 Task，逐 Task 执行 | writing-plans |
| "这个太简单了，不需要设计" | 简单的事也值得 2 句话的设计，避免返工 | brainstorming |

### 7.2 AI 最常见的理性化陷阱

这些是 AI 会对自己说的谎言（来自 using-superpowers 的红旗清单）：

| AI 的想法 | 现实 |
|-----------|------|
| "这只是个简单的问题" | 问题就是任务，检查 Skill |
| "我先探索一下代码库" | Skill 告诉你**怎么**探索，先检查 |
| "不需要走正式流程" | 如果有 Skill 存在，就用它 |
| "我记得这个 Skill" | Skill 会更新，每次都要重新加载 |
| "这个 Skill 太重型了" | 简单的事会变复杂，用它 |

### 7.3 你的 CLAUDE.md 影响 Skill 行为

Skill 的优先级是这样的：

```
你的显式指令（CLAUDE.md / 对话中的要求）
    >
Superpowers Skills 的规则
    >
系统默认行为
```

所以如果你在 CLAUDE.md 里写了"禁止 TDD"，那 AI 会听你的。但如果你没写，Skill 的规则就会生效。**CLAUDE.md 是你控制 AI 行为的最强杠杆。**

---

## 八、进阶技巧

### 8.1 写自己的 Skill

当你发现反复用同样的 Prompt 模板时，就该把它变成 Skill：

```
/writing-skills
```

它会教你：
- Skill 文件的结构（frontmatter + 流程）
- 如何写硬性门槛（HARD-GATE）
- 如何设计检查清单
- 如何避免常见反模式

### 8.2 善用 worktree 隔离

在同时处理多个 feature 或不希望搞乱主分支时：

```
/using-git-worktrees
```

AI 会为你创建隔离的 Git worktree，所有改动在里面进行，完成后通过 finishing-a-development-branch 选择合并或丢弃。

### 8.3 定时自动任务

需要定期检查某个状态（比如 CI 部署进度）：

```
/loop 3m 检查 Jenkins 构建状态
```

或直接对 AI 说："每 5 分钟检查一次部署是否完成"。

---

## 九、一句话总结

| 当你... | 记住这条 |
|----------|---------|
| 想开始新功能 | 永远先 brainstorming |
| 要写代码 | 永远先写测试（TDD） |
| 遇到 Bug | 永远先找根因（systematic-debugging） |
| 想说"完成了" | 永远先验证（verification-before-completion） |
| 不确定该用哪个 | 让 AI 自己判断 — using-superpowers 会引导它 |

---

*文档版本：v1.0 | 基于 Superpowers Skills v6.0.2 | 更新日期：2026-06-20*

---

> 📎 关联文档：[AI开发系统最佳实践.md](AI开发系统最佳实践.md) — Cursor + Claude Code 工具组合的最佳实践
> 📎 关联文档：[最佳实践.md](最佳实践.md) — 22 个文件的完整点检表
