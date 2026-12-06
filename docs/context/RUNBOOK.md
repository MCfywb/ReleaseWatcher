# RUNBOOK.md — 操作与验证手册

**用途**：执行构建、校验、打包、联调前读对应条目，照做并核对验证项。

**当前有效性说明（重要）**

- 整理日期：2026-12-06。
- 除 R-00 外，**本节所有命令均未在本仓库执行过**（尚无可构建的解决方案）。命令形式来自 `source/feasibility-analysis.md` 第六十、七十三、七十四节与 `source/development-plan-ui.md` 第四十六、五十九节，属于**计划**，不是已验证事实。
- 文档中的步骤**不构成执行授权**。涉及安装 SDK/软件包、创建虚拟环境、启动后台进程的操作，先取得用户同意。
- 任何"已通过"结论必须附当次命令输出；旧输出不作为当前证据。

---

## R-00 环境检查（已执行，可复现）

**前置**：无。

```powershell
dotnet --list-sdks
git -C D:\code\ReleaseWatcher status --short
```

**验证**：`--list-sdks` 输出包含可构建 `net11.0-windows10.0.26100.0` 的 SDK；系统版本 ≥ `10.0.26100`。

**已知结果（2026-12-06）**：SDK `11.0.100`，运行时 `Microsoft.WindowsDesktop.App 11.0.0`，系统 `10.0.26300`（满足 24H2 基线）。

---

## R-01 构建解决方案

**前置**：`ReleaseWatcher.slnx` 与四个项目存在；TFM 已确认。

```powershell
dotnet build D:\code\ReleaseWatcher\ReleaseWatcher.slnx -c Debug
```

**验证**：

- 退出码 0，输出 `Build succeeded`，且每个项目的目标框架与 `MAP.md` 第五节一致。
- 警告按项目记录；不得以 `-warnaserror` 掩盖。
- 若报 `NETSDK1045`（SDK 不支持目标框架）→ 转 R-00 处理，不要擅自改 TFM 降级。
- 若报 `NETSDK1064`（找不到某个包版本）→ NuGet 全局缓存可能被清空，先 `dotnet restore` 再 clean/build。实测：2026-12-06 本机 `C:\Users\<user>\.nuget\packages` 整个目录不存在，`dotnet clean` 因此失败，restore 后恢复。

**验收前必做**：`dotnet clean -c Release` 后再 `dotnet build -c Release`，两次都要 0 error，并报告 warning 数（见 `AGENTS.md` 第七节「请求用户验收前」）。

**可直接运行的产物（Debug 与 Release 各一份）**

| 配置 | exe 路径（相对仓库根） | 用途 |
|---|---|---|
| Release | `src/ReleaseWatcher.App/bin/Release/net11.0-windows10.0.26100.0/ReleaseWatcher.App.exe` | **用户验收运行这一份** |
| Debug | `src/ReleaseWatcher.App/bin/Debug/net11.0-windows10.0.26100.0/ReleaseWatcher.App.exe` | 本地调试 |

- 均为 framework-dependent，需要本机 `.NET 11` 运行时 + **Windows 11 24H2（10.0.26100）及以上**。
- 验证方式：直接双击/命令行启动该 exe（不是 `dotnet run`），确认窗口出现、无崩溃，结束后关闭进程。
- 低于 24H2 的系统会先弹一行「需要 Windows 11 24H2（10.0.26100）或更高版本。」然后退出（退出码 1），这是预期行为。
- 实测记录 2026-12-06：系统 `10.0.26300`，日志 `平台基线 需要>=10.0.26100 当前=10.0.26300.0 满足=True`；窗口出现、四个页面均可渲染（逐页验证过设置页）、进程已关闭。

**状态**：**已执行（2026-12-06）** —— `已成功生成。0 个警告 0 个错误`。实际 TFM：Domain/Application `net11.0`，Infrastructure/App `net11.0-windows`。**仅构建通过，未做运行验证**（R-05 未执行）。

---

## R-02 单元测试

**前置**：R-01 通过；`tests/` 已有测试项目。

```powershell
dotnet test D:\code\ReleaseWatcher\ReleaseWatcher.slnx -c Debug
```

**验证**：输出 `Passed!` 与用例数；失败用例必须列出名称与断言差异。重点覆盖（`source/development-plan-ui.md` 第四十八节）：`VersionComparer`、`AssetRuleEngine`、`AssetScore`、`StateMachine`、`Baseline`、`Scheduler`、`Download Recovery`。

**状态**：未执行（无测试项目）。

---

## R-03 生成 / 更新语言目录（i18n）

**前置**：Generator 已构建；主程序源码存在中文字符串字面量。**会写入** `localization/*.toml`。

```powershell
# 路径按实际工作空间调整
LocalizationGenerator.exe scan --source-root "D:\code\ReleaseWatcher" --output-root "D:\code\ReleaseWatcher\localization"
# 或合并流程
LocalizationGenerator.exe build --source-root "D:\code\ReleaseWatcher" --output-root "D:\code\ReleaseWatcher\localization"
```

**验证**：

- 已有翻译**未被覆盖**（抽查 `"设置" = "Settings"` 仍为原值）。
- 新增串以 `# LOC:TODO` + 空值写入非源语言文件。
- 源码中已消失的串进入 `[obsolete]` 区，而非被删除。
- `git diff localization/` 只包含新增/obsolete 变动。

**状态**：未执行（Generator 不存在）。

---

## R-04 语言目录校验（发布门禁）

**前置**：R-03 已跑过。

```powershell
LocalizationGenerator.exe validate
```

**验证**：正式发布要求 `Missing = 0`、`Invalid TOML = 0`；`Obsolete` 仅告警。未达标的处理：补翻译或确认该串确已废弃，不允许直接放行。

**状态**：未执行。

---

## R-05 本地运行与调试

**前置**：R-01 通过。

```powershell
dotnet run --project D:\code\ReleaseWatcher\src\ReleaseWatcher.App
```

**验证**：

- 主窗口出现，侧栏 4 项可切换；**必须逐页切到每个页面**（概览/检测列表/下载/设置）——XAML 资源类型错误只在页面真正渲染时才抛出，只看首页无法发现。
- 自绘标题栏（D-54）：无系统标题栏；顶部 40px 可拖动、双击可最大化/还原；右侧三个按钮功能正常；关闭按钮悬停变红；窗口四角为圆角。
- 最大化后不得遮挡任务栏；多显示器与不同 DPI 下窗口边界正常（见 `RISKS.md` R-18）。
- 设置页主题三态切换立即生效（不重启），重启后保持；`%LocalAppData%\ReleaseWatcher\config.json` 中 `appearance.theme` 随之变化。
- 控制台/日志无 `Unhandled exception`；关闭窗口后无残留进程。
- 平台守卫：低于 Windows 11 24H2 时应在初始化前弹一行错误并退出（当前环境无法验证该分支，见 `RISKS.md` R-15）。

**收尾（强制）**：调试结束必须关闭进程，不遗留后台 WPF 进程或 aria2c 进程。

```powershell
Get-Process ReleaseWatcher, aria2c -ErrorAction SilentlyContinue | Stop-Process -Force
```

**状态**：**已执行启动冒烟（2026-12-06）**，`dotnet run --project src/ReleaseWatcher.App`：

- 进程存活、窗口标题 `ReleaseWatcher` 出现，未崩溃
- 日志输出：`外观已应用：System（深色=True）`、`启动完成 IsPortable=False DataDirectory=%LocalAppData%\ReleaseWatcher DownloadDirectory=%USERPROFILE%\Downloads`
- 数据目录 `cache/ logs/ runtime/` 已创建
- 进程已关闭，核验无残留

**未验证**：视觉验收（两档窗口尺寸、深浅色逐控件、Tab 顺序、三态切换）——需人工在界面中核对，见计划第 6 节。

---

## R-06 发布构建

**前置**：R-02、R-04 通过。

```powershell
dotnet publish D:\code\ReleaseWatcher\src\ReleaseWatcher.App -c Release -r win-x64 --self-contained true -o D:\code\ReleaseWatcher\build\publish
```

**验证**：`publish` 目录含 `ReleaseWatcher.exe`、`Languages\*.toml`（发布时从 `localization/` 复制）、运行所需依赖；**不含** aria2c。

**状态**：未执行。

---

## R-07 打包 Installer / Portable

**前置**：R-06 产物存在；Inno Setup 脚本就绪。

1. Inno Setup 编译脚本 → `ReleaseWatcher-v<version>-win-x64-Setup.exe`
2. 压缩发布目录 → `ReleaseWatcher-v<version>-win-x64-Portable.zip`
3. 计算摘要：

```powershell
Get-FileHash .\ReleaseWatcher-v<version>-win-x64-Setup.exe -Algorithm SHA256
Get-FileHash .\ReleaseWatcher-v<version>-win-x64-Portable.zip -Algorithm SHA256
```

**验证**（两种形态分别核对；具体路径一律以 `MAP.md` 第三节映射表为准，本表只列检查点，避免两处各写一套路径）：

| 检查点 | 安装版 | Portable |
|---|---|---|
| 程序落地位置 | 与 MAP 一致 | 与 MAP 一致 |
| 首次运行生成数据文件 | 在 **DataDirectory**（非程序目录） | 在 EXE 同级目录 |
| `Languages\` 可读 | 是 | 是 |
| 下载文件目录 | Known Folder Downloads | 同左 |
| 安装包/压缩包内无 aria2 | 是 | 是 |
| **安装包最低系统** | Inno Setup 脚本须设 `MinVersion=10.0.26100`（对应 D-52） | 压缩包 README 或启动守卫兜底 |

**状态**：未执行；Inno 脚本与签名均不存在。

---

## R-08 aria2 引擎验证（External / Managed）

**前置**：用户已提供 `aria2c.exe` 路径，或已执行"从 GitHub 下载 aria2"。

```powershell
& "D:\Tools\aria2\aria2c.exe" --version
```

**验证**（对应 `source/feasibility-analysis.md` 第十六、十九、二十节）：

- 版本号可读出；进程可正常退出（不常驻）。
- 程序启动 aria2 时使用 `--enable-rpc=true --rpc-listen-all=false --rpc-listen-port=<随机> --rpc-secret=<随机>`，RPC 仅绑 `127.0.0.1`。
- RPC ping 成功（`aria2.getVersion` 返回版本）。
- 端口冲突时能换端口重试，不固定 6800。

**状态**：未执行（无 aria2 配置，无 RPC 客户端代码）。

---

## R-09 网络与代理连通性验证

**前置**：代理配置界面可读写；`IProxyResolver` 已实现。

**逐项验证**（`source/development-plan-ui.md` 第五十七节）：

- `github.com` 页面与 `/releases/latest` 重定向可达。
- `api.github.com`（REST 模式）可达，`If-None-Match` 生效返回 304。
- `release-assets.githubusercontent.com` 临时下载地址可达。
- 系统代理开关与"应用到 aria2"开关分别生效，四种组合行为符合 `source/feasibility-analysis.md` 第二十六节。
- PAC/WPAD 场景下，按**实际临时 URL** 解析代理结果，而非固定代理地址。

**状态**：未执行。

---

## 维护约定

- 命令或前置条件变化时更新对应条目；失败的处理方法写在条目内，不新建平行文档。
- 每条目的"状态"字段必须如实：`未执行` / `已执行（日期 + 结果摘要）`。
- 不把一次成功的本地输出固化为"该命令总是可用"。
