# NOW.md — 当前状态

- 更新时间：2026-12-06（第七轮：用户通过全部验收；标题栏自绘、主题切换、概览统计、内嵌字体四项落地）
- 更新人：AI 协作会话
- 核验范围：仓库内容、git 状态、本机 .NET SDK 列表。**未核验**：任何代码可编译性（尚无代码）。

---

## 一、当前目标

**已完成（第一轮）**：在空仓库中建立文档层，使后续 AI 能按需取上下文、写对位置、可靠接续。

**已完成（第二轮）**：技术基线由 .NET 10 升级为 **.NET 11**（`DECISIONS.md` D-01）；确立提交约定（每次改动自动 commit，**不自动 push**，push 经本地代理 `127.0.0.1:7897`）。

**已完成（第三轮）**：产出 `docs/plan/2026-12-06-ui-and-architecture.md`（目标与范围 / 架构调整 / 设计规范 / 实现要点 / 验证清单），确立文案极简原则 D-44；与冻结规格的冲突逐条登记。

**已完成（第四轮）**：用户答复三项——保留概览页（D-48）、Generator 需要时再做（D-47）、数据访问定 Dapper（D-50）；**Phase 0 骨架已落地并首次构建通过（0 警告 0 错误）**。

**已完成（第五轮）**：系统主题改读注册表（D-51）；**Phase 1 四个页面与路由已落地**（侧栏 4 项 + 概览 + 检测列表三栏/详情/Assets + 下载 + 设置），含控件样式与假数据源；**启动冒烟通过**（窗口出现、深浅色按系统应用、路径正确、进程已关闭）。

**已完成（第七轮）**：用户**通过全部验收**（2026-12-06）；按新要求落地四项——自绘标题栏与窗口融为一体（D-54）、设置页主题三态切换并持久化（D-56）、概览恢复统计（数字+名词三段，D-53）、内嵌字体 汉仪旗黑 65简（D-55）。字体启动日志已验证为内嵌资源。

**下一目标**：Phase 2（SQLite + Repository CRUD）前先定：Repository 增删改的交互入口（工具栏「添加」+ 删除确认）与空态/错误态；其余设置项仍需接线（R-14 未全解）。

---

## 二、进展（事实）

| 项 | 状态 | 证据 |
|---|---|---|
| 仓库 | 已初始化，分支 `main`，远程 `github.com/MCfywb/ReleaseWatcher` | `git log --oneline` |
| 代码 | Phase 0 骨架 + Phase 1 四页界面（静态假数据） | `MAP.md` 第一节 |
| 构建 | **已执行，通过**：clean（Debug/Release）0 警告 0 错误；Release 全量 build 0 警告 0 错误（5 秒） | `dotnet clean` + `dotnet build -c Release`（2026-12-06） |
| 可运行产物 | `src/ReleaseWatcher.App/bin/Release/net11.0-windows10.0.26100.0/ReleaseWatcher.App.exe`（74240 字节）；直接启动验证：窗口出现、日志 `平台基线 … 满足=True`、无异常、进程已关闭 | `RUNBOOK.md` R-01 产物表 |
| 运行验证 | **启动冒烟通过**；四个页面均已渲染过（含设置页），无未处理异常 | `RUNBOOK.md` R-05 |
| 视觉验收 | **已通过（用户 2026-12-06，全部验收）**；后续新增项（标题栏/主题/统计/字体）待复验 | 用户口头确认 + `history/README.md` |
| 测试 | **未执行**。无测试项目 | — |
| 文档层 | 9 个文件 + 计划 1 个 | `PROJECT_INDEX.md` 第三节 |
| 需求输入 | 两份冻结文档已迁入 `docs/context/source/` | 与原件逐字节一致（40502 / 41914 字节） |
| .NET SDK | `11.0.100`，与 .NET 11 基线一致 | `dotnet --list-sdks` |
| 技术基线 | .NET 11；**四个项目 TFM 统一 `net11.0-windows10.0.26100.0`**（Win11 24H2+，版本来自 `Directory.Build.props`） | 构建输出 + `DECISIONS.md` D-01/D-52 |
| 第三方包 | `Microsoft.Extensions.Hosting`、`CommunityToolkit.Mvvm` 8.4.2（均在 App） | `dotnet add package` 输出 |
| OS | Windows 11（内核 10.0.26300），满足 24H2 基线 | `cmd /c ver` + 启动日志 |

### 本轮实测偏差（与计划不符之处）

| 计划写法 | 实际 | 原因 |
|---|---|---|
| `Theme.xaml` 用 `ThemeDictionaries` 承载深浅色 | 拆为 `Theme.Light.xaml` / `Theme.Dark.xaml` + `ThemeManager` 运行时替换 | WPF 无 `ThemeDictionaries`（编译报 MC3074），见 D-46 |
| Infrastructure 显式引用 `Microsoft.Extensions.Logging.Abstractions` | 已移除 | 框架隐式提供，显式引用触发 NU1510 |
| 控件模板圆角用 `Space.4` | 改用 `Radius.Small` | 类型不匹配：`CornerRadius` 收到 double，只在设置页渲染时崩溃（R-16，已修） |

---

## 三、阻塞

**无。** 原 R-05（.NET 10 SDK 缺失）已随目标框架升级为 .NET 11 而解除。

**待定但不阻塞当前阶段**：系统主题探测方式（Phase 1 前定）。数据访问方案已定为 Dapper + 手写 SQL（D-50），装包在 Phase 2 开工前。

---

## 四、下一步（按序）

0. ~~取得计划第 8 节确认~~ —— 已答复：保留概览页（D-48）、Generator 需要时再做（D-47）、数据访问方案待选。
1. ~~Phase 0 骨架~~ —— 已完成，构建 0 警告 0 错误（`RUNBOOK.md` R-01）。
2. Phase 1-a~d：外壳（侧栏/工具栏/路由）→ 概览与检测列表 → 详情/Assets → 下载/设置，全部假数据；每步一个 commit。
3. 三态巡检 + 文案审计（计划第 6.3 节），截图存 `build/ui-snapshots/`。
4. 你验收后再决定是否进入 Phase 2（SQLite + Repository CRUD）；进入前必须先定数据访问方案。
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
- ~~待核实：`.NET 11` 基线首次构建结果~~ —— **已核实**：构建通过（0 警告 0 错误）；`net11.0-windows10.0.26100.0` 同样通过。
- 待核实：平台守卫的拒绝分支（< Windows 11 24H2）未在真实低版本系统上验证（`RISKS.md` R-15）。
- 待核实：本地代理 `127.0.0.1:7897` 的可用性（仅 push 时验证，失败需如实上报）。
- 待核实：GitHub Token 的安全存储实现方式（DPAPI 用户范围 vs Credential Manager），源文档仅给"等机制"。
- ~~待核实：Portable 判定方式~~ —— **已定**：程序目录存在 `ReleaseWatcher.portable` 标记文件（D-45）。
- 待核实：系统主题（跟随 Windows）探测方式（注册表包 vs uxtheme P/Invoke），Phase 1 前定。
- 待核实：CI（GitHub Actions）是否在本项目落地，源文档为"推荐增加"。
