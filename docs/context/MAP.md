# MAP.md — 目录、版本、配置与运行路径映射

**用途**：定位"某样东西应该在哪、运行时在哪落地"。目录结构的**权威图示**在 `source/feasibility-analysis.md` 第二十八、五十七、五十八、七十七节；本文件只记录必要关系与**实际核对结果**。

- 核验日期：2026-12-06（范围：本仓库实际目录；运行期路径均为**规划**，未安装验证）

---

## 一、实际目录（当前，已核验 2026-12-06）

```text
D:/code/ReleaseWatcher/
├── .git/
├── .gitignore
├── AGENTS.md
├── PROJECT_INDEX.md
├── ReleaseWatcher.slnx
├── docs/
│   ├── context/{NOW,MAP,RUNBOOK,DECISIONS,RISKS}.md
│   ├── context/source/{README,feasibility-analysis,development-plan-ui}.md
│   └── plan/2026-12-06-ui-and-architecture.md
├── history/README.md
└── src/
    ├── ReleaseWatcher.App/            net11.0-windows · WPF
    │   ├── App.xaml(.cs)              组合根：Host + DI + 主题 + 窗口；页面 DataTemplate 路由；启动时校验字体
    │   ├── PlatformRequirements.cs    Windows 11 24H2 守卫
    │   ├── Shell/ShellWindow.xaml(.cs) 自绘标题栏（WindowChrome）+ 侧栏（4 项）+ 内容区；DWM 圆角
    │   ├── Views/                     OverviewView / WatchListView / DownloadsView / SettingsView
    │   ├── ViewModels/                ShellViewModel + 4 个 PageViewModel（每页一个）
    │   ├── Data/InMemoryWatchListSource.cs  Phase 1 假数据源（替换点）
    │   ├── Resources/Fonts/zh-cn.ttf  内嵌字体 汉仪旗黑 65简（12.0 MB）
    │   └── Themes/                    Theme.xaml（与主题无关 token）
    │                                  Theme.Light.xaml / Theme.Dark.xaml（12 个画刷）
    │                                  Controls.xaml（列表/按钮/开关/进度条/窗口按钮/分段控件）
    │                                  ThemeManager.cs（双字典切换）
    ├── ReleaseWatcher.Domain/         net11.0 · 空（Phase 2 起放实体）
    ├── ReleaseWatcher.Application/    net11.0
    │   ├── Abstractions/              IAppPaths、IConfigStore、ISystemTheme、IWatchListSource
    │   ├── Configuration/AppConfig.cs
    │   └── Models/WatchListModels.cs  RepositorySummary / ReleaseSummary / AssetSummary / ReleaseDetail
    └── ReleaseWatcher.Infrastructure/ net11.0-windows
        ├── Configuration/JsonConfigStore.cs
        ├── Paths/AppPathProvider.cs
        └── Windows/                   KnownFolders.cs（Downloads Known Folder）
                                       SystemThemeProbe.cs（注册表深浅色）
```

**不存在**：`localization/`、`tests/`、`build/`。Phase 0 之后仍无数据库、无 GitHub、无 aria2 代码。

### 项目引用与包（Phase 0 实测）

| 项目 | TFM | 引用 | 包 |
|---|---|---|---|
| App | `net11.0-windows10.0.26100.0` | Application、Domain、Infrastructure | `Microsoft.Extensions.Hosting`、`CommunityToolkit.Mvvm` 8.4.2 |
| Application | `net11.0-windows10.0.26100.0` | Domain | 无 |
| Domain | `net11.0-windows10.0.26100.0` | 无 | 无 |
| Infrastructure | `net11.0-windows10.0.26100.0` | Application、Domain | 无（`Microsoft.Extensions.Logging.Abstractions` 由框架隐式提供，显式引用会触发 NU1510，已移除） |

四个项目的 TFM 都引用 `Directory.Build.props` 的 `WindowsPlatformVersion`（当前 `10.0.26100.0`），**改一处即全局生效**；同时设 `SupportedOSPlatformVersion` 为同一值。平台基线决策见 `DECISIONS.md` D-52。

依赖方向：`App → Application → Domain`，`Infrastructure → Application/Domain`；`App` 仅在组合根接触 `Infrastructure` 的具体类型。

**命名陷阱**：`ReleaseWatcher.Application` 是命名空间成员，会遮蔽 `System.Windows.Application`。在 `ReleaseWatcher.App.*` 命名空间内必须写全限定名 `System.Windows.Application`（using 别名无效）。

---

## 二、目标目录（规划，未创建）

```text
ReleaseWatcher/                 ← 工作空间 1（本仓库）
├── ReleaseWatcher.slnx
├── src/
│   ├── ReleaseWatcher.App/            WPF 表现层（Views/ViewModels/Controls/Tray/Windows/Resources）
│   ├── ReleaseWatcher.Domain/         实体、枚举、规则、值对象（无外部依赖）
│   ├── ReleaseWatcher.Application/    用例、服务、命令、查询、抽象接口
│   └── ReleaseWatcher.Infrastructure/ GitHub / Proxy / Aria2 / Persistence / Windows / Localization 实现
├── localization/                       zh-CN.toml / en-US.toml / ja-JP.toml（Generator 输出）
├── tests/
└── build/
```

```text
ReleaseWatcher.LocalizationGenerator/   ← 工作空间 2（独立仓库/目录，当前不存在）
├── ReleaseWatcher.LocalizationGenerator.slnx
├── src/ReleaseWatcher.LocalizationGenerator/   Scanning / Catalogue / Toml / Reports
└── tests/
```

### 工作空间边界（不可违反）

```text
Generator --(扫描 src/, 只读)--> ReleaseWatcher 源码
Generator --(写入)--> ReleaseWatcher/localization/*.toml
localization/*.toml --(发布时复制)--> 程序目录 /Languages/*.toml
ReleaseWatcher.exe --(运行时读取)--> /Languages/*.toml
```

- `ReleaseWatcher` **不得** `ProjectReference` 到 Generator，也不得引入 Roslyn / TOML 解析 / 代码扫描依赖。
- Generator 通过 `--source-root` / `--output-root` 参数工作，不修改源码，只写 `localization/`。
- 待核实：Generator 目录与主仓库的相对位置（源文档示例为同级目录），以及是否作为独立 git 仓库。

---

## 三、运行期路径映射（规划；来源：第二十五、五十三、五十四、六十七至七十二节）

| 类别 | 安装版（Installer） | Portable |
|---|---|---|
| 程序目录 | `%LocalAppData%\Programs\ReleaseWatcher\` | `<PortableDirectory>\` |
| 语言文件 | `…\Programs\ReleaseWatcher\Languages\` | `<PortableDirectory>\Languages\` |
| 配置文件 | `%LocalAppData%\ReleaseWatcher\config.json` | `<PortableDirectory>\config.json` |
| 数据库 | `%LocalAppData%\ReleaseWatcher\app.db` | `<PortableDirectory>\app.db` |
| 日志 | `%LocalAppData%\ReleaseWatcher\logs\` | `<PortableDirectory>\logs\` |
| 缓存 | `%LocalAppData%\ReleaseWatcher\cache\` | `<PortableDirectory>\cache\`（规划推定，源文档 Portable 段未列 cache） |
| aria2 运行时 | `%LocalAppData%\ReleaseWatcher\runtime\aria2\` | `<PortableDirectory>\runtime\aria2\` |
| 下载文件 | Windows `Downloads` Known Folder（用户可改） | 同左 |

要点：

- **程序目录与数据目录必须分离**（安装版尤其如此）；Portable 形态下两者重合于 EXE 同级目录。
- 下载目录与数据目录**必须分离**，安装包不堆在程序目录。
- 下载目录用 Windows Known Folder API 获取，**禁止硬编码** `C:\Users\<User>\Downloads`。
- 统一由 `IAppPaths` 暴露：`AppDirectory / DataDirectory / ConfigFile / DatabaseFile / LogDirectory / CacheDirectory / RuntimeDirectory / LanguageDirectory / DownloadDirectory`。任何组件不得自行拼路径。

---

## 四、版本口径（规划）

| 版本 | 载体 | 说明 |
|---|---|---|
| 程序版本 | 程序集/安装包 | 发布产物命名 `ReleaseWatcher-v1.0.0-win-x64-Setup.exe`、`ReleaseWatcher-v1.0.0-win-x64-Portable.zip` || 语言包版本 | 每个 TOML 的 `[meta] version` | 与程序版本**独立**演进 |
| 源语言 | TOML `[meta] source_culture = "zh-CN"` | 固定 |
| 远程语言包 | `language-manifest.toml`（`[locales.<culture>] version / file`） | Phase 9 之后，属延后项 |

---

## 五、构建与部署配置（规划）

| 项 | 值 | 来源 |
|---|---|---|
| 目标框架 | `net11.0-windows10.0.26100.0`（四个项目一致，版本号来自 `Directory.Build.props`） | DECISIONS D-01 / D-52 |
| 最低系统 | **Windows 11 24H2（10.0.26100）**，仅 x64 验证 | D-52 |
| 平台守卫 | 启动最先执行 `OperatingSystem.IsWindowsVersionAtLeast(10, 0, 26100)`；不满足则一行错误 + 退出码 1 | `src/ReleaseWatcher.App/PlatformRequirements.cs` |
| 平台 | `win-x64`（ARM64 延后） | 第六十、六十七节 |
| 部署方式 | Self-contained | 第六十七、七十六节 |
| 安装包 | Inno Setup | 第六十七节 |
| 便携包 | ZIP | 第六十八节 |
| 配置文件 | `config.json`（**camelCase 键**，与规格第三十九节一致；读取时忽略大小写） | UI 文档第三十九节 |
| 数据库 | SQLite，表：`repositories` `releases` `release_assets` `asset_rules` `download_tasks` `settings` | UI 文档第三十八节 |
| 密钥 | GitHub Token **不入** `config.json`，走 Windows 安全存储 | 第六、三十九节 |

§ 已核验（2026-12-06）：本机 `dotnet --list-sdks` 为 `11.0.100`，运行时 `Microsoft.WindowsDesktop.App 11.0.0` 存在；系统 `10.0.26300`（Windows 11 25H2 级别）满足 24H2 基线，`net11.0-windows10.0.26100.0` 构建与启动均已实测。

---

## 六、映射变更时

目录、路径、TFM、打包方式、语言文件落点发生变化时，更新本文件对应行，并在 `history/README.md` 追加一条归档记录（迁移原因）。不要在 `DECISIONS.md` 与 `RUNBOOK.md` 重复维护同一张映射表。
