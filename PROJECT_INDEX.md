# PROJECT_INDEX.md — 项目入口与路由

**用途**：给出最短的项目定位，以及「任务 → 权威文件/章节」的路由。这里只做索引，不复制专题正文。

- 项目根：`D:/code/ReleaseWatcher`
- 规则权威源：`AGENTS.md`（接手先读）
- 索引核验日期：2026-12-06（范围：仓库内容与文档层，不含代码层——尚无代码）

---

## 一、项目定位

Windows 原生 GitHub Release 监控 / 管理 / 下载工具。用户添加 GitHub 仓库后，程序定时检测是否有新 Release，展示 Release Notes 与 Assets，按用户规则推荐最合适的 Windows 安装包，再交给外部 aria2c 下载。

技术基线（细节见 `docs/context/DECISIONS.md`）：**WPF · .NET 11 · SQLite · GitHub Latest/REST 双检测 · 外部 aria2c + JSON-RPC · Windows 系统代理/PAC/WPAD · TOML i18n（中文原文为 Key）· 独立 Localization Generator · Installer + Portable**。

> 目标框架为 **.NET 11**（`net11.0-windows`），2026-12-06 由 .NET 10 升级；`source/` 原文仍写 .NET 10。

当前阶段：**文档奠基完成，工程代码尚未开始**（见 `docs/context/NOW.md`）。

> 路径简写：下表中 `source/…` 均指 `docs/context/source/…`（相对项目根）；`X.md` 这类不带目录的文件名指 `docs/context/X.md`。

---

## 二、任务 → 文件路由

| 你的任务 | 先读 | 只在必要时展开 |
|---|---|---|
| 第一次接手、判断能不能动手 | `AGENTS.md` 全文（规则不可跳过） | `docs/context/NOW.md` |
| 确认"现在做到哪了、下一步做什么" | `docs/context/NOW.md` | `history/README.md` |
| 查技术选型、架构边界、为什么不选某方案 | `docs/context/DECISIONS.md` | `source/feasibility-analysis.md` 第二十八、七十六、七十八节 |
| 确定文件该放哪个目录、运行期路径 | `docs/context/MAP.md` | `source/feasibility-analysis.md` 第六十七至七十二节 |
| 准备构建、校验、打包、发版 | `docs/context/RUNBOOK.md` | `source/feasibility-analysis.md` 第七十三、七十四节 |
| 评估风险、找验证缺口 | `docs/context/RISKS.md` | `source/feasibility-analysis.md` 第八十二节 |
| 实现 Release 检测（Latest / REST / Token / ETag / Baseline） | `source/feasibility-analysis.md` 第二至八、七十六节 | `source/development-plan-ui.md` 第三十节 |
| 实现 Release 详情与 Asset 过滤/评分/推荐 | `source/feasibility-analysis.md` 第九至十四节 | `source/development-plan-ui.md` 第十三、十九、二十七节 |
| 实现 aria2 进程管理与 JSON-RPC | `source/feasibility-analysis.md` 第十五至二十节 | `source/development-plan-ui.md` 第三十二至三十五节 |
| 实现 GitHub 临时下载链接与过期续传 | `source/feasibility-analysis.md` 第二十一至二十四节 | `source/development-plan-ui.md` 第二十一节（错误态文案） |
| 实现代理（系统代理 / PAC / WPAD / 应用到 aria2） | `source/feasibility-analysis.md` 第二十五至二十七节 | `source/development-plan-ui.md` 第三十一节 |
| 做 UI 视觉与布局（颜色、字体、间距、页面结构） | `source/development-plan-ui.md` 第二至九、二十三、六十三节 | 该文件第十至二十二节（逐页稿） |
| 做设置页 / Asset 规则编辑器 | `source/development-plan-ui.md` 第十六至十九节 | `source/feasibility-analysis.md` 第十三节 |
| 写领域模型 / 表结构 / 服务划分 | `source/development-plan-ui.md` 第二十四至三十九节 | `source/feasibility-analysis.md` 第十八节 |
| 做 i18n 运行时（LanguageService、Markup Extension） | `source/feasibility-analysis.md` 第二十九至五十六节 | `source/development-plan-ui.md` 第四十一、四十二节 |
| 做 Localization Generator（扫描/合并/obsolete/校验） | `source/feasibility-analysis.md` 第五十七、六十至六十四节 | `source/development-plan-ui.md` 第四十三至四十六节 |
| 排开发顺序 / 判断 MVP 边界 | `source/feasibility-analysis.md` 第八十一节 | `source/development-plan-ui.md` 第五十至六十、六十六、六十七节 |
| 准备开工、确认本次施工范围与顺序 | `docs/plan/2026-12-06-ui-and-architecture.md` | 该文件第 2 节决策清单、第 7 节冲突登记 |
| 改目标框架 / 平台基线 / 最低系统版本 | `Directory.Build.props`（`WindowsPlatformVersion`） | `DECISIONS.md` D-52、`MAP.md` 第五节 |
| 改主题 token、路径布局、配置结构 | `src/ReleaseWatcher.App/Themes/`、`src/ReleaseWatcher.Infrastructure/Paths/` | `docs/context/MAP.md`、`DECISIONS.md` D-45/D-46 |
| 查历史决定与归档材料 | `history/README.md` | 对应归档文件 |

---

## 三、文件清单与状态

| 路径 | 职责 | 状态 |
|---|---|---|
| `AGENTS.md` | 长期规则、读写规则、验证要求 | 已建立 |
| `PROJECT_INDEX.md` | 本文件：定位 + 路由 | 已建立 |
| `docs/context/NOW.md` | 当前状态与下一步 | 已建立 |
| `docs/context/MAP.md` | 目录/路径/版本映射 | 已建立 |
| `docs/context/RUNBOOK.md` | 操作手册与验证 | 已建立（命令均未执行） |
| `docs/context/DECISIONS.md` | 已确认决策 | 已建立 |
| `docs/context/RISKS.md` | 风险与验证缺口 | 已建立 |
| `docs/context/source/README.md` | 冻结输入的权威范围与使用规则 | 已建立 |
| `docs/context/source/feasibility-analysis.md` | 需求与架构冻结输入 | 已迁入（只读） |
| `docs/context/source/development-plan-ui.md` | UI 与开发计划冻结输入 | 已迁入（只读） |
| `docs/plan/2026-12-06-ui-and-architecture.md` | Phase 0–1 分层计划 | Phase 0 完成，Phase 1 待启动 |
| `ReleaseWatcher.slnx` + `src/` | 解决方案与 4 个项目 | Phase 0 骨架已建，构建通过 |
| `localization/`、`tests/`、`build/` | 语言源、测试、构建产物 | **未创建**（规划见 `MAP.md`） |
| `history/README.md` | 历史归档索引 | 已建立 |

---

## 四、使用约定

- 路由表是**条件索引**，不是必读清单。一次只打开与当前任务相关的行。
- 若某任务在表中找不到入口，先查 `AGENTS.md` 的文档职责表，再决定是否新建专题；不要为一次性问题新增文件。
- 入口或职责发生变化时更新本文件；不要把专题正文搬进来。
