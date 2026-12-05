
# ReleaseWatcher
## Windows GitHub Release 监控与下载管理器

技术基线：

```text
WPF
.NET 10
SQLite
GitHub Latest Release / REST API
外部 aria2c + JSON-RPC
Windows System Proxy / PAC / WPAD
TOML i18n
独立 Localization Generator
Installer EXE
Portable ZIP
```

---

# 一、整体开发原则

项目分成四个核心层：

```text
WPF UI
   ↓
Application
   ↓
Domain
   ↓
Infrastructure
```

再独立存在一个：

```text
ReleaseWatcher.LocalizationGenerator
```

专门扫描 ReleaseWatcher 源码并维护 TOML。

最终结构：

```text
Development/
│
├── ReleaseWatcher/
│   ├── ReleaseWatcher.slnx
│   ├── src/
│   │   ├── ReleaseWatcher.App/
│   │   ├── ReleaseWatcher.Domain/
│   │   ├── ReleaseWatcher.Application/
│   │   └── ReleaseWatcher.Infrastructure/
│   ├── localization/
│   │   ├── zh-CN.toml
│   │   └── en-US.toml
│   ├── tests/
│   └── build/
│
└── ReleaseWatcher.LocalizationGenerator/
    ├── ReleaseWatcher.LocalizationGenerator.slnx
    ├── src/
    └── tests/
```

两个 Solution 不互相引用。

Localization Generator 只是：

```text
扫描 ReleaseWatcher
        ↓
生成/更新 localization/*.toml
```

ReleaseWatcher 运行时只负责：

```text
读取 Languages/*.toml
```

---

# 二、前端 UI 总体设计方向

## 2.1 Apple HIG 的设计原则

采用以下原则：

**清晰层级**

用户首先看到：

```text
当前页面
↓
当前状态
↓
主要内容
↓
次要操作
```

而不是把所有按钮同时摆出来。

**Split View**

Apple 对桌面应用非常强调分栏结构，尤其适合“列表 → 详细内容”的工作流。你的 Repository、Release、Download 都非常适合这种模式。

**Toolbar**

顶部只放：

```text
页面标题
搜索
当前页面核心操作
More / 设置类操作
```

不要塞大量按钮。Apple 当前 HIG 也建议控制 Toolbar 分组数量，避免拥挤。

**渐进披露**

默认只展示最重要的信息，复杂信息通过：

```text
展开
详情
More
Advanced
```

再显示。Apple 当前 Layout 指南也强调使用 progressive disclosure 减少初始界面的复杂度。

---

# 三、特别注意：不要做成“假 macOS”

虽然视觉规范参考 Apple，但这是 Windows 程序。

不要：

```text
模仿 macOS 红黄绿窗口按钮
模仿 macOS 菜单栏
强行绘制 macOS Title Bar
```

Apple 自己的 HIG 也建议避免自定义窗口框架和系统窗口控件。

最终采用：

```text
Windows 原生窗口
+
Apple 风格的内容布局
+
Apple 风格的留白
+
Apple 风格的控件层级
+
Apple 风格的视觉克制
```

也就是：

> **Apple-like，不是 macOS clone。**

---

# 四、视觉设计规范

## 4.1 主体结构

建议默认窗口：

```text
最小尺寸：1200 × 760
推荐尺寸：1440 × 900
```

布局：

```text
┌──────────────────────────────────────────────────────────┐
│ Windows Title Bar                                        │
├───────────────┬──────────────────────────────────────────┤
│               │ Toolbar                                  │
│   Sidebar     ├──────────────────────────────────────────┤
│               │                                          │
│               │                Content                   │
│               │                                          │
│               │                                          │
│               │                                          │
└───────────────┴──────────────────────────────────────────┘
```

Sidebar：

```text
宽度：220~250
```

Toolbar：

```text
高度：56~64
```

Content：

```text
Horizontal Padding：28~32
Vertical Padding：24~32
```

整个 UI 建议采用 **8px 基础间距体系**：

```text
8
16
24
32
40
48
```

---

# 五、字体

Apple HIG 强调优先使用系统字体，并且 Apple 明确不建议把 Apple 系统字体作为应用自己的字体资源打包。

因此你的 Windows 程序：

> **不要把 SF Pro / SF Symbols 当作程序依赖。**

推荐：

```text
Segoe UI Variable
```

作为 Windows UI 字体。

字体层级：

```text
Page Title      28~32 / Semibold
Section Title   20~22 / Semibold
Card Title      16~17 / Semibold
Body            14~15 / Regular
Secondary       13~14 / Regular
Caption         12~13
```

中文正文推荐：

```text
Segoe UI Variable
```

如果实际测试发现中文显示效果不理想，可以把中文字体 fallback 到系统中文字体，但不要人为把多个字体混合到整个 UI。

---

# 六、颜色体系

不要做“彩色软件”。

主界面整体：

```text
Background
#F5F5F7 风格的浅灰

Surface
接近纯白

Primary Text
接近黑色

Secondary Text
中性灰

Divider
低对比灰

Accent
蓝色

Success
绿色

Warning
橙色

Error
红色
```

但是实际实现不要把颜色硬编码进每个控件。

定义：

```text
ThemeBrushes.xaml
```

例如：

```text
Brush.Background.Primary
Brush.Background.Secondary
Brush.Surface
Brush.Text.Primary
Brush.Text.Secondary
Brush.Border
Brush.Accent
Brush.Success
Brush.Warning
Brush.Error
```

Apple 当前 HIG 强调颜色应该承担明确语义，不要同时给不同含义使用同一种颜色，也不要只靠颜色传达状态。

所以：

```text
新版本
● 蓝色圆点
NEW
```

而不是单纯：

```text
红色 = 新版本
```

---

# 七、圆角与阴影

整体视觉：

```text
少阴影
少边框
轻圆角
大量留白
```

推荐：

```text
Card Radius       12
Button Radius      8
Input Radius       8
Badge Radius       6
```

不要：

```text
20px~30px 巨大圆角
厚重投影
大量渐变
```

目标是：

> “轻、静、清晰”。

---

# 八、主导航

Sidebar：

```text
ReleaseWatcher

──────────────

◉ 概览
○ 检测列表
○ 下载

──────────────

○ 设置
```

选中状态：

```text
浅色背景胶囊
+
Accent 图标
+
Semibold 文本
```

不要使用：

```text
巨大的彩色选中条
```

---

# 九、页面一：Dashboard / 概览

这是整个程序启动后的首页。

## UI Preview

```text
┌───────────────────────────────────────────────────────────────┐
│  ReleaseWatcher                              🔍        ⋯      │
├───────────────┬───────────────────────────────────────────────┤
│               │                                               │
│ ◉ 概览         │ 概览                                          │
│               │                                               │
│ ○ 检测列表     │ 最近状态                                      │
│               │                                               │
│ ○ 下载         │ ┌──────────┐ ┌──────────┐ ┌──────────┐      │
│               │ │ 监控项目  │ │ 新版本   │ │ 下载中   │      │
│               │ │    42     │ │    3     │ │    2     │      │
│               │ └──────────┘ └──────────┘ └──────────┘      │
│               │                                               │
│───────────────│ 最近发布                                      │
│               │                                               │
│ ⚙ 设置        │ ┌─────────────────────────────────────────┐   │
│               │ │ VS Code                         v1.106.0 │   │
│               │ │ Microsoft / vscode                       │   │
│               │ │ 2 小时前                    新版本        │   │
│               │ └─────────────────────────────────────────┘   │
│               │                                               │
│               │ ┌─────────────────────────────────────────┐   │
│               │ │ 7-Zip                          v25.01    │   │
│               │ │ ip7z / 7zip                               │   │
│               │ │ 昨天                         已查看       │   │
│               │ └─────────────────────────────────────────┘   │
└───────────────┴───────────────────────────────────────────────┘
```

Dashboard 不显示大量技术细节。

重点显示：

```text
监控项目数量
新 Release
下载任务
最近 Release
错误
```

---

# 十、页面二：检测列表

这是整个程序最核心的页面。

采用：

> **Sidebar + Repository List + Release Detail**

## UI Preview

```text
┌──────────────────────────────────────────────────────────────────┐
│ 检测列表                              🔍 搜索        ＋ 添加仓库 │
├──────────────┬──────────────────────┬────────────────────────────┤
│ 仓库         │ Release              │ Release 详情                │
│              │                      │                            │
│ 🔵 vscode    │ v1.106.0             │ v1.106.0                  │
│ Microsoft    │ 最新                  │ Stable                     │
│              │                      │ Microsoft / vscode         │
│ 🟢 7zip      │ v25.01               │                            │
│ ip7z         │ 最新                  │ 发布于 2 小时前              │
│              │                      │                            │
│ 🟠 aria2     │ v1.37.0              │ Release Notes              │
│ aria2        │ 昨天                  │ ────────────────────────── │
│              │                      │ ...                        │
│ 🟣 PowerToys │ v0.95.0              │                            │
│ Microsoft    │ 3 天前                │ Assets                     │
│              │                      │                            │
│              │                      │ ★ 推荐                      │
│              │                      │ aria2-1.37.0-win-64bit.zip │
│              │                      │ 5.8 MB                     │
│              │                      │                            │
│              │                      │ [ 下载 ]                    │
└──────────────┴──────────────────────┴────────────────────────────┘
```

这个页面是最符合 Apple Split View 思路的页面。

---

# 十一、Repository List

每一项建议包含：

```text
项目图标
Owner / Repository
当前版本
检测状态
下一次检测时间
```

示例：

```text
┌─────────────────────────────┐
│ ◉ vscode                    │
│   Microsoft / vscode        │
│   v1.106.0                  │
│   ● 已更新                  │
└─────────────────────────────┘
```

状态：

```text
● Up to date
● New Release
● Checking
● Error
```

颜色只是辅助，旁边必须有文字或图标。

---

# 十二、Repository Detail

点击 Repository 后右侧显示：

```text
Microsoft / vscode

v1.106.0

Latest Release
Released 2 hours ago

[立即检查]       [打开 GitHub ↗]

Release Notes
────────────────────

...

Assets
────────────────────

★ 推荐
VSCodeUserSetup-x64-1.106.0.exe
120 MB

[下载]

▼ 显示全部 Assets
```

高级信息默认折叠。

这符合 Apple 提倡的 progressive disclosure。

---

# 十三、Asset 列表 UI

推荐：

```text
┌────────────────────────────────────────────────┐
│ ★ 推荐                                         │
│                                                │
│ MyApp-win-x64.exe                              │
│ 125 MB · Windows · x64                         │
│                                                │
│ 得分 290                     [ 下载 ]          │
└────────────────────────────────────────────────┘
```

下面：

```text
其他 Assets

MyApp-win-x64.zip
MyApp-win-arm64.exe
Source code.zip
...
```

被过滤的：

```text
4 个 Asset 已隐藏

[显示]
```

点击显示以后：

```text
Linux      → 排除
Source     → 排除
Debug      → 排除
```

---

# 十四、页面三：下载

Apple 风格重点是：

> 不做复杂“下载器控制台”，只让用户看到真正有用的信息。

## UI Preview

```text
┌──────────────────────────────────────────────────────────────┐
│ 下载                                    全部    活动    完成 │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│ VSCode v1.106.0                                              │
│ VSCodeUserSetup-x64.exe                                      │
│                                                              │
│ ████████████████████░░░░  76%                               │
│                                                              │
│ 91.2 MB / 120 MB                   5.8 MB/s                  │
│ 剩余约 5 分钟                       aria2                    │
│                                                              │
│                                   [暂停] [⋯]                 │
│                                                              │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│ 7-Zip v25.01                                                 │
│ 7z2501-x64.exe                                               │
│                                                              │
│ █████████████████████████  完成                             │
│                                                              │
│ 12.4 MB                                   [打开文件夹]       │
└──────────────────────────────────────────────────────────────┘
```

---

# 十五、下载任务状态

数据库状态：

```text
Pending
ResolvingUrl
Preparing
Downloading
Paused
Completed
Failed
Canceled
```

UI 不直接暴露内部状态名称。

例如：

```text
ResolvingUrl
```

显示：

```text
正在获取下载地址…
```

---

# 十六、页面四：设置

Settings 非常适合 Apple 风格。

左侧：

```text
设置

通用
GitHub
检测
下载
aria2
网络
外观
语言
高级
```

右侧：

```text
┌───────────────────────────────────────┐
│ 网络                                  │
│                                       │
│ 系统代理                              │
│                                       │
│ [✓] 使用 Windows 系统代理             │
│                                       │
│ GitHub 与应用网络请求将使用系统代理。 │
│                                       │
│ aria2                                 │
│                                       │
│ [✓] 将代理应用到 aria2                │
│                                       │
│ aria2 将根据实际下载 URL 判断代理。   │
└───────────────────────────────────────┘
```

Settings 最好不要用传统：

```text
Label | TextBox
Label | TextBox
Label | TextBox
```

铺满整个页面。

采用：

> **分组 + 标题 + 描述 + 控件**

---

# 十七、Settings 各页面

## 通用

```text
启动

[✓] Windows 启动时运行
[✓] 关闭窗口时最小化到托盘

通知

[✓] 发现新 Release 时通知
[✓] 下载完成时通知
```

---

## GitHub

```text
Release 检测方式

● Latest Release
○ REST API

GitHub Token

[ *************** ]

[验证 Token]
```

---

## 检测

```text
默认检测间隔

[ 30 分钟 ▼ ]

并发检查数

[ 4 ]

[✓] 使用随机检测时间

Pre-release

[✓] 允许每个 Repository 单独设置
```

---

## 下载

```text
默认下载位置

C:\Users\User\Downloads

[更改...]

Asset 自动选择

[✓] 自动推荐最佳 Asset
[✓] 下载前确认

[编辑 Asset 规则]
```

---

## aria2

```text
aria2

当前状态
● 已配置

路径
D:\Tools\aria2\aria2c.exe

[选择...]

[从 GitHub 获取 aria2]

版本
1.37.0

RPC
● 正常
```

---

## 网络

```text
系统代理

[✓] 使用 Windows 系统代理

aria2

[✓] 将代理应用到 aria2
```

---

## 外观

```text
外观

○ 跟随 Windows
○ 浅色
○ 深色

强调色

○ 蓝色
○ 自动
```

---

## 语言

```text
语言

● 跟随系统
○ 简体中文
○ English
○ 日本語

语言包

当前版本：3

[检查更新]
```

---

## 高级

```text
数据库
[打开数据目录]

日志
[打开日志目录]

调试
[✓] 启用详细日志

[导出配置]
[导入配置]

[恢复默认设置]
```

---

# 十八、Add Repository Dialog

点击：

```text
＋ 添加仓库
```

弹窗：

```text
┌────────────────────────────────────────┐
│ 添加 GitHub Repository                 │
│                                        │
│ Repository URL                         │
│ [ https://github.com/...             ] │
│                                        │
│ 检测方式                               │
│ ● 默认设置                             │
│ ○ Latest Release                       │
│ ○ REST API                             │
│                                        │
│ [取消]                    [添加]       │
└────────────────────────────────────────┘
```

添加后立即：

```text
Validate
↓
Baseline
↓
Repository List
```

---

# 十九、Asset Rule Editor

这是一个非常值得认真设计的页面。

```text
┌──────────────────────────────────────────────────────────────┐
│ Asset 规则                                                   │
├──────────────────────────────────────────────────────────────┤
│                                                              │
│ 硬过滤                                                      │
│                                                              │
│ 允许扩展名                                                   │
│ [ .exe ] [ .msi ] [ .zip ]                    [+ 添加]       │
│                                                              │
│ 排除关键词                                                   │
│ [ source ] [ debug ] [ symbols ]                [+ 添加]     │
│                                                              │
│ ─────────────────────────────────────────────────────────── │
│                                                              │
│ 评分规则                                                     │
│                                                              │
│ windows        包含       +100                    ⋮           │
│ win            包含        +80                    ⋮           │
│ x64            包含        +60                    ⋮           │
│ amd64          包含        +60                    ⋮           │
│ .exe           后缀        +50                    ⋮           │
│ linux          包含       -100                    ⋮           │
│                                                              │
│ [+ 添加规则]                              [恢复默认]         │
└──────────────────────────────────────────────────────────────┘
```

规则编辑：

```text
匹配：
○ 包含
○ 开头
○ 结尾
○ 扩展名
○ 完全匹配

文本：
[ x64 ]

动作：
○ 排除
○ 加分
○ 减分

分值：
[ +60 ]
```

---

# 二十、空状态设计

Apple 风格非常重视 empty state。

例如没有 Repository：

```text
           ◯

       还没有监控项目

添加你关注的 GitHub Repository，
我们会自动检测新 Release。

       [ 添加 Repository ]
```

不要显示：

```text
No data.
```

---

# 二十一、错误状态

例如 GitHub API Rate Limit：

```text
   ⚠

GitHub 请求频率已达到限制

当前检测暂时暂停。
如果配置 GitHub Token，可以提高可用额度。

[配置 Token]
```

临时 URL 失效：

```text
   ↻

下载地址已过期

正在重新获取 GitHub 下载地址…

[取消下载]
```

这是比传统：

```text
Error 403
```

更符合 Apple 式用户体验的方式。

---

# 二十二、搜索

检测列表搜索放在 Toolbar 右侧。

Apple 当前 HIG 对 macOS 风格应用推荐在 Toolbar 尾部放置搜索，特别适用于 Split View 和列表+详情的场景。

支持：

```text
Repository
Owner
Tag
Release Name
```

例如：

```text
🔍 vscode
```

实时过滤。

---

# 二十三、窗口尺寸自适应

窗口缩小时：

```text
1440
↓
1200
```

三栏：

```text
Repository | Release | Detail
```

可以保持。

进一步缩小时：

```text
Repository
    ↓
Release
    ↓
Detail
```

采用导航切换，而不是让三列全部挤在一起。

这符合 Apple 对布局适应性和 Split View 的原则。

---

# 二十四、后端核心领域模型

## Repository

```csharp
Repository
{
    Id
    Owner
    Name
    DisplayName

    Enabled

    DetectionMode
    IncludePrerelease

    CheckInterval
    NextCheckAt
    LastCheckedAt

    LastSeenTag
    LastReleaseId

    ETag
    LastModified

    LastError
}
```

---

# 二十五、Release

```csharp
Release
{
    Id
    RepositoryId

    ReleaseId
    TagName
    Name

    Body
    HtmlUrl

    PublishedAt
    IsPrerelease

    MetadataSource

    FirstSeenAt
    IsRead
    IsNotified
}
```

---

# 二十六、ReleaseAsset

```csharp
ReleaseAsset
{
    Id
    ReleaseId

    AssetId

    Name
    ContentType
    Size

    BrowserDownloadUrl
    Digest
}
```

---

# 二十七、AssetRule

```csharp
AssetRule
{
    Id
    Scope

    MatchType
    Pattern

    Action
    Score

    Priority
    Enabled
}
```

Action：

```text
Include
Exclude
Score
```

---

# 二十八、DownloadTask

```csharp
DownloadTask
{
    Id
    ReleaseAssetId

    StableAssetUrl
    FileName
    SavePath

    Aria2Gid

    Status

    TotalBytes
    CompletedBytes
    DownloadSpeed

    RetryCount

    ErrorCode
    ErrorMessage

    CreatedAt
    StartedAt
    CompletedAt
}
```

注意：

```text
TemporaryUrl
```

不作为长期数据库字段。

---

# 二十九、后端 Service 划分

## RepositoryService

负责：

```text
Add
Remove
Update
Enable
Disable
Validate
```

---

## ReleaseMonitorService

负责：

```text
CheckRepository
CheckDueRepositories
Baseline
DetectNewRelease
```

---

## SchedulerService

负责：

```text
NextCheckAt
Interval
Jitter
Concurrency
Retry
```

---

## ReleaseDetailsService

负责：

```text
GetReleaseNotes
GetAssets
GetMetadata
```

---

## AssetSelectionService

负责：

```text
Filter
Score
Recommend
Confidence
```

---

## DownloadOrchestrator

负责：

```text
Prepare
Resolve URL
Resolve Proxy
Start aria2
Track
Recover
Verify
Complete
```

---

# 三十、GitHub 模块

建议：

```text
IGitHubReleaseDetector
IGitHubReleaseDetailsProvider
IGitHubAssetResolver
```

实现：

```text
GitHubLatestReleaseDetector
GitHubApiReleaseDetector

GitHubLatestPageDetailsProvider
GitHubApiReleaseDetailsProvider

GitHubTemporaryUrlResolver
```

这样 GitHub 页面变化时只影响：

```text
GitHubLatestPageDetailsProvider
```

不会影响：

```text
Scheduler
Database
Asset Rules
aria2
```

---

# 三十一、Proxy 模块

```text
IProxyResolver
```

实现：

```text
WindowsProxyResolver
```

职责：

```text
Resolve(url)
```

返回：

```text
Direct
HttpProxy
HttpsProxy
```

使用：

```text
WinHTTP
```

解析 PAC / WPAD。

---

# 三十二、aria2 模块

```text
IAria2Manager
IAria2RpcClient
IDownloadEngine
```

实现：

```text
Aria2ProcessManager
Aria2RpcClient
Aria2DownloadEngine
```

三个模块不要混成一个巨大类。

---

# 三十三、Aria2ProcessManager

负责：

```text
Locate
Validate
Start
Stop
Restart
```

---

# 三十四、Aria2RpcClient

只负责 RPC：

```text
AddUri
TellStatus
Pause
Unpause
Remove
ChangeUri
GetVersion
```

---

# 三十五、DownloadEngine

把 aria2 变成业务能力：

```text
Download
Pause
Resume
Cancel
Recover
```

Application 不需要知道：

```text
JSON-RPC request body
```

---

# 三十六、调度器

不要：

```text
一个 Repository 一个 Timer
```

而是：

```text
Scheduler
    ↓
每 30~60 秒唤醒
    ↓
查询 NextCheckAt <= Now
    ↓
取任务
    ↓
Semaphore 控制并发
```

建议：

```text
MaxConcurrency = 4
```

默认检查周期：

```text
30 分钟
```

用户可以单独覆盖：

```text
5 分钟
15 分钟
30 分钟
1 小时
6 小时
12 小时
1 天
```

---

# 三十七、状态机

Repository：

```text
Unknown
 ↓
Baseline
 ↓
UpToDate
 ↓
NewRelease
 ↓
Notified
 ↓
Read
```

Download：

```text
Pending
 ↓
ResolvingUrl
 ↓
Preparing
 ↓
Downloading
 ├── Paused
 ├── Failed
 └── Completed
```

Expired：

```text
Downloading
 ↓
TemporaryUrlExpired
 ↓
ResolvingUrl
 ↓
Downloading
```

---

# 三十八、SQLite 表

最终最少：

```text
repositories

releases

release_assets

asset_rules

download_tasks

settings
```

可选：

```text
notification_history

language_preferences
```

语言偏好实际上也可以放入：

```text
settings
```

因此第一版不必单独建表。

---

# 三十九、配置系统

建议使用：

```text
config.json
```

例如：

```json
{
  "appearance": {
    "theme": "System"
  },
  "language": {
    "culture": "zh-CN"
  },
  "monitoring": {
    "defaultIntervalMinutes": 30,
    "maxConcurrency": 4
  },
  "download": {
    "directory": "..."
  },
  "aria2": {
    "managed": true,
    "executablePath": "..."
  },
  "network": {
    "useSystemProxy": true,
    "applyProxyToAria2": true
  }
}
```

GitHub Token 不放这里。

Token 使用安全存储。

---

# 四十、Path Provider

统一：

```text
IAppPaths
```

提供：

```text
AppDirectory
DataDirectory
ConfigFile
DatabaseFile
LogDirectory
CacheDirectory
RuntimeDirectory
LanguageDirectory
DownloadDirectory
```

Installed：

```text
Program
→ %LocalAppData%\Programs\ReleaseWatcher

Data
→ %LocalAppData%\ReleaseWatcher
```

Portable：

```text
Program
→ App Directory

Data
→ App Directory
```

下载：

```text
Windows Downloads
```

---

# 四十一、i18n Runtime

ReleaseWatcher 内：

```text
ILanguageService
```

支持：

```text
Get(sourceText)

Get(sourceText, context)

Format(sourceText, args)

Format(sourceText, context, args)

SetLanguage(culture)
```

源字符串：

```text
中文
```

例如：

```text
"立即检查"
```

---

# 四十二、WPF i18n

目标 API：

```xml
<Button loc:L.Value="立即检查"/>
```

```xml
<Button
    loc:L.Context="Repository"
    loc:L.Value="打开"/>
```

C#：

```csharp
"立即检查".LT();
```

动态：

```csharp
"正在下载 {0}".LTF(fileName);
```

语言切换以后：

```text
LanguageChanged
↓
所有 i18n bindings 更新
```

---

# 四十三、Localization Generator

独立项目：

```text
ReleaseWatcher.LocalizationGenerator
```

使用：

```text
Roslyn
```

扫描 C#。

使用：

```text
XML parser
```

扫描 XAML。

扫描目标：

```text
"中文".LT()
{i18n 中文}
loc:L.Value="中文"
```

---

# 四十四、Generator 工作流程

```text
读取源代码
    ↓
提取中文字符串
    ↓
读取现有 TOML
    ↓
Merge
 ┌───────────────┐
 │ 新 Key        │ → 新增
 │ 已有 Key      │ → 保留翻译
 │ 已删除 Key    │ → obsolete
 └───────────────┘
    ↓
生成报告
    ↓
写入 localization/
```

---

# 四十五、TOML

例如：

```toml
[meta]
culture = "en-US"
version = 1
source_culture = "zh-CN"

"设置" = "Settings"
"检测列表" = "Watch List"
"下载" = "Downloads"
"立即检查" = "Check Now"
"发现新版本" = "New Release"
"下载完成" = "Download completed"
```

开发源：

```text
ReleaseWatcher/localization/
```

发布后：

```text
Languages/
```

---

# 四十六、i18n CI

构建前：

```text
LocalizationGenerator
↓
Validate
↓
Missing Keys?
↓
Fail / Warning
```

建议正式 Release：

```text
Missing = 0
Invalid TOML = 0
```

未完成翻译可以允许：

```text
LOC:TODO
```

但最终正式语言包最好：

```text
100%
```

---

# 四十七、日志

使用：

```text
Microsoft.Extensions.Logging
```

输出：

```text
logs/
```

分类：

```text
GitHub
Scheduler
Proxy
Aria2
Download
Localization
Database
UI
```

禁止写：

```text
GitHub Token
Temporary URL
Proxy Password
```

---

# 四十八、测试策略

## Domain

测试：

```text
VersionComparer
AssetRuleEngine
AssetScore
StateMachine
```

---

## Application

测试：

```text
Baseline
NewRelease
Scheduler
Download Recovery
```

---

## Infrastructure

测试：

```text
GitHub API
Latest Page
TOML
SQLite
Proxy
aria2
```

---

## Localization Generator

测试：

```text
C# Scanner
XAML Scanner
Merge
Obsolete
Context
Missing Translation
```

---

# 四十九、UI 自动化测试

第一版不需要测试所有视觉细节。

优先：

```text
添加 Repository
删除 Repository
立即检测
打开 Release
下载
暂停
恢复
语言切换
Settings 保存
```

这些是核心用户路径。

---

# 五十、开发阶段划分

## Phase 0：工程初始化

完成：

```text
Solution
Projects
DI
Logging
Configuration
SQLite
Path Provider
Theme
```

---

## Phase 1：UI Design System

先不要做业务。

完成：

```text
Typography
Colors
Spacing
Buttons
TextBox
List
Card
Badge
Dialog
Sidebar
Toolbar
ProgressBar
SettingsRow
```

形成：

```text
ReleaseWatcher Design System
```

---

# 五十一、Phase 1 UI 目标

先做一个静态 Demo：

```text
Dashboard
Repository
Release
Downloads
Settings
```

所有数据写死。

目标：

> **先把整个 UI 的视觉风格确定下来。**

这一步非常重要。

---

# 五十二、Phase 2：i18n Runtime + Generator

先完成：

```text
LocalizationGenerator
```

然后：

```text
中文 UI
↓
生成 TOML
↓
English
↓
运行时切换
```

UI Design System 完成后再接业务。

---

# 五十三、Phase 3：Repository / Scheduler

实现：

```text
Repository CRUD
SQLite
Latest Detector
Scheduler
Baseline
Notification
```

Dashboard 开始接真实数据。

---

# 五十四、Phase 4：Release Detail / Asset

实现：

```text
Release Detail
Asset Filter
Asset Score
Recommendation
```

---

# 五十五、Phase 5：aria2

实现：

```text
External aria2
Managed aria2
JSON-RPC
Download Task
Progress
Pause
Resume
```

---

# 五十六、Phase 6：GitHub Temporary URL

实现：

```text
browser_download_url
↓
Redirect
↓
Temporary URL
↓
aria2
```

---

# 五十七、Phase 7：Proxy

实现：

```text
System Proxy
PAC
WPAD
Apply To aria2
```

重点测试：

```text
github.com
release-assets.githubusercontent.com
CDN domain
```

---

# 五十八、Phase 8：恢复与异常

实现：

```text
Temporary URL Expired
aria2 Crash
Network Error
Rate Limited
Disk Full
Checksum Mismatch
```

---

# 五十九、Phase 9：发布

产物：

```text
ReleaseWatcher-v1.0.0-win-x64-Setup.exe
ReleaseWatcher-v1.0.0-win-x64-Portable.zip
```

构建：

```text
dotnet test
↓
Localization Validation
↓
dotnet publish
↓
Inno Setup
↓
Portable ZIP
↓
SHA-256
↓
Code Signing
```

---

# 六十、MVP 定义

第一版真正必须做：

```text
✓ 添加 Repository
✓ 删除 Repository
✓ Latest Release 检测
✓ REST API 检测
✓ Token
✓ 定时检测
✓ SQLite
✓ 新版本通知
✓ Release Detail
✓ Asset List
✓ Asset Rule
✓ aria2 外部配置
✓ aria2 下载
✓ Temporary URL
✓ System Proxy
✓ aria2 Proxy
✓ 中文 / English
✓ Installer
✓ Portable
```

可以延后：

```text
Remote Language Update
ARM64
复杂 Regex
自动安装
自动更新
Spotlight 类功能
```

---

# 六十一、建议的第一版 UI 导航

最终只保留四个一级区域：

```text
概览
检测列表
下载
设置
```

不要一开始做：

```text
历史
统计
收藏
日志
仓库市场
插件
```

这些会污染产品定位。

---

# 六十二、最终首页信息层级

用户启动以后第一眼看到：

```text
你关注了多少项目
↓
有没有新版本
↓
有哪些下载
↓
有什么错误
```

所以 Dashboard：

```text
42 个监控项目
3 个新 Release
2 个下载中

最近 Release
...
```

而不是显示：

```text
API Rate Limit
ETag
Scheduler Thread
aria2 RPC
```

技术状态全部收进：

```text
高级
诊断
```

---

# 六十三、视觉关键词

最终 UI 的视觉关键词定义为：

```text
Light
Calm
Precise
Minimal
Readable
Content-first
Low chrome
Soft hierarchy
```

避免：

```text
Cyberpunk
玻璃拟态堆叠
彩色渐变
厚重阴影
过度圆角
大量图标
大量卡片
```

---

# 六十四、Apple HIG 与 Windows 的最终结合

最终不是：

```text
macOS clone
```

而是：

```text
Windows Native
        +
Apple HIG
        +
Fluent/WPF implementation
```

例如：

```text
Windows title bar
Windows taskbar / tray
Windows notifications
Windows system proxy
Windows Downloads Known Folder
        +
Apple-like
sidebar
split view
toolbar
spacing
typography hierarchy
minimalism
progressive disclosure
```

这种路线最合理。

Apple 的 HIG 本身也强调使用用户熟悉的平台组件、保持清晰布局和避免过度定制。

---

# 六十五、最终工程图

```text
                 ReleaseWatcher
                       │
             ┌─────────┴─────────┐
             │       WPF         │
             │      .NET 10      │
             └─────────┬─────────┘
                       │
                Application Layer
                       │
       ┌───────────────┼────────────────┐
       │               │                │
       ▼               ▼                ▼
 GitHub Monitor    Asset Engine    Download Manager
       │               │                │
       ▼               ▼                ▼
Latest / REST      User Rules       aria2c.exe
       │               │                │
       └───────────────┼────────────────┘
                       ▼
                     SQLite


Windows Proxy
       │
       ├── Application HTTP
       │
       └── Optional aria2 Proxy


LocalizationGenerator
       │
       ├── Roslyn
       ├── XAML Scanner
       ├── TOML Merge
       ├── Missing Detection
       └── Obsolete Detection
                 │
                 ▼
ReleaseWatcher/localization/
                 │
                 ▼
             Languages/
                 │
                 ▼
          ReleaseWatcher.exe
```

---

# 六十六、第一阶段应该直接做什么

第一轮开发不要立即写 GitHub API。

先完成这六个东西：

```text
1. WPF 主窗口框架
2. Sidebar
3. Toolbar
4. Design System
5. Dashboard 静态页面
6. Repository / Release Split View 静态页面
```

然后建立：

```text
LocalizationGenerator
```

实现：

```text
中文字符串扫描
→ TOML
→ English
→ 运行时切换
```

等视觉系统和 i18n 稳定以后，再进入 GitHub 后端。

这样可以避免：

> **业务已经写了一半，结果 UI 结构和语言系统又全部返工。**

---

# 六十七、推荐的实际开发顺序

```text
第 1 步
工程骨架
        ↓
第 2 步
Design System
        ↓
第 3 步
静态 UI
        ↓
第 4 步
i18n Generator
        ↓
第 5 步
i18n Runtime
        ↓
第 6 步
SQLite
        ↓
第 7 步
GitHub Latest
        ↓
第 8 步
REST API + Token
        ↓
第 9 步
Scheduler
        ↓
第 10 步
Release Detail
        ↓
第 11 步
Asset Rule
        ↓
第 12 步
aria2
        ↓
第 13 步
Temporary URL
        ↓
第 14 步
Proxy
        ↓
第 15 步
Recovery
        ↓
第 16 步
Installer / Portable
```

---

# 六十八、最终项目目标

最终打开程序应该给人的感觉是：

> **一个非常安静、清晰、现代的 Windows 工具。**

而不是：

> **一个把 GitHub API、aria2、代理和大量技术信息全部堆到桌面上的开发者工具。**

视觉上：

```text
少
而不是
多

清晰
而不是
丰富

内容优先
而不是
装饰优先

明确
而不是
复杂
```

这与 Apple 当前 HIG 对布局、Toolbar、搜索、颜色、系统字体和内容优先的核心原则一致。