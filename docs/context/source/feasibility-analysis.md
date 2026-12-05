
# Windows GitHub Release 监控与 aria2 下载器

## 最终需求、技术可行性、系统架构、i18n 与开发路线

---

# 一、项目定位

本项目是一款：

> **Windows 原生 GitHub Release 监控、Release 管理与下载工具。**

最终技术路线已经确定：

```text
WPF
.NET 10
SQLite
GitHub Latest Release / REST API
外部 aria2c
Windows System Proxy
TOML i18n
Installer + Portable ZIP
```

未来只升级：

```text
.NET 10
↓
.NET 更高版本
```

**不考虑迁移到 Tauri、WinUI 3、Flutter、Electron。**

---

# 二、最终功能需求

## 2.1 GitHub Release 检测

支持两种检测方式。

### A. REST API 模式

使用 GitHub REST API 获取 Release。

适合：

- 需要完整 Release 数据
- 需要 Asset
- 需要 Release ID
- 需要 Release Notes
- 需要 digest
- 私有仓库
- 用户愿意配置 Token

GitHub Token：

> **可选，不强制。**

---

### B. `/releases/latest` 模式

默认模式。

检测：

```text
https://github.com/{owner}/{repo}/releases/latest
```

获取最新版本 Tag，并与本地数据库比较。

典型流程：

```text
Repository
    ↓
/releases/latest
    ↓
Redirect
    ↓
/releases/tag/v1.2.3
    ↓
提取 v1.2.3
    ↓
数据库比较
```

这个模式只承担：

> **“有没有新的 Release？”**

不需要每次检查都获取完整 Release / Asset 数据。

---

# 三、两种检测模式的职责

建议抽象：

```text
IGitHubReleaseDetector
```

实现：

```text
GitHubLatestReleaseDetector
GitHubApiReleaseDetector
```

两者统一返回：

```text
ReleaseDetectionResult
```

例如：

```text
TagName
ReleaseUrl
IsNew
DetectionTime
```

然后由：

```text
ReleaseDetailsService
```

在真正需要时获取：

```text
Release Notes
Assets
Digest
PublishedAt
```

这样可以把：

```text
版本检测
```

与：

```text
Release 详情
```

彻底解耦。

---

# 四、默认 Latest 模式的价值

你的软件很可能监控几十甚至上百个 Repository。

例如：

```text
100 个 Repository
每 15 分钟检查
```

即：

```text
100 × 4
= 400 次/小时
```

如果全部使用匿名 REST API，容易受到 GitHub API 速率限制影响。

因此最终设计：

```text
默认：
Latest Release

可选：
REST API + Token
```

非常合理。

---

# 五、REST API 模式

使用：

```text
GET /repos/{owner}/{repo}/releases/latest
```

稳定版监控时可直接使用。

如果用户启用：

```text
包含 Pre-release
```

则切换到：

```text
GET /repos/{owner}/{repo}/releases
```

由程序自行筛选。

---

# 六、GitHub Token

UI：

```text
GitHub

检测方式：

● Latest Release
○ REST API

GitHub Token：

[***********************]

[验证]
```

Token：

- 可选
- 不写日志
- 不明文保存
- 使用 Windows DPAPI / Credential Manager 等机制保护

---

# 七、ETag

REST API 模式保存：

```text
ETag
Last-Modified
LastCheckedAt
```

后续请求：

```http
If-None-Match
```

如果没有变化：

```text
304 Not Modified
```

因此 API 模式也可以实现非常低的请求开销。

---

# 八、第一次添加仓库时建立 Baseline

例如：

```text
第一次添加 Microsoft/vscode
```

当前版本：

```text
v1.106.0
```

应该：

```text
记录 v1.106.0
状态 = Baseline
不通知
```

下一次：

```text
v1.107.0
```

才：

```text
New Release
↓
通知
```

避免首次添加仓库就弹出“发现新版本”。

---

# 九、Release Details

版本检测完成以后，用户打开：

```text
Release v1.107.0
```

再获取：

```text
Release Notes
Assets
PublishedAt
Release URL
Digest
```

从而形成：

```text
Detection
    ↓
ReleaseDetails
    ↓
Asset
```

而不是：

```text
每一次轮询
    ↓
全部 Release 数据
    ↓
所有 Assets
```

---

# 十、Asset 自动选择

Asset 系统分成两级：

```text
硬过滤
+
评分
```

---

# 十一、硬过滤

硬过滤决定：

> **这个文件是否显示。**

例如：

```text
允许扩展名：

.exe
.msi
.zip
```

排除：

```text
source
debug
symbols
linux
macos
```

例如：

```text
MyApp-win-x64.exe
```

显示。

```text
MyApp-linux-x64.tar.gz
```

隐藏。

```text
MyApp-source.zip
```

隐藏。

---

# 十二、评分系统

通过硬过滤以后进行评分。

默认：

```text
windows      +100
win           +80

x64           +60
amd64         +60
arm64         +40

.exe          +50
.msi          +50
.zip          +20

linux        -100
macos        -100
darwin       -100

debug        -100
symbols      -100
source       -200
```

再叠加当前机器架构。

例如 x64：

```text
x64 匹配       +100
arm64 不匹配   -100
```

---

# 十三、用户完全可以修改 Asset 规则

设置：

```text
Asset Rules

允许扩展名：
[ .exe ] [ .msi ] [ .zip ]

排除关键词：
[ source ] [ debug ] [ symbols ]

评分规则：

windows    Contains    +100
win        Contains     +80
x64        Contains     +60
amd64      Contains     +60
.exe       EndsWith     +50
linux      Contains    -100
debug      Contains    -100
```

支持：

```text
Contains
StartsWith
EndsWith
Extension
Exact
```

暂时不建议第一版加入复杂 Regex。

---

# 十四、Asset 推荐置信度

不要简单地：

```text
最高分
↓
直接下载
```

建议：

```text
最高分 >= 最低阈值
并且
最高分 - 第二名 >= 最低差值
```

才显示：

```text
★ 推荐
```

否则：

```text
无法确定最佳 Asset
```

让用户自己选择。

这样可以降低误下载错误平台安装包的风险。

---

# 十五、aria2 不随程序内置

最终确认：

> **安装包和 Portable ZIP 均不自带 aria2。**

设置：

```text
下载引擎

aria2c.exe：

当前：
未设置

[选择文件]

[从 GitHub 下载 aria2]
```

支持两种方式：

```text
External
Managed
```

---

# 十六、External aria2

用户指定：

```text
D:\Tools\aria2\aria2c.exe
```

程序验证：

```text
文件存在
↓
启动测试
↓
获取版本
↓
RPC 测试
```

---

# 十七、Managed aria2

用户点击：

```text
从 GitHub 下载 aria2
```

程序自行：

```text
获取 aria2 Release
↓
选择 Windows Asset
↓
获取临时 URL
↓
下载
↓
解压
↓
验证 aria2c.exe
```

保存到：

### 安装版

```text
%LocalAppData%\ReleaseWatcher\runtime\aria2\
```

### Portable

```text
<PortableDirectory>\runtime\aria2\
```

---

# 十八、aria2 只作为下载引擎

程序本身保存：

```text
DownloadTask
```

包括：

```text
Repository
Release
Asset
StableAssetUrl
FileName
SavePath
Aria2Gid
Status
Progress
Error
CreatedAt
CompletedAt
```

aria2 只负责：

```text
真正的网络下载
```

不会成为你的业务数据库。

---

# 十九、aria2 使用 JSON-RPC

架构：

```text
ReleaseWatcher
      ↓
Aria2ProcessManager
      ↓
aria2c.exe
      ↓
JSON-RPC
```

建议：

```text
--enable-rpc=true
--rpc-listen-all=false
--rpc-listen-port=<random>
--rpc-secret=<random>
```

RPC 只监听：

```text
127.0.0.1
```

不监听：

```text
0.0.0.0
```

---

# 二十、aria2 随机端口

不要固定使用：

```text
6800
```

程序启动 aria2 时：

```text
寻找空闲端口
↓
启动 aria2
↓
RPC Ping
```

避免：

- 端口冲突
- 用户已有 aria2
- 多实例冲突

---

# 二十一、GitHub 临时下载链接

这是整个项目非常核心的网络设计。

Release Asset 具备稳定的 GitHub Asset 地址。

程序：

```text
Stable Asset URL
       ↓
GitHub Redirect
       ↓
Temporary Download URL
       ↓
aria2
```

最终链路：

```text
GitHub Asset
     ↓
ReleaseWatcher HttpClient
     ↓
获取 Redirect
     ↓
Temporary URL
     ↓
Aria2Service
     ↓
aria2.addUri()
```

---

# 二十二、为什么不能简单把 GitHub URL 直接给 aria2

你的网络环境是：

```text
github.com
    ↓
可能无法访问
```

但是：

```text
GitHub 生成的临时下载地址
    ↓
可以访问
```

因此程序先负责：

```text
GitHub
↓
Temporary URL
```

aria2 再负责：

```text
Temporary URL
↓
实际文件
```

这是整个项目适配你网络环境的核心。

---

# 二十三、临时 URL 不长期保存

数据库保存：

```text
StableAssetUrl
```

不要长期保存：

```text
TemporaryUrl
```

因为临时 URL 可能包含：

```text
签名
Token
过期时间
```

下载运行时：

```text
Stable URL
↓
重新解析
↓
Temporary URL
```

---

# 二十四、临时 URL 过期恢复

如果：

```text
下载到 70%
↓
临时 URL 失效
```

程序：

```text
TemporaryUrlExpired
↓
重新解析 StableAssetUrl
↓
获取新 Temporary URL
↓
aria2.changeUri()
↓
继续下载
```

因此不会因为 GitHub CDN 地址过期而重新从 0 下载。

---

# 二十五、系统代理

最终确定：

```text
[✓] 使用 Windows 系统代理
```

该设置影响：

```text
GitHub API
GitHub Latest Page
Release Details
Temporary URL Resolver
```

另外独立设置：

```text
[✓] 将代理应用到 aria2
```

两个选项互不混淆。

---

# 二十六、代理逻辑

例如：

```text
使用系统代理       ✓
应用到 aria2       ✗
```

则：

```text
Application
↓
Windows Proxy

aria2
↓
DIRECT
```

如果：

```text
使用系统代理       ✓
应用到 aria2       ✓
```

则：

```text
Application
↓
Windows Proxy

aria2
↓
ProxyResolver
↓
Windows Proxy
```

---

# 二十七、PAC / WPAD

不能只读取一个固定代理地址。

因为 Windows PAC/WPAD 可能根据 URL 返回：

```text
DIRECT
PROXY proxy01:8080
PROXY proxy02:8080
```

因此：

> **必须针对实际临时下载 URL 解析代理。**

最终：

```text
Temporary URL
↓
Windows Proxy Resolver
↓
WinHTTP
↓
DIRECT / PROXY
↓
aria2
```

---

# 二十八、核心项目架构

最终正式项目：

```text
ReleaseWatcher/
│
├── ReleaseWatcher.slnx
│
├── src/
│   ├── ReleaseWatcher.App/
│   ├── ReleaseWatcher.Domain/
│   ├── ReleaseWatcher.Application/
│   └── ReleaseWatcher.Infrastructure/
│
├── localization/
│   ├── zh-CN.toml
│   ├── en-US.toml
│   └── ...
│
├── tests/
│
└── build/
```

四个主项目：

```text
App
Domain
Application
Infrastructure
```

已经足够，不再过度拆分。

---

# 二十九、i18n 方案发生重大调整

结合你对 `LazyTranslate` 的研究，我们不再采用：

```text
menu.settings
repository.check_now
download.pause
```

这种大量人为维护的 Key。

而采用：

> **中文原文作为 Source Key。**

也就是说：

```text
项目源码
↓
中文字符串
↓
TOML 左侧同样是中文
↓
右侧是目标语言
```

例如：

```toml
"设置" = "Settings"
"检测列表" = "Watch List"
"下载" = "Downloads"
"立即检查" = "Check Now"
"发现新版本" = "New Release"
```

---

# 三十、为什么采用中文原文作为 Key

你的项目本身使用中文开发。

传统：

```csharp
_i18n.Get("repository.check_now")
```

阅读代码时：

> 不知道显示什么。

新方案：

```csharp
"立即检查".LT()
```

阅读代码时：

> 一眼知道显示内容。

这正是 LazyTranslate 最值得借鉴的思想之一。

LazyTranslate 自己也明确采用“不为每一个字符串建立 resource key”的设计，而是直接使用源语言字符串作为 catalogue key，并通过 `CatalogueBuilder` 自动同步 TOML。([github.com](https://github.com/IridiumIO/LazyTranslate))

---

# 三十一、LazyTranslate 最值得借鉴的功能

你提供的 `IridiumIO/LazyTranslate` 与我们的需求高度吻合。

它当前 README 明确说明：

- 面向 WPF
- 使用 TOML catalogue
- 源字符串直接保留在 XAML/VB 代码
- 不要求人为创建每个 Resource Key
- 支持运行时加载翻译
- 支持语言包远程更新
- 自带 Catalogue Builder
- Builder 可以扫描 XAML 和代码
- 缺失翻译会生成 `LOC:TODO`
- 不再使用的字符串会被标记为 obsolete
- 支持 Context 处理同一个字符串的不同语义
- 支持运行时语言切换

([github.com](https://github.com/IridiumIO/LazyTranslate))

这些设计非常适合你的产品。

---

# 三十二、但不直接引用 LazyTranslate

LazyTranslate 当前仓库自己注明：

> `Internal use only for now, and only works for WPF/VB.NET`

仓库当前页面还显示只有 3 次提交、0 stars、0 forks，项目包含运行时库和独立的 `CatalogueBuilder`。([github.com](https://github.com/IridiumIO/LazyTranslate))

因此：

> **它更适合作为架构参考，而不是你的生产级外部依赖。**

尤其你的项目是：

```text
C#
.NET 10
```

而 LazyTranslate 当前是：

```text
VB.NET
WPF
```

因此建议：

> **借鉴 LazyTranslate 的设计思想，用 C# + .NET 10 自己实现你的 i18n 工具链。**

---

# 三十三、最终 i18n 架构

这次明确拆成：

```text
┌─────────────────────────────────────┐
│ ReleaseWatcher                      │
│                                     │
│ WPF / C# / .NET 10                  │
│                                     │
│ 读取 TOML                           │
└────────────────┬────────────────────┘
                 │
                 │ reads
                 ▼
        localization/*.toml
                 ▲
                 │ generated
                 │
┌────────────────┴────────────────────┐
│ ReleaseWatcher.LocalizationGenerator│
│                                     │
│ 独立项目 / 独立工作空间              │
│                                     │
│ 扫描 ReleaseWatcher                 │
│ ↓                                   │
│ 提取中文字符串                       │
│ ↓                                   │
│ 生成 / 更新 TOML                     │
└─────────────────────────────────────┘
```

---

# 三十四、Localization Generator 必须是独立项目

这是你最新确认的重要设计。

不要：

```text
ReleaseWatcher
├── App
├── Domain
├── Infrastructure
└── LocalizationGenerator
```

全部塞进同一个解决方案。

而是：

```text
Workspace 1
ReleaseWatcher/
└── ReleaseWatcher.slnx


Workspace 2
ReleaseWatcher.LocalizationGenerator/
└── ReleaseWatcher.LocalizationGenerator.slnx
```

也就是说：

> **“翻译文件生成工具”本身就是独立的软件项目。**

它甚至可以以后单独发布成：

```text
ReleaseWatcher.LocalizationGenerator.exe
```

但 ReleaseWatcher 本身不依赖这个 EXE 才能运行。

---

# 三十五、两个工作空间的关系

建议：

```text
D:\Development\
│
├── ReleaseWatcher\
│   ├── ReleaseWatcher.slnx
│   ├── src\
│   ├── localization\
│   ├── tests\
│   └── build\
│
└── ReleaseWatcher.LocalizationGenerator\
    ├── ReleaseWatcher.LocalizationGenerator.slnx
    ├── src\
    └── tests\
```

Generator：

```text
输入：
D:\Development\ReleaseWatcher\

输出：
D:\Development\ReleaseWatcher\localization\
```

两个项目：

> **物理独立、逻辑关联。**

---

# 三十六、为什么要独立工作空间

这样做有几个明显好处。

第一：

```text
ReleaseWatcher
```

构建时不会依赖：

```text
LocalizationGenerator
```

第二：

开发者、翻译人员或者 CI 可以单独执行：

```text
LocalizationGenerator
```

第三：

以后即使 ReleaseWatcher 正式发布，Generator 也可以继续独立发展。

第四：

避免主程序项目引用：

```text
Roslyn
TOML Parser
Code Scanner
XAML Scanner
```

等开发工具依赖。

---

# 三十七、Localization Generator 的职责

它只负责：

```text
扫描
↓
提取
↓
合并
↓
验证
↓
生成
```

不负责：

```text
WPF UI
GitHub
aria2
SQLite
Proxy
```

---

# 三十八、Generator 输入

扫描：

```text
ReleaseWatcher/src/
```

主要识别：

### XAML

例如：

```xml
<Button Content="{loc:L.Value=添加仓库}" />
```

或者：

```xml
<TextBlock loc:L.Value="检测列表" />
```

### C#

例如：

```csharp
"立即检查".LT();
```

或者：

```csharp
_i18n.Format("正在下载 {0}", fileName);
```

但如果采用 LazyTranslate 风格，更推荐统一：

```csharp
"正在下载 {0}".LTF(fileName);
```

这样扫描规则最简单。

---

# 三十九、Generator 不应该直接修改源码

它只修改：

```text
ReleaseWatcher/localization/
```

例如：

```text
ReleaseWatcher/
└── localization/
    ├── zh-CN.toml
    ├── en-US.toml
    └── ja-JP.toml
```

源码：

```text
只读
```

语言文件：

```text
Generator 自动维护
```

---

# 四十、中文作为 Source Language

定义：

```text
SourceCulture = zh-CN
```

例如源码：

```csharp
"添加仓库".LT()
"立即检查".LT()
"发现新版本".LT()
```

那么：

### `zh-CN.toml`

```toml
"添加仓库" = "添加仓库"
"立即检查" = "立即检查"
"发现新版本" = "发现新版本"
```

### `en-US.toml`

```toml
"添加仓库" = "Add Repository"
"立即检查" = "Check Now"
"发现新版本" = "New Release"
```

---

# 四十一、为什么仍然保留 `zh-CN.toml`

即便中文原文本身就是 Source Key，仍然建议生成：

```text
zh-CN.toml
```

原因：

- 可以验证 Key 完整性
- 可以统计语言覆盖率
- 可以作为语言包模板
- 可以统一所有语言文件结构
- 将来方便做语言包管理

中文文件就是 Identity Catalogue：

```text
"设置" = "设置"
```

---

# 四十二、其他语言自动创建

Generator 第一次发现：

```text
"下载完成"
```

自动在：

```text
en-US.toml
```

增加：

```toml
# LOC:TODO
"下载完成" = ""
```

然后人工翻译：

```toml
"下载完成" = "Download completed"
```

---

# 四十三、已有翻译绝对不能覆盖

例如：

```toml
"设置" = "Settings"
```

重新运行 Generator：

> 必须保持原值。

Generator 的行为应该是：

```text
不存在
→ 新建

已存在
→ 保留

源码删除
→ 标记 obsolete
```

而不是重新生成整个文件覆盖。

---

# 四十四、废弃字符串

假设源码原来：

```csharp
"设置".LT();
```

后来改成：

```csharp
"程序设置".LT();
```

Generator 发现：

```text
"设置"
```

已经不存在。

不要立即删除。

应该生成：

```toml
[obsolete]

"设置" = "Settings"
```

或者采用 LazyTranslate 类似的 obsolete 区域。

这样：

> 改名不会直接造成翻译丢失。

---

# 四十五、Context

中文方案也需要 Context。

例如：

```text
"打开"
```

可能存在：

```text
打开仓库
打开文件
打开目录
```

XAML：

```xml
<Button
    loc:L.Context="Repository"
    loc:L.Value="打开" />
```

TOML：

```toml
[context.Repository]
"打开" = "Open Repository"
```

另一个：

```toml
[context.File]
"打开" = "Open File"
```

因此实际翻译 Key：

```text
Context + Source String
```

---

# 四十六、为什么 Context 不应该滥用

如果每一个字符串都写：

```text
Context="Button"
Context="Menu"
Context="Label"
```

这个系统反而失去意义。

规则应该：

> **只有相同中文字符串在不同语义下需要不同翻译时才使用 Context。**

例如：

```text
取消
```

一般不需要 Context。

```text
打开
```

可能需要。

---

# 四十七、运行时 i18n

ReleaseWatcher 主程序只需要：

```text
LanguageService
```

负责：

```text
读取 TOML
当前语言
Fallback
语言切换
格式化
```

推荐：

```csharp
ILanguageService
```

提供：

```text
Get(sourceText)
Get(sourceText, context)
Format(sourceText, args)
Format(sourceText, context, args)
SetLanguage(culture)
```

---

# 四十八、WPF Markup Extension

借鉴 LazyTranslate，WPF 层建议支持：

```xml
<TextBlock loc:L.Value="检测列表" />
```

以及：

```xml
<Button Content="{loc:T 立即检查}" />
```

这样语言切换以后，UI 自动刷新。

LazyTranslate 当前也采用 WPF Markup Extension 实现可随活动语言变化而更新的 UI 值。([github.com](https://github.com/IridiumIO/LazyTranslate))

---

# 四十九、动态文本

例如：

```text
正在下载 MyApp-1.2.3.exe
```

源码可以：

```csharp
"正在下载 {0}".LTF(fileName);
```

英文：

```toml
"正在下载 {0}" = "Downloading {0}"
```

中文：

```toml
"正在下载 {0}" = "正在下载 {0}"
```

这样：

```text
固定文本
+
动态参数
```

仍然可以完整国际化。

---

# 五十、语言切换

设置：

```text
语言

● 跟随系统
○ 简体中文
○ English
○ 日本語
```

切换：

```text
SetLanguage("en-US")
```

然后：

```text
LanguageChanged
↓
WPF bindings refresh
```

不要求重启。

---

# 五十一、语言包位置：源代码与运行时分离

这里必须明确一个容易混淆的地方：

## 开发阶段

Generator 输出：

```text
ReleaseWatcher/
└── localization/
    ├── zh-CN.toml
    ├── en-US.toml
    └── ja-JP.toml
```

这是：

> **ReleaseWatcher 工作空间中的语言源文件。**

---

## 发布阶段

构建系统把：

```text
localization/*.toml
```

复制到发布目录：

```text
Languages/
```

例如 Portable：

```text
ReleaseWatcher/
├── ReleaseWatcher.exe
├── Languages/
│   ├── zh-CN.toml
│   └── en-US.toml
└── ...
```

安装版：

```text
%LocalAppData%\Programs\ReleaseWatcher\
├── ReleaseWatcher.exe
├── Languages/
│   ├── zh-CN.toml
│   └── en-US.toml
└── ...
```

也就是说：

> **Generator 的输出源在 ReleaseWatcher 工作空间，运行时读取的是发布后的 Languages 目录。**

---

# 五十二、这样做比把 TOML 嵌进 EXE 更符合你的目标

你的语言文件可以直接修改：

```text
Languages/en-US.toml
```

甚至：

```text
第三方语言包
```

直接复制进去。

程序重启后读取即可。

不需要重新编译 EXE。

---

# 五十三、安装版语言文件

安装版程序：

```text
%LocalAppData%\Programs\ReleaseWatcher\
├── ReleaseWatcher.exe
├── Languages\
└── ...
```

用户数据：

```text
%LocalAppData%\ReleaseWatcher\
├── config.json
├── app.db
├── logs\
├── cache\
└── runtime\
```

两者必须分开。

---

# 五十四、Portable 语言文件

Portable：

```text
ReleaseWatcher\
├── ReleaseWatcher.exe
├── Languages\
├── config.json
├── app.db
├── logs\
└── runtime\
```

所以：

```text
语言资源 → 程序目录
用户数据 → 同级目录
```

符合你的 Portable 设计。

---

# 五十五、语言文件版本

建议 TOML：

```toml
[meta]
culture = "en-US"
version = 2
source_culture = "zh-CN"
```

这样未来：

```text
程序版本
语言包版本
```

可以分开管理。

---

# 五十六、远程语言包

LazyTranslate 还有一个非常值得借鉴的设计：

> 可以通过 `manifest.toml` 检查远程语言包版本，再下载新的 TOML，不需要重新编译主程序。([github.com](https://github.com/IridiumIO/LazyTranslate))

你的项目以后也可以采用：

```text
GitHub Release
│
├── ReleaseWatcher.exe
├── ...
└── Languages/
```

以及：

```text
language-manifest.toml
```

例如：

```toml
[locales.en-US]
version = 3
file = "en-US.toml"

[locales.ja-JP]
version = 2
file = "ja-JP.toml"
```

因此可以：

```text
程序 v1.5
+
英语语言包 v4
```

独立更新。

---

# 五十七、Localization Generator 的项目结构

独立工作空间：

```text
ReleaseWatcher.LocalizationGenerator/
│
├── ReleaseWatcher.LocalizationGenerator.slnx
│
├── src/
│   └── ReleaseWatcher.LocalizationGenerator/
│       ├── Program.cs
│       │
│       ├── Scanning/
│       │   ├── CSharpScanner.cs
│       │   ├── XamlScanner.cs
│       │   └── LocalizationUsage.cs
│       │
│       ├── Catalogue/
│       │   ├── CatalogueBuilder.cs
│       │   ├── CatalogueMerger.cs
│       │   ├── ObsoleteDetector.cs
│       │   └── TranslationValidator.cs
│       │
│       ├── Toml/
│       │   ├── TomlReader.cs
│       │   └── TomlWriter.cs
│       │
│       └── Reports/
│           └── LocalizationReport.cs
│
└── tests/
    └── ReleaseWatcher.LocalizationGenerator.Tests/
```

---

# 五十八、主项目结构

```text
ReleaseWatcher/
│
├── ReleaseWatcher.slnx
│
├── src/
│   ├── ReleaseWatcher.App/
│   │   ├── Views/
│   │   ├── ViewModels/
│   │   ├── Resources/
│   │   ├── Controls/
│   │   ├── Tray/
│   │   └── Windows/
│   │
│   ├── ReleaseWatcher.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Rules/
│   │   └── ValueObjects/
│   │
│   ├── ReleaseWatcher.Application/
│   │   ├── Abstractions/
│   │   ├── Services/
│   │   ├── Commands/
│   │   └── Queries/
│   │
│   └── ReleaseWatcher.Infrastructure/
│       ├── GitHub/
│       ├── Proxy/
│       ├── Aria2/
│       ├── Persistence/
│       ├── Windows/
│       └── Localization/
│
├── localization/
│   ├── zh-CN.toml
│   ├── en-US.toml
│   └── ja-JP.toml
│
├── tests/
│
└── build/
```

---

# 五十九、两个工作空间之间的关系

```text
ReleaseWatcher.LocalizationGenerator
                │
                │ scans
                ▼
         ReleaseWatcher/
                │
                ├── src/
                └── localization/
                        │
                        ├── zh-CN.toml
                        ├── en-US.toml
                        └── ja-JP.toml
                                │
                                │ copied during publish
                                ▼
                        ReleaseWatcher
                            Languages/
```

Generator 不需要作为：

```text
ProjectReference
```

加入 ReleaseWatcher。

只需要：

```text
--source-root
--output-root
```

即可。

---

# 六十、Generator CLI

建议：

```text
ReleaseWatcher.LocalizationGenerator.exe
```

支持：

```text
scan
build
validate
report
```

例如：

```powershell
LocalizationGenerator.exe scan `
  --source-root "D:\Development\ReleaseWatcher" `
  --output-root "D:\Development\ReleaseWatcher\localization"
```

或者：

```powershell
LocalizationGenerator.exe validate
```

输出：

```text
Localization validation

zh-CN : 100%
en-US : 97%
ja-JP : 84%

Missing:
  "临时下载链接已过期"
  "aria2 未找到"

Obsolete:
  "旧功能"
```

---

# 六十一、C# 扫描建议使用 Roslyn

不要简单地：

```text
grep
Regex
```

长期扫描 C#。

建议使用：

> **Roslyn**

识别：

```csharp
"立即检查".LT()
```

```csharp
"正在下载 {0}".LTF(fileName)
```

这样可以准确地判断：

> 哪些字符串是真正被程序使用的。

---

# 六十二、XAML 使用 XML 解析

XAML 同样不要纯正则。

扫描：

```xml
loc:L.Value="立即检查"
```

```xml
Text="{loc:T 设置}"
```

```xml
loc:L.Context="Repository"
loc:L.Value="打开"
```

这样生成器会更加可靠。

---

# 六十三、Generator 自动维护 TOML

整个流程：

```text
源码
↓
扫描
↓
发现中文字符串
↓
读取旧 TOML
↓
Merge
↓
新字符串 → 新增
已有字符串 → 保留
消失字符串 → obsolete
↓
生成所有语言 TOML
```

它不是：

```text
Delete + Regenerate
```

而是：

> **Incremental Merge**

---

# 六十四、语言文件示例

## `zh-CN.toml`

```toml
[meta]
culture = "zh-CN"
version = 1
source_culture = "zh-CN"

"设置" = "设置"
"检测列表" = "检测列表"
"添加仓库" = "添加仓库"
"立即检查" = "立即检查"
"发现新版本" = "发现新版本"
"下载完成" = "下载完成"
```

## `en-US.toml`

```toml
[meta]
culture = "en-US"
version = 1
source_culture = "zh-CN"

"设置" = "Settings"
"检测列表" = "Watch List"
"添加仓库" = "Add Repository"
"立即检查" = "Check Now"
"发现新版本" = "New Release"
"下载完成" = "Download completed"
```

---

# 六十五、源代码示例

### XAML

```xml
<Button
    loc:L.Value="添加仓库" />
```

### Context

```xml
<Button
    loc:L.Context="Repository"
    loc:L.Value="打开" />
```

### C#

```csharp
"立即检查".LT();
```

### 带参数

```csharp
"正在下载 {0}".LTF(fileName);
```

因此：

> **源码本身就是中文，开发时不需要在脑子里来回对应 Resource Key。**

---

# 六十六、i18n 与错误系统结合

业务层不要写：

```text
"下载失败"
```

而是返回：

```text
DownloadFailed
```

UI 使用：

```text
"下载失败".LT()
```

或者错误定义中保存：

```text
ErrorCode = "下载失败"
```

这样：

```text
Domain/Application
    ↓
结构化状态
    ↓
UI
    ↓
中文 Source String
    ↓
Localization
```

---

# 六十七、安装包

正式发布：

```text
ReleaseWatcher-v1.0.0-win-x64-Setup.exe
```

推荐：

```text
dotnet publish
↓
Self-contained
↓
Inno Setup
```

安装包不含 aria2。

---

# 六十八、Portable

发布：

```text
ReleaseWatcher-v1.0.0-win-x64-Portable.zip
```

内容：

```text
ReleaseWatcher\
├── ReleaseWatcher.exe
├── Languages\
│   ├── zh-CN.toml
│   └── en-US.toml
├── config.json
└── ...
```

第一次运行后：

```text
app.db
logs
runtime
```

写入同级目录。

---

# 六十九、安装版数据路径

程序：

```text
%LocalAppData%\Programs\ReleaseWatcher\
```

用户数据：

```text
%LocalAppData%\ReleaseWatcher\
```

例如：

```text
%LocalAppData%\ReleaseWatcher\
├── config.json
├── app.db
├── logs\
├── cache\
└── runtime\
    └── aria2\
```

---

# 七十、Portable 数据路径

程序和数据全部在：

```text
<PortableDirectory>\
```

例如：

```text
D:\Apps\ReleaseWatcher\
├── ReleaseWatcher.exe
├── Languages\
├── config.json
├── app.db
├── logs\
└── runtime\
    └── aria2\
```

---

# 七十一、下载目录

两种版本统一：

> **默认 Windows Downloads 文件夹。**

不要硬编码：

```text
C:\Users\<User>\Downloads
```

而使用 Windows Known Folder 获取真正的 Downloads 路径。

用户可以再修改到：

```text
D:\Software\Downloads
```

---

# 七十二、数据目录与下载目录必须分开

最终：

```text
配置 / 数据
    ↓
AppData 或 PortableDirectory

下载
    ↓
Windows Downloads
```

这样安装版和 Portable 都不会将大量软件安装包堆在程序目录里。

---

# 七十三、i18n 发布流程

正式构建前：

```text
1. Build ReleaseWatcher
2. Run LocalizationGenerator
3. Validate language catalogues
4. Copy localization/*.toml
5. dotnet publish
6. Build Setup.exe
7. Build Portable.zip
```

---

# 七十四、推荐增加 CI 检查

GitHub Actions：

```text
dotnet test
      ↓
LocalizationGenerator validate
      ↓
检查：
缺少 Key
错误 TOML
无效 Context
      ↓
通过
      ↓
Publish
```

这样不会出现：

```text
代码新增字符串
↓
忘记更新语言文件
↓
发布后界面出现中文原文
```

或者：

```text
Key
↓
TOML 不存在
```

---

# 七十五、参考项目重新排序

针对你目前确定的项目：

## 1. RelWatch

主要参考：

```text
Release Monitor
Scheduler
SQLite
Tray
Notification
```

它采用 Tauri 2 + Rust + Vue + SQLite，并实现了 Release 监控等桌面应用功能。它是产品功能与监控模型的优秀参考。

---

## 2. Flamingo Downloader

主要参考：

```text
aria2
Task Manager
RPC
Download State
```

---

## 3. aria2-manager

主要参考：

```text
aria2c
JSON-RPC
Process 管理
```

---

## 4. Release Watcher

主要参考：

```text
Provider
Scheduler
State Store
```

---

## 5. LazyTranslate

现在新增为：

> **i18n 的主要架构参考。**

尤其学习：

```text
中文/源语言字符串
↓
TOML Catalogue
↓
自动扫描
↓
Catalogue Builder
↓
Missing / Obsolete
↓
Runtime Language Switch
↓
Remote Catalogue Update
```

但：

> **不直接依赖。**

当前仓库明确定位为内部使用，并且目前只支持 WPF/VB.NET；仓库页面显示只有 3 次提交，因此更适合作为设计参考。([github.com](https://github.com/IridiumIO/LazyTranslate))

---

# 七十六、最终技术选型

| 模块 | 最终方案 |
|---|---|
| GUI | WPF |
| Runtime | .NET 10 |
| MVVM | CommunityToolkit.Mvvm |
| DI/Host | Microsoft.Extensions.Hosting |
| 数据库 | SQLite |
| Release 检测 1 | `/releases/latest` |
| Release 检测 2 | REST API |
| GitHub Token | 可选 |
| REST 优化 | ETag |
| Asset 过滤 | 用户规则 |
| Asset 评分 | 用户规则 |
| 下载引擎 | 外部 aria2c |
| aria2 通信 | JSON-RPC |
| GitHub 下载 | Redirect → Temporary URL |
| 应用代理 | Windows System Proxy |
| aria2 代理 | 独立开关 |
| PAC/WPAD | WinHTTP |
| 默认下载目录 | Windows Downloads |
| 安装版数据 | `%LocalAppData%` |
| Portable 数据 | EXE 同级目录 |
| i18n 来源语言 | zh-CN |
| i18n 格式 | TOML |
| i18n Key | 中文原文 |
| i18n Generator | 独立项目 |
| i18n 工作空间 | 独立 Solution |
| i18n 输出 | ReleaseWatcher/localization |
| Installer | Inno Setup |
| Portable | ZIP |
| Runtime | Self-contained |

---

# 七十七、最终 Solution / Workspace 结构

最终我建议不要再做一个大 Solution。

而是两个独立工作空间：

```text
Development/
│
├── ReleaseWatcher/
│   ├── ReleaseWatcher.slnx
│   │
│   ├── src/
│   │   ├── ReleaseWatcher.App/
│   │   ├── ReleaseWatcher.Domain/
│   │   ├── ReleaseWatcher.Application/
│   │   └── ReleaseWatcher.Infrastructure/
│   │
│   ├── localization/
│   │   ├── zh-CN.toml
│   │   ├── en-US.toml
│   │   └── ja-JP.toml
│   │
│   ├── tests/
│   └── build/
│
└── ReleaseWatcher.LocalizationGenerator/
    ├── ReleaseWatcher.LocalizationGenerator.slnx
    │
    ├── src/
    │   └── ReleaseWatcher.LocalizationGenerator/
    │
    └── tests/
```

---

# 七十八、两个项目之间唯一的依赖关系

```text
LocalizationGenerator
       │
       │ 扫描
       ▼
ReleaseWatcher Source Code
       │
       │ 输出
       ▼
ReleaseWatcher/localization/*.toml
       │
       │ publish
       ▼
ReleaseWatcher/Languages/*.toml
       │
       │ runtime read
       ▼
ReleaseWatcher.exe
```

注意：

```text
ReleaseWatcher
```

**不反向引用：**

```text
ReleaseWatcher.LocalizationGenerator
```

这是非常重要的架构边界。

---

# 七十九、开发阶段建议的实际操作方式

开发者修改：

```text
ReleaseWatcher/src/
```

例如：

```csharp
"检测列表".LT();
```

然后执行：

```powershell
LocalizationGenerator.exe build
```

生成：

```text
ReleaseWatcher/localization/
├── zh-CN.toml
└── en-US.toml
```

再：

```powershell
dotnet build ReleaseWatcher.slnx
```

最终 WPF 程序读取：

```text
Languages/*.toml
```

---

# 八十、最终 i18n 方案评价

针对你的项目：

| 方案 | 推荐度 |
|---|---:|
| `.resx + 人工 Key` | ★★★☆☆ |
| `TOML + 人工 Key` | ★★★★☆ |
| **LazyTranslate 思路** | **★★★★★** |
| **中文原文 + TOML + 独立 Generator** | **★★★★★** |
| 直接引用 LazyTranslate | ★★☆☆☆ |

最终推荐：

> **中文原文作为 Source Key + TOML Catalogue + 独立 Localization Generator + WPF Markup Extension + Context + 自动生成/合并/废弃检测。**

---

# 八十一、最终开发路线

## Phase 1：工程基础

```text
WPF
.NET 10
DI
MVVM
SQLite
Path Provider
i18n Runtime
```

---

## Phase 2：独立 i18n Generator

完成：

```text
C# Scanner
XAML Scanner
TOML Reader
TOML Writer
Catalogue Merger
Missing Detection
Obsolete Detection
Context
Validation
```

这是现在新增的一项正式基础设施。

---

## Phase 3：Release Monitor

```text
Repository CRUD
Latest Detector
REST Detector
Token
ETag
Scheduler
Baseline
Notification
```

---

## Phase 4：Release Details / Asset

```text
Release Notes
Assets
Filter
Score
Recommendation
```

---

## Phase 5：aria2

```text
选择 aria2
下载 aria2
启动
RPC
DownloadTask
Progress
Pause
Resume
```

---

## Phase 6：GitHub Temporary URL

```text
Stable Asset URL
↓
Redirect Resolver
↓
Temporary URL
↓
aria2
```

---

## Phase 7：Proxy

```text
System Proxy
PAC
WPAD
Apply Proxy To Aria2
Per-URL Resolution
```

---

## Phase 8：下载恢复

```text
Temporary URL Expired
↓
重新获取
↓
changeUri
↓
继续
```

---

## Phase 9：产品化

```text
Installer
Portable ZIP
Code Signing
Language Packs
Remote Language Update
Logging
Backup
Import / Export
```

---

# 八十二、最终可行性评价

| 模块 | 可行性 |
|---|---:|
| Latest Release 检测 | ★★★★★ |
| REST API | ★★★★★ |
| Token | ★★★★★ |
| ETag | ★★★★★ |
| Scheduler | ★★★★★ |
| SQLite | ★★★★★ |
| Asset 过滤 | ★★★★★ |
| Asset 评分 | ★★★★★ |
| 外部 aria2 | ★★★★★ |
| JSON-RPC | ★★★★★ |
| Temporary URL | ★★★★★ |
| System Proxy | ★★★★★ |
| PAC/WPAD | ★★★★☆ |
| Temporary URL 恢复 | ★★★★☆ |
| Portable | ★★★★★ |
| Installer | ★★★★★ |
| TOML i18n | ★★★★★ |
| 独立 i18n Generator | ★★★★★ |
| 运行时语言切换 | ★★★★★ |

总体：

> **项目技术可行性：★★★★★**

目前没有明显的技术阻塞。

主要技术风险仍然集中在：

```text
1. GitHub Latest 页面行为变化
2. PAC/WPAD 与临时下载 URL 的代理解析
3. 临时 URL 过期后的下载恢复
```

i18n 已经不再是风险项，因为它可以独立设计成一个小型工具链。

---

# 八十三、最终架构结论

整个系统最终可以概括为：

```text
                         ReleaseWatcher
                              │
                    ┌─────────┴─────────┐
                    │      WPF UI       │
                    │     .NET 10       │
                    └─────────┬─────────┘
                              │
                     Application Layer
                              │
          ┌───────────────────┼──────────────────┐
          │                   │                  │
          ▼                   ▼                  ▼
     GitHub Monitor      Asset Engine       Download Manager
          │                   │                  │
          ▼                   │                  ▼
 Latest / REST          User Rules          aria2c.exe
          │                   │                  │
          └───────────────────┼──────────────────┘
                              ▼
                           SQLite


i18n：

ReleaseWatcher.LocalizationGenerator
                  │
                  │ scan
                  ▼
         ReleaseWatcher source
                  │
                  │ generate
                  ▼
         ReleaseWatcher/localization/
                  │
                  │ publish
                  ▼
          Runtime Languages/
                  │
                  ▼
          ReleaseWatcher.exe
```

---

# 八十四、最终结论

目前整个方案已经可以正式冻结为：

> **WPF + .NET 10 + SQLite + GitHub 双检测模式 + 用户可配置 Asset Rule Engine + 外部 aria2 + GitHub Temporary URL Resolver + Windows System Proxy/PAC/WPAD + 中文原文 Source Key + TOML i18n + 独立 Localization Generator + Installer EXE + Portable ZIP。**

其中 i18n 最终采用：

```text
中文原文
   ↓
独立 Localization Generator
   ↓
自动扫描 ReleaseWatcher 的 C# / XAML
   ↓
生成/更新 TOML
   ↓
输出到 ReleaseWatcher/localization/
   ↓
发布时复制到 Languages/
   ↓
ReleaseWatcher 读取
```

例如源码：

```csharp
"立即检查".LT();
```

Generator 自动维护：

```toml
# en-US.toml
"立即检查" = "Check Now"

# zh-CN.toml
"立即检查" = "立即检查"
```

有歧义时：

```xml
loc:L.Context="Repository"
loc:L.Value="打开"
```

从而实现：

```text
中文原文作为 Key
+
Context
+
自动生成 TOML
+
运行时切换
+
缺失/废弃检测
+
未来语言包独立更新
```

这部分设计直接借鉴了 LazyTranslate 最有价值的思路，但针对你的 **C# + .NET 10 + 双工作空间 + Installer/Portable** 架构重新实现，而不是直接依赖当前这个仍注明“内部使用”的 VB.NET 项目。([github.com](https://github.com/IridiumIO/LazyTranslate))