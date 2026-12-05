# NOW.md — 当前状态

- 更新时间：2026-12-06（第三轮：产出 Phase 0–1 分层计划，待确认）
- 更新人：AI 协作会话
- 核验范围：仓库内容、git 状态、本机 .NET SDK 列表。**未核验**：任何代码可编译性（尚无代码）。

---

## 一、当前目标

**已完成（第一轮）**：在空仓库中建立文档层，使后续 AI 能按需取上下文、写对位置、可靠接续。

**已完成（第二轮）**：技术基线由 .NET 10 升级为 **.NET 11**（`DECISIONS.md` D-01）；确立提交约定（每次改动自动 commit，**不自动 push**，push 经本地代理 `127.0.0.1:7897`）。

**已完成（第三轮）**：产出 `docs/plan/2026-12-06-ui-and-architecture.md`（目标与范围 / 架构调整 / 设计规范 / 实现要点 / 验证清单），确立文案极简原则 D-44；与冻结规格的 11 处冲突已逐条登记。

**当前状态：等待 3 项确认**（计划第 8 节）——取消概览页、Dapper 装包、Generator 推迟。确认后即可执行 Phase 0。

**下一目标**：Phase 0「工程初始化」——建立 `ReleaseWatcher.slnx`，四个项目骨架（App / Domain / Application / Infrastructure）以 `net11.0-windows` 为目标，打通 DI、Logging、Configuration、SQLite、Path Provider、Theme。依据：`source/development-plan-ui.md` 第五十节、`source/feasibility-analysis.md` 第八十一节。

---

## 二、进展（事实）

| 项 | 状态 | 证据 |
|---|---|---|
| 仓库 | 已初始化，分支 `main`，远程 `github.com/MCfywb/ReleaseWatcher` | `git log --oneline` → `5696dd8 chore: 重置仓库，建立空初始提交` |
| 代码 | **无**。无 `.slnx`、无 `src/`、无 `localization/` | 根目录仅 `.git`（文档建立前） |
| 构建 | **未执行**。无解决方案文件 | — |
| 测试 | **未执行**。无测试项目 | — |
| 文档层 | 已建立 9 个文件（不含两份冻结输入，清单见 `PROJECT_INDEX.md` 第三节） | 本轮创建 |
| 需求输入 | 两份冻结文档已迁入 `docs/context/source/` | 与用户提供的原件逐字节复制（40502 / 41914 字节） |
| .NET SDK | `11.0.100`，**与 .NET 11 基线一致**，环境前置条件满足 | `dotnet --list-sdks` → `11.0.100 [C:\Program Files\dotnet\sdk]` |
| 技术基线 | 已由 .NET 10 升级为 **.NET 11**，TFM `net11.0-windows` | `DECISIONS.md` D-01；用户决定 2026-12-06 |
| OS | Windows 11（内核 10.0.26300） | `cmd /c ver` |

---

## 三、阻塞

**无。** 原 R-05（.NET 10 SDK 缺失）已随目标框架升级为 .NET 11 而解除，见 `RISKS.md` R-05。

---

## 四、下一步（按序）

0. 取得计划第 8 节 3 项确认；A-3 涉及 NuGet 装包，装包前再确认一次。
1. Phase 0 骨架：`ReleaseWatcher.slnx` + 4 项目（App 为 `net11.0-windows`）+ Host/DI + `Theme.xaml` token + `IAppPaths` + `config.json`；首次构建并记录实际 TFM（`RUNBOOK.md` R-01）。
2. Phase 1-a~d：Shell → 检测列表三栏 → 详情/Assets → 下载/设置，全部用假数据；每步一个 commit。
3. 三态巡检 + 文案审计（按计划第 6.3 节），截图存 `build/ui-snapshots/`。
4. 你验收后再决定是否进入 Phase 2（SQLite + Repository CRUD）。
5. 全程 commit 自动、push 等你指令（`AGENTS.md` 第九节）。

---

## 五、证据入口（复现命令）

```powershell
git -C D:\code\ReleaseWatcher log --oneline -n 5
git -C D:\code\ReleaseWatcher status --short
dotnet --list-sdks
```

每条结论在上表"证据"列已标注来源；后续会话若无新输出，不得把本文件的旧结论当作当前证据。

---

## 六、待核实清单

- 待核实：项目最终工作目录是否固定在 `D:/code/ReleaseWatcher`（源文档示例为 `D:\Development\ReleaseWatcher`）。
- 待核实：`.NET 11` 基线在 WPF 项目上的首次实际构建结果（SDK 已具备，编译未验证）。
- 待核实：本地代理 `127.0.0.1:7897` 的可用性（仅首次 push 时验证，失败需如实上报）。
- 待核实：GitHub Token 的安全存储实现方式（DPAPI 用户范围 vs Credential Manager），源文档仅给"等机制"。
- 待核实：Portable 判定方式（是否存在标记文件/`config.json`），源文档只描述行为未给判据。
- 待核实：CI（GitHub Actions）是否在本项目落地，源文档为"推荐增加"。
