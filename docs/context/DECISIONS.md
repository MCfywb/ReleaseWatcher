# DECISIONS.md — 已确认决策

**收录标准**：用户明确确认，或源文档明确标注"最终确认 / 已冻结 / 不再考虑"。

**不收录**：文档中的"建议""可以""以后也许"——这类内容留在 `source/` 原文，或记入本文末「尚未决定」段。

- 核验日期：2026-12-06（范围：`source/` 两份文档 + 用户当日对目标框架的决定；`source/` 原文写 .NET 10，已被 D-01 替代）
- 来源标记：`F§N` = `source/feasibility-analysis.md` 第 N 节；`U§N` = `source/development-plan-ui.md` 第 N 节

---

## 一、技术基线与架构

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-01 | GUI 用 **WPF**，运行时 **.NET 11**（2026-12-06 由 .NET 10 升级；未来只向上升级 .NET） | 原生 Windows 桌面、长期可维护；本机已装 SDK 11.0.100，与目标一致，避免额外安装 | **不考虑** Tauri / WinUI 3 / Flutter / Electron 迁移。TFM 用 `net11.0-windows` | F§1 + 用户决定 2026-12-06 |
| D-51 | 系统主题（"跟随系统"）读注册表 `HKCU\...\Themes\Personalize\AppsUseLightTheme`：0 为深色，缺失按浅色 | 用户选定；官方支持路径，`net11.0-windows` 下无需额外包（实测构建通过） | `ISystemTheme` 接口在 Application，`SystemThemeProbe` 在 Infrastructure；App 层不得直接碰注册表 | 用户决定 2026-12-06 |
| D-52 | **平台基线：仅支持 Windows 11 24H2（10.0.26100）及以上**。四个项目 TFM 统一为 `net11.0-windows10.0.26100.0`；TFM 版本号只在 `Directory.Build.props` 的 `WindowsPlatformVersion` 定义一次；运行时由 `PlatformRequirements` 守卫，低于 24H2 弹一行错误后退出（code 1） | 用户指示：统一限制运行平台。集中定义避免四处漂移；Domain/Application 也绑定 Windows TFM，换取全项目 API 面一致（代价：失去跨平台复用，本项目不需要） | 安装包需设 Inno `MinVersion=10.0.26100`（Phase 9）；低于该版本的机器不做支持与验证 | 用户指示 2026-12-06 |
| D-53 | **概览恢复统计**：顶部一行三段「数字 + 名词」（监控 / 新版本 / 下载中），**不用卡片、图标、彩色块**。取代 D-48 中"删除统计"的部分，D-48 的"保留概览页"仍然有效 | 用户要求加统计；同时守住 D-44 的"无次要标签"——数字必须配名词才可读，故保留最短名词，去掉形容与说明 | 数字来自 `IWatchListSource.GetStats()`（Phase 2 换真实查询） | 用户指示 2026-12-06 |
| D-54 | **自绘标题栏**：`WindowStyle=None` + `WindowChrome`（CaptionHeight 40 = `Size.CaptionHeight`，ResizeBorderThickness 6，GlassFrameThickness 0），标题栏与窗口同底色、无标题文字，右侧自绘最小化/最大化/关闭；窗口圆角交 DWM（`DWMWA_WINDOW_CORNER_PREFERENCE=2`） | 用户要求"标题栏透明、与窗口融为一体"；App 名已在任务栏与窗口 Title，标题栏内不再重复 | 按钮需 `WindowChrome.IsHitTestVisibleInChrome=True`；拖动/双击最大化由 CaptionHeight 提供 | 用户指示 2026-12-06 |
| D-55 | **内嵌字体 汉仪旗黑 65简（HYQiHei 65J）**，`Resources/Fonts/zh-cn.ttf` 以 `<Resource>` 嵌入，`Font.Family` 用**绝对 pack URI**（主题字典在 `/Themes/` 下，相对路径会解析到 `/Themes/Resources/` 而静默回退） | 用户指定字体；绝对 URI 是唯一稳定写法，启动日志用 `GlyphTypeface.FontUri` 验证 | 商用字体授权见 `RISKS.md` R-17；字体回退不再依赖系统字体 | 用户指示 2026-12-06 |
| D-56 | **设置页主题切换**：三态分段（跟随系统/浅色/深色），选中即调 `ThemeManager.Apply` 并写回 `config.json` | 用户要求；顺带把主题做成唯一已持久化的设置（R-14 仍有其余控件未接线） | 其余设置项仍为静态，不得视为已生效 | 用户指示 2026-12-06 |
| D-02 | 单解决方案内 **4 个项目**：App / Domain / Application / Infrastructure，**不再过度拆分** | 边界够用即可，避免项目爆炸 | 新增项目需明确理由并记入本文 | F§28、F§58 |
| D-03 | 依赖注入与宿主用 `Microsoft.Extensions.Hosting`，MVVM 用 `CommunityToolkit.Mvvm` | 生态标准、与 DI/Logging/Config 一致 | — | F§76 |
| D-04 | 持久化用 **SQLite**；表最少 6 张：`repositories` `releases` `release_assets` `asset_rules` `download_tasks` `settings` | 单机轻量、无需服务端 | 语言偏好并入 `settings`，第一版不单独建表 | U§38 |
| D-50 | 数据访问用 **Dapper + 手写 SQL**（底层驱动 `Microsoft.Data.Sqlite`），不用 EF Core、不用原生 ADO.NET 样板 | 6 张表、查询形态简单，薄映射足够；SQL 成为唯一事实源，人与 AI 都能直接审阅 | 字段改名需同步改 SQL 与模型；两个包在 Phase 2 开工前安装（装包前仍需告知用户） | 用户选择 2026-12-06 |
| D-05 | **两个独立工作空间**：`ReleaseWatcher` 与 `ReleaseWatcher.LocalizationGenerator`，各自独立 `.slnx` | 主程序不被开发工具依赖污染；Generator 可独立分发/独立 CI | 主程序**不得**反向引用 Generator | F§34、F§36、F§77、F§78 |
| D-06 | 所有路径经 `IAppPaths` 统一提供；下载目录用 Windows Known Folder | 安装版/Portable 双形态、禁止硬编码用户目录 | 程序目录与数据目录分离 | F§71、U§40 |
| D-45 | **Portable 判定**：程序目录下存在 `ReleaseWatcher.portable` 标记文件即视为 Portable；否则为安装版 | 源文档只描述行为未给判据，需要一个明确、可复现的开关 | 数据目录随之切换；标记文件存在但目录不可写时**抛出可读异常**，不做静默回退 | 自定（Phase 0 实现），2026-12-06 |

---

## 二、Release 检测

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-07 | **双检测模式**：默认 `/releases/latest`（重定向取 Tag），可选 REST API | 100 仓库 × 15 分钟 ≈ 400 请求/小时，匿名 REST 易触发限流 | 统一抽象 `IGitHubReleaseDetector` → `ReleaseDetectionResult` | F§2、F§3、F§4 |
| D-08 | GitHub Token **可选**，不强制 | 降低入门门槛；高级用户可提高额度 | — | F§2、F§6 |
| D-09 | Token **不写日志、不明文保存**，用 Windows DPAPI / Credential Manager | 防泄露 | 亦**不写入** `config.json` | F§6、U§39 |
| D-10 | REST 模式保存 `ETag` / `Last-Modified` / `LastCheckedAt`，用 `If-None-Match` 取 304 | 把轮询开销降到极低 | — | F§7 |
| D-11 | **版本检测与 Release 详情解耦**：轮询只判"有没有新版本"，详情（Notes/Assets/Digest）在用户打开时按需取 | 避免每次轮询拉全量数据 | `ReleaseDetailsService` 承担详情 | F§3、F§9、U§30 |
| D-12 | 首次添加仓库建立 **Baseline**，记录当前版本且**不通知** | 避免"刚添加就提示新版本" | — | F§8 |
| D-13 | 启用 Pre-release 时，REST 模式由 `/releases/latest` 切换到 `/releases` 并自行筛选 | `/releases/latest` 不含预发布 | 可按仓库单独设置 | F§5、U§17 |

---

## 三、Asset 选择

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-14 | Asset 判定分两级：**硬过滤**（是否显示）+ **评分**（排序） | 过滤解决"能不能用"，评分解决"哪个最合适" | — | F§10、F§11、F§12 |
| D-15 | 规则**用户可编辑**，匹配方式限定 `Contains / StartsWith / EndsWith / Extension / Exact`，**第一版不支持 Regex** | 表达力够用、可解释、易调试 | 存 `asset_rules` 表，含 Scope/Priority/Enabled | F§13、U§27 |
| D-16 | "★ 推荐"需同时满足：最高分 ≥ 最低阈值 **且** 最高分 − 第二名 ≥ 最低差值；否则显示"无法确定最佳 Asset"交用户选择 | 防止误下错误平台安装包 | 阈值与差值可配 | F§14、U§19 |

---

## 四、下载（aria2）

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-17 | **安装包与 Portable 均不内置 aria2**；支持 External（用户指定）与 Managed（程序代下）两种模式 | 减小体积、规避分发与授权问题 | Managed 落 `runtime/aria2/`；安装版 `%LocalAppData%\ReleaseWatcher\`，Portable 同级 | F§15、F§16、F§17、F§67 |
| D-18 | aria2 只作下载引擎，经 **JSON-RPC**；`--enable-rpc=true --rpc-listen-all=false --rpc-listen-port=<随机> --rpc-secret=<随机>` | 443/底层网络细节与业务解耦；避免端口冲突与多实例互扰 | RPC 仅绑 `127.0.0.1`，**不得** `0.0.0.0`；不固定 6800 | F§18、F§19、F§20 |
| D-19 | 业务侧自持 `DownloadTask`（含 Gid/Status/Progress/Error 等），aria2 不作为业务数据库 | 引擎可替换、状态可恢复 | — | F§18、U§28 |
| D-20 | 三层拆分：`Aria2ProcessManager`（进程）/ `Aria2RpcClient`（RPC）/ `Aria2DownloadEngine`（业务能力），不合并为一个大类 | 职责单一、便于测试 | Application 层不得直接拼 RPC body | U§32、U§33、U§34、U§35 |
| D-21 | GitHub 下载链路：**Stable Asset URL → 程序取 Redirect → Temporary URL → 交给 aria2** | 本机网络下 `github.com` 可能不可达，但临时地址可达；这是本项目的核心网络适配 | — | F§21、F§22 |
| D-22 | 数据库只存 `StableAssetUrl`，**不长期保存** `TemporaryUrl` | 临时地址含签名/过期时间 | 每次运行重新解析 | F§23 |
| D-23 | 临时 URL 失效时：重新解析 Stable URL → 取新地址 → `aria2.changeUri()` → 续传 | 不因 CDN 地址过期而从 0 重下 | 对应状态 `TemporaryUrlExpired` | F§24、U§37 |

---

## 五、网络与代理

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-24 | 「使用 Windows 系统代理」与「将代理应用到 aria2」是**两个独立开关** | 两者作用对象不同，混在一个开关会无法排障 | 系统代理影响 API / Latest 页面 / 详情 / 临时地址解析 | F§25、F§26 |
| D-25 | PAC / WPAD 用 **WinHTTP 按实际 URL 解析**，不能只读一个固定代理地址 | PAC 可对同一主机返回 DIRECT 或不同 PROXY | `IProxyResolver.Resolve(url)` → Direct / HttpProxy / HttpsProxy | F§27、U§31 |

---

## 六、i18n

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-26 | **中文原文即 Source Key**（`"立即检查".LT()`），不用 `menu.settings` 式人造 key；TOML 左侧为中文、右侧为目标语言 | 代码可读性、无需维护 key 词表；借鉴 LazyTranslate 思路 | 源语言固定 `zh-CN` | F§29、F§30、F§40 |
| D-27 | 仍生成 `zh-CN.toml` 作为 Identity Catalogue | 验证 Key 完整性、统计覆盖率、作语言包模板 | `"设置" = "设置"` | F§41 |
| D-28 | 仅在**同一中文字符串语义不同**时使用 `Context`；不按控件类型滥用 Context | 滥用会使系统失去意义 | 例：打开仓库 vs 打开文件 | F§45、F§46 |
| D-29 | Generator 采用**增量合并**：新串新增、已有串保留原译文、源码中消失的串移入 `[obsolete]`；新语言缺失值写 `# LOC:TODO` | 防止重新生成覆盖人工翻译、改名导致翻译丢失 | 绝不 Delete + Regenerate | F§42、F§43、F§44、F§63 |
| D-30 | C# 扫描用 **Roslyn**，XAML 扫描用 **XML 解析**，不用 grep/正则 | 正则长期误判；需准确判定"确实被使用" | 识别 `"中文".LT()`、`"…{0}".LTF(x)`、`loc:L.Value`、`{loc:T …}` | F§61、F§62、U§43 |
| D-31 | Generator 只写 `localization/`，源码**只读**；通过 `--source-root` / `--output-root` 参数工作 | 工具不得反向改写源码 | 命令行子命令：`scan / build / validate / report` | F§39、F§59、F§60 |
| D-32 | 运行时 `ILanguageService` 提供 `Get / Get(context) / Format / Format(context) / SetLanguage`；切换语言不重启，经 `LanguageChanged` 刷新绑定 | 用户体验 | WPF 侧 `{loc:T 立即检查}`、`loc:L.Value`、`loc:L.Context` | F§47、F§48、F§50 |
| D-33 | 开发期语言源在 `localization/`，发布时复制到程序目录 `Languages/`；TOML **不嵌进 EXE** | 支持第三方语言包与后续远程更新 | TOML 带 `[meta] culture/version/source_culture` | F§51、F§52、F§55 |
| D-34 | 不直接依赖 LazyTranslate（其自我定位为内部使用、仅 WPF/VB.NET），只借鉴设计 | 生产风险 | 自研 C# 实现 | F§31、F§32、F§75 |
| D-47 | **LocalizationGenerator 推迟到真正需要时再做**；Phase 1 先用 `ILanguageService` 接口 + 中文直通实现 | 用户决定 2026-12-06；文案量因 D-44 大幅下降，人工维护成本低于工具成本 | 不阻塞 UI 施工；出现双语需求时再按 F§57 独立建工作空间 | 用户决定 2026-12-06 |

---

## 七、界面与交互

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-35 | 视觉方向 **Apple HIG 的内容组织 + Windows 原生外壳**（Apple-like，不是 macOS clone） | 层级清晰、克制；同时不破坏平台习惯 | **禁止**自绘 macOS 红黄绿按钮 / 菜单栏 / Title Bar | U§2、U§3、U§64 |
| D-36 | 字体用 `Segoe UI Variable`，**不打包** SF Pro / SF Symbols；8px 间距体系；圆角 Card 12 / Button 8 / Input 8 / Badge 6 | 平台一致、避免授权与混排问题 | 颜色不硬编码，集中到 `ThemeBrushes.xaml` | U§4、U§5、U§6、U§7 |
| D-37 | 一级导航只保留 **概览 / 检测列表 / 下载 / 设置** 四项；核心页为三栏 Split View | 产品定位聚焦，不做"下载器控制台" | 第一版不做：历史、统计、收藏、仓库市场、插件 | U§8、U§9、U§10、U§61 |
| D-38 | 状态**不只靠颜色**表达，必须配文字或图标；内部状态名不直接暴露给用户 | 可访问性与可理解性 | 例：`ResolvingUrl` → "正在获取下载地址…" | U§11、U§15、U§6 |
| D-39 | 技术信息（ETag、Rate Limit、RPC 等）收进「高级/诊断」，Dashboard 只呈现数量与最近事件 | 内容优先 | — | U§62 |
| D-44 | **文案极简原则**：删除口号、说明句、次要标签；控件必须自解释；若某页面必须依赖这些元素才能被理解，则**重做布局**，不补文案 | 用户指示；界面文字越少，扫读越快、维护成本越低 | 界面文字只允许四类：导航名 / 控件名 / 数据 / 一行错误。与原文 U§16–17、§20、§21 等"带描述"条款冲突处，按 `docs/plan/2026-12-06-ui-and-architecture.md` 第 7 节逐条登记替代 | 用户指示 2026-12-06 |
| D-46 | 主题切换用**双字典替换**（`Theme.Light.xaml` / `Theme.Dark.xaml` 键名一致，运行时替换 MergedDictionaries），不用 `ThemeDictionaries` | WPF 不提供 `ThemeDictionaries`（编译报 MC3074），该机制属 UWP/WinUI | 控件必须用 `DynamicResource` 引用画刷，切换才即时生效；`System`（跟随系统）探测尚未实现，暂按浅色并记录日志 | Phase 0 实测，2026-12-06 |
| D-48 | **保留「概览」页**，一级导航仍为四项（概览 / 检测列表 / 下载 / 设置）；但按 D-44 去掉三张「标签+数字」统计卡，页面内容改为最近发布列表，计数进侧栏 | 用户不采纳取消该页的提案；但统计卡的标签属 D-44 明令删除的次要标签 | 页面保留，视觉按 D-44 重做；不涉及数据模型与查询变更。**统计部分已由 D-53 取代**（用户 2026-12-06 要求加回，改为数字+名词三段） | 用户决定 2026-12-06 + D-44 |
| D-49 | 采纳计划中的工程决定：删 Commands/Queries 与 MediatR 式分发、按垂直切片施工、层级只用字号/字重/留白、每屏至多一个 accent 主操作、侧栏无品牌字样、空状态=空白+按钮、状态用点+字重、设置 9 组并 4 组、视觉值集中到 `Theme.xaml`、深浅色同一套 token、单 Window + DataTemplate 路由、每页一个 VM、UI 不直接 new HttpClient/Process、Phase 1 用假数据经 DI 替换 | 减少仪式与返工面 | 详见 `docs/plan/2026-12-06-ui-and-architecture.md` 第 2 节；用户未否决，2026-12-06 | 计划文件 + 用户默认采纳 |

---

## 八、调度、日志、发布

| ID | 决定 | 理由 | 范围 / 约束 | 来源 |
|---|---|---|---|---|
| D-40 | 用**单一 Scheduler** 每 30–60 秒唤醒、查 `NextCheckAt <= now`、`Semaphore` 限并发（默认 4）；**不**为每个仓库起 Timer | 避免定时器爆炸 | 默认间隔 30 分钟；可按仓库覆盖 5m/15m/30m/1h/6h/12h/1d | U§36、U§17 |
| D-41 | 日志用 `Microsoft.Extensions.Logging` 写 `logs/`，按 GitHub/Scheduler/Proxy/Aria2/Download/Localization/Database/UI 分类 | 排障可定位 | **禁止**写 Token、临时 URL、代理密码 | U§47 |
| D-42 | 发布形态：`dotnet publish`（Self-contained, win-x64）→ Inno Setup 安装包 + Portable ZIP，附 SHA-256，正式版做代码签名 | 两条分发路径 | 产物命名 `ReleaseWatcher-v<ver>-win-x64-Setup.exe` / `-Portable.zip` | F§67、F§68 |
| D-43 | 构建流水线顺序：`dotnet test` → Generator `validate` → publish → Installer → Portable → SHA-256 → Signing | 防止漏翻译/坏 TOML 混入发布 | 正式发布要求 Missing = 0 | F§73、F§74、U§59 |

---

## 九、已废弃 / 被替代的旧方案（保留原因，避免反复）

| 旧方案 | 替代者 | 放弃原因 | 来源 |
|---|---|---|---|
| 人造 i18n key（`menu.settings`、`repository.check_now`） | D-26 | 读代码不知显示内容，维护成本高 | F§29、F§30 |
| 把 LocalizationGenerator 放进主解决方案 | D-05 | 主程序被迫携带 Roslyn/TOML/扫描依赖；Generator 无法独立演进 | F§34 |
| 直接引用 LazyTranslate 包 | D-34 | 仅 WPF/VB.NET、内部使用、成熟度不足 | F§32 |
| 迁移到 Tauri / WinUI 3 / Flutter / Electron | D-01 | 已明确不考虑 | F§1 |
| 内置 aria2 到安装包 | D-17 | 体积与分发问题 | F§15 |
| 固定 RPC 端口 6800 | D-18 | 与用户已有 aria2/多实例冲突 | F§20 |
| 长期保存 TemporaryUrl | D-22 | 签名与过期失效 | F§23 |
| 以 **.NET 10** 作为基线（`net10.0-windows`） | D-01（升级为 .NET 11） | 用户 2026-12-06 决定升级；本机仅有 SDK 11.0.100，升级后环境即满足基线，无需另装 SDK。跨度仅一个版本，无迁移成本 | 用户决定 |

---

## 十、尚未决定 / 明确延后

| 项 | 现状 | 需谁决定 |
|---|---|---|
| 设置页各控件的持久化接线（间隔、并发、下载目录、开关） | 界面为静态，值未写入 `config.json` | Phase 1-d 续做 |
| 目录选择对话框与"更改下载目录" | 未实现 | Phase 1-d 续做 |
| Token 存储具体实现（DPAPI 用户范围 / Credential Manager） | 源文档只写"等机制" | 实现阶段定 |
| Generator 是否为独立 git 仓库、与主仓库的相对位置 | 仅知"独立工作空间" | 建工作空间前定 |
| Portable 判定判据（标记文件？`config.json` 存在性？） | 源文档仅描述行为 | 实现 `IAppPaths` 时定 |
| 远程语言包 / `language-manifest.toml` | 明确延后至 Phase 9 之后 | 后续 |
| ARM64、自动更新、复杂 Regex、自动安装 | 明确延后 | 后续 |
| GitHub Actions CI 落地 | 源文档为"推荐增加" | 用户确认 |

---

## 维护约定

- 新增已确认决定：追加到对应分组，填写来源与理由；不要只写结论。
- 决定被替代：从正文移除，移入第九节，注明替代者与原因。
- 建议类内容不得写入本文；"待核实"不得写成"已确认"。
