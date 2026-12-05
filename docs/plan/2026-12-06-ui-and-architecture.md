# 分层计划：Apple Notes 级简洁化 + Phase 0–1 施工

- 日期：2026-12-06
- 状态：**已答复并进入施工**（Phase 0 完成，见文末「执行记录」；Phase 1 待启动）
- 依据：`docs/context/source/` 两份冻结文档、`docs/context/DECISIONS.md`、用户当日指示（清除标语/提示文字/次要标签）
- 路径约定：本文出现的 `DECISIONS.md` / `MAP.md` / `RISKS.md` / `NOW.md` 均指 `../context/` 下同名文件；`source/…` 指 `../context/source/…`
- 本文是**施工计划**，不是决策权威。已确认的决定已迁入 `DECISIONS.md`（D-44～D-49），本文保留提案、排序与验收记录。

---

## 0. 不破坏承诺（先讲清边界）

**当前事实**：仓库零代码，无运行中功能，不存在回归面。因此"不破坏"的对象是有限且可枚举的：

| 对象 | 承诺 | 检查方式 |
|---|---|---|
| 文档层结构（AGENTS / INDEX / NOW / MAP / RUNBOOK / DECISIONS / RISKS / history） | 不重建、不改名、不重复权威源 | 相对链接校验 + 职责表比对 |
| 已确认技术决策 D-01～D-43 | **本次一条都不改** | 逐条比对 `DECISIONS.md` |
| 领域模型与状态机（Repository / Release / Asset / DownloadTask / 状态枚举） | 不动 | 与 UI 文档第二十四至三十七节比对 |
| 冻结规格中的"文案较多"条款 | **显式替代并登记**，不静默违背 | 第 7 节冲突表 |

本次改动范围只到**表现层与页面集合**，不触碰 Domain、检测、aria2、代理、i18n 机制。

---

## 1. 目标与范围

### 目标（一句话）

打开即内容：三个页面、每屏一个主操作、界面文字只保留导航名/控件名/数据/一行错误。用布局和层级承担解释，不用文案承担解释。

### 本期范围（Phase 0 + Phase 1）

- Phase 0：解决方案骨架、DI/Host、`IAppPaths`、`config.json`、主题 token、首次构建通过
- Phase 1：三页静态 UI（假数据）+ 三态（空/加载/错误）+ 深/浅色 + 键盘可达
- 一条**垂直切片**打通到"能看": 仓库列表 → Release 列表 → Release 详情（假数据）

### 本期不做

SQLite 建表、GitHub 检测、Asset 评分、aria2、代理、LocalizationGenerator、通知、托盘、安装包。

理由：先锁界面与骨架，再换数据源；替换点只有 DI 注册（见 5.3）。避免"业务写一半，UI 返工"。

---

## 2. 决策清单

每条决定同时回答三件事：**UX**（用户更快看到结果）、**DX**（改动更少、定位更快）、**AgentX**（智能体可预测、可验证、上下文更省）。

### 2.1 范围与架构

| ID | 决定 | UX 收益 | DX 收益 | AgentX 收益 | 状态 |
|---|---|---|---|---|---|
| A-1 | 取消独立「概览」页，导航收为 **检测列表 / 下载 / 设置** 三项；新版本数量作为侧栏项尾部的一个数字 | 启动即核心内容，少一次点击、少一屏认知负担 | 少 1 个 View/VM/查询，少 1 套图表与卡片样式 | 少一页需维护、少一份布局规则；路由表更短，读上下文更省 | **不采纳**（用户 2026-12-06）。改为 D-48：保留页面与四区导航，仅按 D-44 删除统计卡 |
| A-2 | 保留 4 项目分层，但**删除 Commands/Queries 目录与 MediatR 式分发**，服务直接注入 | 交互无中介延迟，状态更新路径短 | 少三层跳转，调试栈短 | 一个调用 = 一处代码，无需追 handler 注册 | 采纳（D-49） |
| A-3 | 数据访问用 **Dapper + 手写 SQL**，不用 EF Core | 启动快、行为可预期 | SQL 即事实，改字段不用改模型映射 | 全部 SQL 可 grep，无迁移魔法 | **采纳**（用户选择 2026-12-06，D-50） |
| A-4 | 施工顺序按**垂直切片**而非横向铺满：先一条端到端可见的链路 | 更早拿到可用路径 | 每步都能运行验证 | 每个切片自带验收点，不需全局理解 | 采纳（D-49） |
| A-5 | LocalizationGenerator 推迟；先 `ILanguageService` 接口 + zh-CN 直通实现 | 无感（中文用户） | 不必同时维护两套文案 | 减少一处待生成产物，避免半成品 TOML 干扰 | 采纳（用户：需要时再做，D-47） |

### 2.2 设计规范

| ID | 决定 | UX 收益 | DX 收益 | AgentX 收益 | 状态 |
|---|---|---|---|---|---|
| B-1 | **文案禁令**：删口号、说明句、次要标签；控件自解释；若必须靠文字才懂 → 改布局 | 扫读快，界面安静 | 少写文案、少 i18n 条目 | 生成 UI 时有明确禁令，不默认"补一句说明" | **已定（用户指示）** |
| B-2 | 层级只用**字号/字重/留白**表达，不靠分割线堆叠与彩色卡片 | 视觉噪音低，重点清楚 | 少写样式 | 样式集中在 token，无需逐控件覆盖 | 采纳 |
| B-3 | 每个上下文最多**一个 accent 主操作**，其余进 `⋯` | 视线有唯一落点 | 改动按钮不必重排工具栏 | 按钮数量可判定（可见 ≤1 accent） | 采纳 |
| B-4 | 侧栏不出现产品名与分区标语，只有 3 个导航项 + 底部设置 | 内容占比更大 | 少一层布局嵌套 | 侧栏结构固定，易核验 | 采纳 |
| B-5 | 空状态 = **空白 + 单一操作**，无标题、无说明、无插图 | 最快到达下一步 | 少一套空状态组件 | 空状态模板唯一，不可能各页各写 | 采纳 |
| B-6 | 状态用**点 + 字重**两种非文字手段叠加，不用彩色徽章/文字标签（错误除外，保留一行） | 不依赖颜色，也不啰嗦 | 少枚举→文案映射表 | 状态→视觉映射一张表，可断言 | 采纳 |
| B-7 | 设置页 9 组并成 **4 组**：通用 / 检测 / 下载 / 网络；每组 label + 控件，无描述段 | 一屏看完，找设置有路径 | 设置页 1 个 VM + 1 套行控件 | 行结构统一（label+control），可批量生成与核验 | 采纳 |
| B-8 | 全部视觉值收进 `Theme.xaml`（4 字号、6 间距、9 颜色、3 圆角）；控件内**禁止**硬编码颜色/字号 | 深/浅色一致、无突兀控件 | 改一处全局生效 | 可用 grep 断言违规数为 0 | 采纳 |
| B-9 | 深/浅色用同一套 token 的 `ThemeDictionaries`，不写两套布局 | 切换不闪、不丢控件 | 新增控件自动双色 | 不需要为每个控件写两遍 | 采纳 |

### 2.3 实现

| ID | 决定 | UX 收益 | DX 收益 | AgentX 收益 | 状态 |
|---|---|---|---|---|---|
| C-1 | Shell = 单 Window + `ContentControl` + `DataTemplate` 路由，不引入导航框架 | 切换无动画开销、无空白帧 | 无框架约定要学 | 三页入口一眼可数 | 采纳 |
| C-2 | 每页 1 个 VM，`ObservableProperty` / `RelayCommand`；页面状态单一来源 | 列表与详情不会不同步 | 状态改一处 | 状态字段可枚举，便于断言 | 采纳 |
| C-3 | UI 不直接 `new HttpClient/Process`，一律走 Application 接口 | 错误可统一呈现 | 可替换、可 mock | 依赖方向可静态检查 | 采纳 |
| C-4 | Phase 1 用 in-memory 假数据源，接口先定形 | 界面先可点 | 换真数据只改 DI 注册 | 替换点唯一，改动范围可预测 | 采纳 |

---

## 3. 架构调整

### 3.1 目标结构（Phase 0 结束后）

```text
ReleaseWatcher/
├── ReleaseWatcher.slnx
├── src/
│   ├── ReleaseWatcher.App/            WPF · net11.0-windows
│   │   ├── Shell/                     MainWindow + 路由
│   │   ├── Views/                     WatchListView, DownloadsView, SettingsView
│   │   ├── ViewModels/                同名 3 个
│   │   ├── Controls/                  SidebarItem, ListRow, SettingRow, ProgressRow
│   │   ├── Themes/                    Theme.xaml（唯一视觉 token 源）
│   │   └── Resources/
│   ├── ReleaseWatcher.Domain/         实体 + 状态枚举 + 规则（零依赖）
│   ├── ReleaseWatcher.Application/    抽象接口 + 用例服务
│   └── ReleaseWatcher.Infrastructure/ GitHub / Persistence / Aria2 / Proxy / Paths
├── localization/                      zh-CN.toml（Phase 1 可延后）
├── tests/
└── build/
```

依赖方向不可逆：`App → Application → Domain`，`Infrastructure → Application/Domain`；`App` 不直接引用 `Infrastructure` 的具体类型（通过 DI 注册）。

### 3.2 相对冻结规格的调整

| 项 | 规格原样 | 调整后 | 原因 |
|---|---|---|---|
| 项目数 | 4 | 4（不变） | 规格已明确"不再过度拆分" |
| Application 目录 | `Services / Commands / Queries / Abstractions` | `Services / Abstractions` | 无多入口分发需求，CQRS 是纯仪式 |
| 数据访问 | "SQLite" | SQLite + Dapper | 少一层映射，SQL 可直接审阅 |
| 页面数 | 4（含概览） | 3 | 见 A-1 |
| 设置分组 | 9 | 4 | 见 B-7 |
| View 层新增 `Themes/` | 无 | 有 | 视觉 token 需要单一来源（B-8） |

### 3.3 垂直切片（Phase 1 的可运行形态）

```text
假数据 RepositoryList → 选中 → Release 列表 → 选中 → 详情（Notes/Assets）→ 点"下载"只弹确认，不落盘
```

这条切片覆盖三栏布局、选中态、滚动、空态、错误态，是"界面是否成立"的最小证明。

---

## 4. 设计规范

### 4.1 Token（唯一来源：`Themes/Theme.xaml`）

| 类别 | 值 | 说明 |
|---|---|---|
| 间距 | 4 / 8 / 12 / 16 / 24 / 32 | 6 级，够用且不纠结 |
| 字号 | Title 20/600 · Body 15/400 · Meta 13/400 · Micro 12/400 | 4 级；不再引入 28/22/17 |
| 颜色 | 浅色 9 个画刷 + 深色同名 9 个画刷，分置 `Theme.Light.xaml` / `Theme.Dark.xaml` | WPF 无 `ThemeDictionaries`，改双字典运行时替换（D-46） |
| 颜色（浅） | bg `#F5F5F7` · surface `#FFFFFF` · text `#1D1D1F` · secondary `#6E6E73` · border `#14000000` · accent `#007AFF` · success `#34C759` · warning `#FF9500` · error `#FF3B30` | 9 个 |
| 颜色（深） | bg `#1E1E1E` · surface `#252525` · text `#F5F5F7` · secondary `#98989D` · border `#1FFFFFFF` · accent `#0A84FF` | 键名与浅色一致 |
| 圆角 | 6（选中）· 8（输入/按钮）· 10（对话框） | 3 级 |
| 描边 | 1px hairline，仅用于分栏与列表分隔 | 不用阴影 |
| 尺寸 | 侧栏 216 · 工具栏 52 · 列表行 40 · 侧栏项 32 · 内容内边距 24 | 窗口最小 1200×760，推荐 1440×900 |

### 4.2 布局

```text
┌───────────────────────────────────────────────┐
│ Windows Title Bar                             │
├──────────┬────────────────────────────────────┤
│ 检测列表 3│ [搜索]                    [＋] [⋯] │
│ 下载   2 │────────────────────────────────────┤
│          │                                    │
│          │  三栏时：仓库 240 | Release 280 | 详情  │
│          │                                    │
│ 设置      │                                    │
└──────────┴────────────────────────────────────┘
```

- 窗口 < 1280 时退化为两栏（仓库 + 详情，Release 作为详情内的段），不做三列挤压。
- 页面内不出现页面标题（窗口标题已有应用名，列表/详情自身有标题）。

### 4.3 文案规则

**允许出现的文字（四类，且仅四类）**

1. 导航名：检测列表 / 下载 / 设置
2. 控件名：搜索、添加、暂停、继续、打开文件夹、选择…
3. 数据：`v1.106.0`、`2 小时前`、`120 MB`、`76%`、计数 `3`
4. 一行错误：`GitHub 请求受限，配置 Token 可提高额度`

**禁止**

- 口号、欢迎语、产品定位句
- 控件下方的解释句（"GitHub 与应用网络请求将使用系统代理。"）
- 空状态标题与说明段、插图
- "暂无数据""No data" 一类占位
- 按钮内修饰词（"立即检查" → `检查`）
- 与窗口标题重复的页面标题

**判定方法**：把界面文字全部列出来，逐条问"删掉它，用户还能用吗？"能 → 删。

### 4.4 状态与异常

| 内部状态 | 呈现 | 文字 |
|---|---|---|
| UpToDate | 无标记，仅版本号 | 无 |
| NewRelease | 6px accent 圆点 + 行标题 600 字重 + 侧栏计数 +1 | 无 |
| Checking | 圆点位置换成 12px 转圈 | 无 |
| Error | 圆点换成 error 色 + **一行**说明 + 一个操作按钮 | 一行 |
| Download 进行中 | 主行 + 2px 进度条 + `76%` + `5.8 MB/s` | 无 |
| 临时地址过期 | 进度条不变，右上出现 `↻`，点击即重试 | 无 |

进度条替代"剩余约 5 分钟"这类推算文案；速度与百分比是数据，不是说明。

### 4.5 组件最小集（Phase 1 只做这些）

`SidebarItem` · `ListRow`（含 dot/计数/两行）· `DetailHeader` · `ToolbarButton`（图标）· `PrimaryButton` · `TextField`（搜索）· `SettingRow`（label + 控件）· `SelectButton`（承载当前路径）· `ProgressRow` · `Dialog`（标题 + 字段 + 取消/确认）。

不新增：卡片容器、彩色徽章、图标库、动画库。

---

## 5. 实现要点

### 5.1 Phase 0（骨架，1 个提交）

1. `dotnet new sln` → `ReleaseWatcher.slnx`；建 4 个项目（App 为 `net11.0-windows` + `UseWPF`）
2. App 接入 `Microsoft.Extensions.Hosting` + `CommunityToolkit.Mvvm`，`Program.cs`/`App.xaml.cs` 组合根
3. `Theme.xaml` 落 4.1 全部 token；颜色拆到 `Theme.Light.xaml` / `Theme.Dark.xaml`，由 `ThemeManager` 切换（**实测修正**：WPF 不支持 `ThemeDictionaries`）
4. `IAppPaths` + `AppPathProvider`（安装版/Portable 双形态，按 `MAP.md` 第三节）
5. `config.json` 读写（`Microsoft.Extensions.Configuration.Json`）
6. **首次构建**，记录实际 TFM 输出

### 5.2 Phase 1（静态 UI，按页提交，最多 4 个提交）

1. Shell + 侧栏 + 工具栏（含搜索框与 `＋`）
2. 检测列表三栏（假数据 8 条，含 1 条 NewRelease、1 条 Error、1 条 Checking）
3. 详情区（Release Notes 折叠、Assets 列表、推荐项仅星标）
4. 下载页（2 条：进行中 + 完成）+ 设置页（4 组）
5. 三态巡检：每页用假数据开关切到 空 / 加载 / 错误，截图存档到 `build/ui-snapshots/`

### 5.3 替换点（保证后续不返工）

| 假数据 | 替换时机 | 唯一改动位置 |
|---|---|---|
| `InMemoryRepositorySource` | Phase 2 接 SQLite | `App.xaml.cs` 的 DI 注册 |
| `FakeReleaseDetails` | Phase 3 接 GitHub | 同上 |
| `NullDownloadEngine` | Phase 5 接 aria2 | 同上 |

**约定**：Phase 1 期间不得在 View/VM 里出现 `new XxxService()`；一切经构造注入。否则替换点会扩散。

### 5.4 风险控制

- 每完成一步即 `dotnet build`，不积累未验证代码。
- 每步一个 commit（约定见 `AGENTS.md` 第九节）；**不 push**，等你通知。
- 若 `net11.0-windows` 构建失败 → 停下来报告错误原文（`RISKS.md` R-05 的残余项），不改 TFM 绕过。

---

## 6. 验证清单

### 6.1 构建与静态检查

- [ ] `dotnet build ReleaseWatcher.slnx -c Debug` 退出码 0；记录 error/warning 数与四个项目实际 TFM
- [ ] `grep -rn "#[0-9A-Fa-f]\{6\}" src/ReleaseWatcher.App --include=*.xaml` 结果**仅**出现在 `Theme.xaml`
- [ ] `grep -rn "new .*Service()" src/ReleaseWatcher.App` 命中 0（组合根除外）
- [ ] 项目依赖方向：App 未直接 `using ReleaseWatcher.Infrastructure.*` 的具体类型（仅 DI 注册处）

### 6.2 界面

- [ ] 1200×760、1440×900 两档各页无横向滚动、无文字截断、无控件重叠
- [ ] 窗口缩到 1280 以下，检测列表退化为两栏且 Release 段仍可达
- [ ] 深/浅色切换：无未着色控件、无白底白字、hairline 可见
- [ ] 侧栏选中态：圆角矩形 6，不用胶囊，不用彩色条
- [ ] 每屏 accent 主操作 ≤ 1 个

### 6.3 文案（本次的核心验收）

- [ ] 导出全部可见字符串，逐条归入"导航/控件/数据/一行错误"四类；**出现第五类即不合格**
- [ ] 空状态页面：除工具栏操作外无任何文字
- [ ] 错误态：只有一行文字 + 一个操作
- [ ] 全文搜索"暂无""欢迎""点击""提示""说明""请"等词，界面层命中 0

### 6.4 交互

- [ ] Tab 顺序：侧栏 → 搜索 → 列表 → 详情 → 操作；焦点环可见
- [ ] Esc 关闭对话框；Enter 触发对话框默认按钮
- [ ] 列表 ↑↓ 切换选中，详情同步更新（假数据下）
- [ ] 三态（空/加载/错误）每页均可通过假数据开关到达，截图存 `build/ui-snapshots/`

### 6.5 文档一致性

- [ ] `DECISIONS.md` 中 D-01～D-43 无任何改动
- [ ] 本文第 7 节冲突表与实现一致（实现了却没登记 = 不合格）
- [ ] 全部相对链接可解析；本次改动未覆盖既有文档成果

### 6.6 交付节奏

- [ ] 每次改动后自动 commit，说明含 `类型: 摘要`
- [ ] 全程不 push；需要发布时等你明确指令并经 `127.0.0.1:7897`

---

## 7. 与冻结规格的冲突登记

简化必然与原文部分条款冲突。**登记后替代，不静默违背。**

| 原文条款 | 原文要求 | 现决定 | 理由 |
|---|---|---|---|
| U§9 概览页 | 三张统计卡 + 最近发布 | **保留页面**（D-48），但删掉三张统计卡，内容改为最近发布列表，计数进侧栏 | 统计卡是"标签+数字"，正是 D-44 要删的次要标签；核心信息在列表 |
| U§10 / U§61 四区导航 | 概览/检测列表/下载/设置 | **保留四项**（A-1 不采纳） | 用户决定保留概览页 |
| U§16–17 设置页 | 分组 + 标题 + **描述** + 控件 | 分组 + label + 控件 | 描述句是典型提示文字 |
| U§20 空状态 | 图标 + 标题 + 说明段 + 按钮 | 空白 + 按钮 | 说明段在用户已经想加仓库时无信息量 |
| U§21 错误态 | 三行解释 | 一行 + 按钮 | 保留最小可行动信息 |
| U§11 仓库行 | 图标 + owner/repo + 版本 + `● 已更新` 文字 | 名称 + 版本 + 点/字重 | 状态字是次要标签；点+字重已足够 |
| U§13 Asset 推荐 | `★ 推荐` 文字徽标 | 仅星标 | 星标语义固定 |
| U§6 侧栏选中 | 浅色胶囊 | 圆角矩形 6 | 胶囊在紧凑行高下显得浮夸 |
| U§29 Service 划分含 Commands/Queries | 保留目录 | 删除 | 无分发需求 |
| U§8 侧栏顶部品牌 | `ReleaseWatcher` 字样 | 删除 | 与窗口标题重复 |
| F§73–74 i18n 生成链 | Phase 2 即建 Generator | 推迟到双语需求出现 | 文案量大幅下降后，人工维护成本已低于工具成本 |

**未冲突、明确保留**：双检测模式、ETag、Baseline、Asset 硬过滤+评分+置信度、外部 aria2 + JSON-RPC 随机端口、Stable→Temporary URL 与过期续传、两个独立代理开关、PAC/WPAD per-URL、中文原文为 i18n Key、双工作空间边界、Installer + Portable、`IAppPaths` 路径分离。

---

## 8. 三项确认的答复（2026-12-06）

| 项 | 提案 | 答复 | 落地 |
|---|---|---|---|
| A-1 | 取消概览页 | **不采纳** | D-48：保留页面与四区导航，仅按 D-44 删统计卡 |
| A-3 | Dapper + 手写 SQL | **选 Dapper** | D-50；Phase 2 开工前安装 `Dapper` 与 `Microsoft.Data.Sqlite` |
| A-5 | Generator 推迟 | **需要时再做** | D-47 |

其余工程决定（A-2、A-4、B-2～B-9、C-1～C-4、第四节数值、第五节顺序）按 D-49 采纳执行。

---

## 执行记录

### Phase 0（2026-12-06，已完成）

| 步骤 | 结果 |
|---|---|
| `ReleaseWatcher.slnx` + 4 项目 | 完成。App/Infrastructure `net11.0-windows`，Domain/Application `net11.0` |
| Host/DI 组合根 | 完成。`App.xaml.cs` 注册 `IAppPaths`、`IConfigStore`、`ThemeManager`、`ShellWindow` |
| 主题 token | 完成。`Theme.xaml` + `Theme.Light.xaml` / `Theme.Dark.xaml` + `ThemeManager` |
| `IAppPaths` | 完成。安装版/Portable 双形态 + Known Folder Downloads + 目录创建失败给可读异常 |
| `config.json` | 完成。`JsonConfigStore` 读写；损坏时备份为 `.corrupt` 并回落默认值 |
| 首次构建 | **通过：0 警告 0 错误**（`RUNBOOK.md` R-01） |

**实测偏差**

- WPF 不支持 `ThemeDictionaries`（MC3074）→ 改双字典替换（D-46）。
- `Microsoft.Extensions.Logging.Abstractions` 在 `net11.0-windows` 下由框架隐式提供，显式引用触发 NU1510 → 已移除该引用。
- 命名空间成员 `ReleaseWatcher.Application` 会遮蔽 `System.Windows.Application`，`App` 类与 `ThemeManager` 内必须写全限定名。
- **未执行运行验证**：未启动 GUI 窗口，`RUNBOOK.md` R-05 仍为未执行。

---

### Phase 1（2026-12-06，已完成静态界面）

| 项 | 结果 |
|---|---|
| 外壳 | 侧栏 216 宽、4 项（概览/检测列表/下载/设置），内容区 `Surface` 底 + 左侧 hairline；无产品名、无分区标语 |
| 路由 | 单 `ContentControl` + 4 个 `DataTemplate`，按 VM 类型选视图 |
| 概览 | 最近发布列表：`Owner / Name` + Tag + 时间 + 新版本圆点；**无统计卡**（D-44/D-48） |
| 检测列表 | 三栏 240/280/剩余：仓库（名字 + owner + 状态点 + 新版本数）→ Release（Tag + 时间 + 新点）→ 详情（Tag 标题 + 仓库 + 时间 + Assets + 备注） |
| Asset 行 | 星标（仅推荐项）+ 名称 + 大小 + 「下载」ghost 按钮；底部「显示 N 个」 |
| 下载 | 2 行：标题 + 文件名 + 2px 进度条 + 体积 + 速度；进行中显示「暂停」，完成显示「打开文件夹」 |
| 设置 | 4 组（通用/检测/下载/网络），行 = label + 控件，无描述段；下载目录显示真实 Known Folder 路径 |
| 控件样式 | 列表项（32/40 高、圆角 6、浅色选中）、主按钮、ghost 按钮、开关（18 方框）、2px 进度条 |
| 假数据源 | `InMemoryWatchListSource`（6 仓库 / 7 Release / 详情含 Assets），替换点仅 DI 一行 |

**运行期证据（冒烟，非视觉验收）**

```text
info: ThemeManager  外观已应用：System（深色=True）
info: App           启动完成 IsPortable=False DataDirectory=…\AppData\Local\ReleaseWatcher DownloadDirectory=…\Downloads
```

窗口标题 `ReleaseWatcher` 出现、进程存活、数据目录 `cache/logs/runtime` 创建成功、进程已关闭无残留。

**仍未做**：视觉验收（两档窗口、深浅色逐控件、Tab 顺序、空/加载/错误三态）；设置页控件持久化（R-14）；工具栏与「添加仓库」对话框；Asset 规则编辑器。

---

## 附：执行顺序总览

```text
Phase 0 骨架（1 commit）✅ 已完成
   ↓
Phase 1-a~d 外壳 + 四页界面（合并为 1 commit）✅ 已完成
   ↓
Phase 1-b 概览 + 检测列表三栏（1 commit）
   ↓
Phase 1-c 详情 + Assets（1 commit）
   ↓
Phase 1-d 下载 + 设置（1 commit）
   ↓
三态巡检 + 文案审计（1 commit，含截图）
   ↓
等你验收 → 决定是否进入 Phase 2（SQLite + Repository CRUD）
```
