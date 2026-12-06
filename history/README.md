# history/ — 历史归档索引

**用途**：追溯"为什么变成现在这样"。归档的是**有价值的决策过程与阶段性结论**，不是聊天记录、不是命令流水账。

## 使用规则

1. 需要追溯时：先在此表搜索关键词，再打开对应文件；**不默认遍历本目录**。
2. 当前有效状态不放在这里——放 `docs/context/NOW.md`。这里只保留已被替代或被修订的过程材料。
3. 归档文件命名：`YYYY-MM-DD-主题.md`；正文开头写"归档原因 / 替代了什么 / 现权威位置"。
4. 归档时同步更新下表；一次归档一行。

---

## 索引

| 日期 | 记录 | 摘要 | 现权威位置 |
|---|---|---|---|
| 2026-12-06 | 文档层奠基（记录于本表） | 空仓库（1 个初始提交）状态下建立 AGENTS.md、PROJECT_INDEX.md 与 docs/context 六件套；两份需求/设计文档迁入 `docs/context/source/` 作为冻结输入；核验并记录"本机仅 SDK 11.0.100，无 .NET 10 SDK" | `AGENTS.md`、`PROJECT_INDEX.md`、`docs/context/*` |
| 2026-12-06 | 技术基线变更：.NET 10 → **.NET 11**（记录于本表） | 原基线要求 .NET 10，本机仅有 SDK 11.0.100。用户决定直接把目标框架升级为 .NET 11（TFM `net11.0-windows`），环境即满足基线，无需另装 SDK；`source/` 原文的 .NET 10 表述保留不改。同日确立提交/推送约定：改动后自动 commit，push 须明确指令并经本地代理 127.0.0.1:7897 | `DECISIONS.md` D-01、`MAP.md` 第五节、`AGENTS.md` 第九节 |
| 2026-12-06 | Phase 0 骨架落地（记录于本表） | 建立 `ReleaseWatcher.slnx` 与 4 个项目、Host/DI 组合根、主题 token（双字典）、`IAppPaths`、`config.json` 读写；首次构建 0 警告 0 错误。实测修正两处计划偏差：WPF 不支持 `ThemeDictionaries`（改双字典替换）、日志抽象包由框架隐式提供（移除显式引用）。运行验证未执行 | `MAP.md` 第一节、`RUNBOOK.md` R-01、`DECISIONS.md` D-45/D-46、`docs/plan/2026-12-06-ui-and-architecture.md` 执行记录 |
| 2026-12-06 | UI 简化提案的三项答复（记录于本表） | 取消概览页：**不采纳**（保留页面，仅按 D-44 删统计卡）；数据访问方案：先解释再选，随后选定 Dapper + 手写 SQL（D-50）；LocalizationGenerator：**需要时再做**（D-47） | `DECISIONS.md` D-47/D-48/D-50、计划第 8 节 |
| 2026-12-06 | Phase 1 界面落地（记录于本表） | 侧栏 4 项 + 概览 + 检测列表三栏/详情/Assets + 下载 + 设置，全部静态假数据；控件样式与 token 收敛到 `Theme*.xaml` + `Controls.xaml`。系统主题改读注册表（D-51）。启动冒烟通过：`外观已应用：System（深色=True）`、路径为 `%LocalAppData%\ReleaseWatcher` 与 `Downloads`、窗口出现、进程已关闭。视觉验收与设置持久化未做（R-14） | `MAP.md` 第一节、`RUNBOOK.md` R-05、计划「Phase 1」执行记录 |
| 2026-12-06 | 平台基线锁定 Windows 11 24H2+（记录于本表） | 用户要求整个项目仅支持 Win11 24H2（10.0.26100）及以上。新增 `Directory.Build.props` 单点定义 `WindowsPlatformVersion`，四个项目 TFM 统一为 `net11.0-windows10.0.26100.0` 并设同值 `SupportedOSPlatformVersion`；新增启动守卫 `PlatformRequirements`（低于基线弹一行错误、退出码 1）。同日修复 R-16：控件模板把 double 当 `CornerRadius`，只在设置页渲染时崩溃；由此确立「界面冒烟必须逐页切换」规则 | `DECISIONS.md` D-52、`AGENTS.md` 第七/八节、`MAP.md` 第一节、`RUNBOOK.md` R-01/R-05、`RISKS.md` R-15/R-16 |
| 2026-12-06 | 用户全部验收 + 标题栏/主题/统计/字体四项（记录于本表） | 用户确认全部验收。按新要求：自绘标题栏与窗口同底色、右侧自绘窗口按钮、DWM 圆角（D-54）；设置页主题三态切换即时生效并写 config.json（D-56）；概览恢复统计为「数字+名词」三段无卡片（D-53，部分取代 D-48）；内嵌汉仪旗黑 65简，`Font.Family` 用绝对 pack URI（D-55）。踩坑记录：相对 URI 在 `/Themes/` 字典内被解析成 `/Themes/Resources/…` 导致字体静默回退，改用绝对 pack URI 后 `FontUri` 指向 zh-cn.ttf | `DECISIONS.md` D-53/D-54/D-55/D-56、`RISKS.md` R-17/R-18、`RUNBOOK.md` R-05、`MAP.md` 第一节 |

---

## 归档候选（未来可能产生）

- 需求文档修订（`source/` 换版）
- 技术基线调整（如 TFM 由 `net11.0-windows10.0.26100.0` 再变更）
- 架构边界调整（如 Generator 并入主解决方案）
- 已放弃的功能方向与其原因的完整说明
