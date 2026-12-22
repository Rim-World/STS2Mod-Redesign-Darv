# DOCS 索引

本目录沉淀可复用的知识、调研结论与报告：T = 任务执行沉淀的知识与失败经验，R = 用户要求出具的报告（可行性、调研、审查），E = 关键证据陈列。工程决策见 1.ADR/，施工计划见 2.PLANS/，设计文档见 4.SDD/。

> 时效说明：001–021 包含 107、113、三语、条件编译、1.0.5/1.1.0 等历史版本事实；这些记录不等于 1.3.0 的支持范围。当前事实以 022–032、PRD、SDD、SPEC 与 README 为准。

## 文档清单

| 编号 | 分类 | 文档 | 说明 |
|---|---|---|---|
| 001 | R | [BaseLib-StS2 能力调研](001-R-BaseLib-StS2能力调研.md) | 基础库能力地图、关键 API、对「修改达弗」可用性评估（无覆盖 vanilla 的 API，需自写 Harmony）、版本兼容策略 |
| 002 | R | [STS2-RitsuLib 能力调研](002-R-STS2-RitsuLib能力调研.md) | 基础库能力地图、`AncientOption<Darv>` 追加选项 API、patch 脚手架、版本兼容（工作坊 0.5.14 已带 0.111.0 变体） |
| 003 | T | [塔1遗物对照表](003-T-塔1遗物对照表.md) | DustyTome 溯源（塔2 原创）、达弗 12 候选的塔1/塔2 对照（11 件塔1 BOSS 遗物移植）、塔1独有遗物精筛 77 件清单、18 件移植候选推荐 |
| 004 | T | [塔1遗物候选细节](004-T-塔1遗物候选细节.md) | 18 件候选的逐件机制说明与塔2 近似锚点，供选型比较 |
| 005 | T | [达弗现状机制与双版本差异](005-T-达弗现状机制与双版本差异.md) | 达弗事件完整机制：继承链、选项生成流程与精确概率、107/111 的 9/11 集合差异、出现与解锁机制、本地化（两版 50 键一致）、`RelicOption`/`DustyTome` 细节 |
| 006 | R | [RelicGrabBag 去重机制调研](006-R-RelicGrabBag去重机制调研.md) | 塔2「遗物不重复」机制全景：双袋按稀有度分桶、抽取不放回、Obtain 自动移除；达弗（Ancient 稀有度）与袋无关的明确结论；mod 新遗物接入条件 |
| 007 | T | [RitsuLib 设置多语言与重启方案](007-T-RitsuLib设置多语言与重启方案.md) | `ModSettingsText.I18N` 自动语言切换（含游戏内即时切换）、语言查询 API、「保存并重启」方案对比与 Steam 风险 |
| 008 | T | [塔1六遗物塔2机制映射](008-T-塔1六遗物塔2机制映射.md) | 符文立方体/痛楚印记/悬浮风筝/袖剑/核能电池/机械臂 → 塔2 机制对位（全部直接可行，附现成模板与行号）；塔2 状态牌体系说明 |
| 009 | R | [塔1 BOSS 遗物移植评估报告](009-R-塔1Boss遗物移植评估报告.md) | 塔1 BOSS 遗物整体移植到塔2 的可行性、工作量与风险分级 |
| 010 | T | [手动测试方案](010-T-手动测试方案.md) | 当前 1.3.0 手动测试流程：安装、三槽位统计、15 件遗物、设置（含愚者蛇眼开关）、图鉴、14 语言、111.1/115.0 边界、愚者版本门与预检回归；含控制台 `ancient DARV` 用法与统计模板；用户 2026-12-13 双版本验收通过；配套施工记录见 `2.PLANS/028` |
| 011 | T | [pck 解包方法与达弗 CG 定位](011-T-pck解包方法与达弗CG定位.md) | Godot pack format 3 头部与目录结构、ctex→WebP→PNG 提取法；达弗全部资源路径（事件 CG、纪元立绘、图标）；产出 `pics/darv.png` |
| 012 | R | [v0.113 兼容性评估](012-R-v0.113兼容性评估.md) | v0.113.0 初版评估：源码层未发现失效点；记录 `AllowedOptions` 过滤被 Prefix 绕过、`RelicModel.IsAllowed` 改非虚。**结论已于 2026-11-13 23:27 更正**，见 013 |
| 013 | R | [v0.113 兼容性与愚者回落核查](013-R-v0.113兼容性与愚者回落核查.md) | 修正 012：113 删除三参 `RelicOption`，旧 DLL 运行时 `MissingMethodException`；`AllPossibleOptions` 迭代器让异常逃出补丁；愚者路径选择正确但回退执行不干净；含日志、IL 差集与修复建议 |
| 014 | R | [三版本共存与愚者适配可行性](014-R-三版本共存与愚者适配可行性.md) | **历史报告**：107/111/113 单 DLL 共存与愚者路线 A；2026-12-05 决策改为 111.1/114 单包体，本文不再代表当前支持矩阵 |
| 015 | T | [v0.113 最小兼容修复](015-T-v0.113最小兼容修复.md) | 1.0.1：`RelicOption` 反射垫片、`AllPossibleOptions` 立即枚举、`NRelic._Ready`/`Reload` 双入口镜像与光效安全读取；含三版本编译与成员扫描证据 |
| 016 | T | [v0.113 图鉴二次修复](016-T-v0.113图鉴二次修复.md) | 1.0.2 图鉴空白修复但仍有 333 条 JIT 异常；1.0.3 改挂 `LoadRelicNodes` 单 Postfix + Finalizer，实机通过，0 异常 |
| 017 | T | [v0.113 袖剑补丁修复](017-T-v0.113袖剑补丁修复.md) | 1.0.3 袖剑 6 参目标未注册（`Type.GetType` 失败 + 107 也有 `CardPlay`）；1.0.4 按方法签名选 5/6 参，三版本反射验证通过 |
| 018 | R | [v0.111.1 与 v0.114.0 适配评估](018-R-v0.111.1与v0.114.0适配评估.md) | **历史报告（1.0.4）**：0.114 启动与补丁正常；当时提出愚者原版回落、`AllowedOptions` 过滤与支持矩阵收尾；当前已由 1.2.x 实施 |
| 019 | T | [仓库结构与 AGENTS 合规整理](019-T-仓库结构与AGENTS合规整理.md) | **历史记录（2026-12-04）**：补 1.PRD/6.SPEC/8.TEST，改名 7.ChangeLog/OUTPUT.md，整理 TMP；记录旧产物与 114 适配遗留 |
| 020 | T | [1.0.5 的 114 适配实施](020-T-1.0.5-114适配实施.md) | **历史记录（1.0.5）**：未知/愚者交还原版；五职业补 `IsAllowed`；三版本编译与 1.0.5 安装；实机回归待完成 |
| 021 | T | [愚者适配实施](021-T-愚者适配实施.md) | **历史记录（1.1.0）**：愚者设置、三件先古遗物、180°旋转、条件编译与四版本编译；当前实现已改为 1.2.x 单包体，旧数值由 023 取代 |
| 022 | T | [单包体与 14 语言实施](022-T-单包体与14语言实施.md) | 1.2.0：主程序集 111.1 基线 + 114 可选愚者程序集；14 语言清单、无头启动与 T-005 证据；实机与母语审校待回归 |
| 023 | T | [先古遗物效果调整](023-T-先古遗物效果调整.md) | 1.2.1：迷你储君 1/2/3；肥料识别悲伤与喜悦 1/2/3；`CardPileCmd` 与 `CardCmd.Transform` 钩子证据；14 语言官方术语 |
| 024 | R | [文档全面审计与修正](024-R-文档审计与修正.md) | 首轮 30 项 + 独立复核 36 项，累计 66 项文档问题：支持矩阵、状态值、条款废止、历史标记、索引、测试登记、产物与隐私清单；含验证与剩余历史说明 |
| 025 | T | [战斗开始格挡丢失排查](025-T-战斗开始格挡丢失排查.md) | 1.2.3：`DivineRight.AfterRoomEntered` 早于 `IsInProgress`，`GainBlock` 返回 0；暂存到 `BeforeCombatStart` 发放；含源码行号与 IL 证据 |
| 026 | T | [RitsuLib 0.6.16 升级核对](026-T-RitsuLib-0.6.16升级核对.md) | 1.2.4：主工程改用 0.111.0 兼容包、愚者用主包；0.6.0 破坏性变更逐项核对；无业务代码迁移；构建/安装证据与实机边界 |
| 027 | T | [先古迷你储君首回合首次辉星重复触发排查](027-T-先古迷你储君首回合首次辉星重复触发排查.md) | 1.2.5：战斗开始前 `AfterStarsGained` 已用掉首次标记，首个 `BeforeSideTurnStart` 旧实现清零导致「崇拜」重复触发；改为首回合保留、后续清零；核对肥料无同类 per-turn 标记与重复钩子 |
| 028 | R | [1.2.5 全面审阅](028-R-1.2.5全面审阅.md) | 全量源码/文档审阅、隔离构建、pck 与 14 语言校验、0.111.1 无头加载；发现发布文案、旧六件图标方向、设置写盘失败、蛇眼行生命周期、文档与官方术语问题；0.114.0 当前版本实机未覆盖 |
| 029 | R | [1.2.6 全面审阅](029-R-1.2.6全面审阅.md) | 1.2.6 源码/资源/构建/发布/文档审阅；原 SAVE-01 撤回，0 P1、7 P2、9 P3；用户处置：修复 SAVE-02/DOC-02/LOC-01/REL-03/SET-01/BUILD-04，其余不修；0.114.0 未运行 |
| 030 | T | [1.2.8 数值与作者信息](030-T-1.2.8数值与作者信息.md) | 先古指挥棒 35%→30%；14 语言描述；author 两行；双程序集 0 error；T-028/W8/回归门禁通过；未启动游戏 |
| 031 | T | [愚者版本下限与预检实施](031-T-愚者版本下限与预检实施.md) | 1.2.9：版本门改为数字 >=0.114.0；游戏与可选程序集双重预检；预检通过后才注册；0.111.1/0.114.0 实机通过；GitHub Release v1.2.9 |
| 032 | T | [1.3.0 的 0.115.0 适配](032-T-1.3.0-115适配.md) | 0.115 的旋律 API 变更、版本门 115、RitsuLib 0.6.19、115 无头与预检证据；0.111.1 编译/类型隔离；用户 2026-12-13 双版本验收通过；0.114 不再支持 |
| 033 | R | [参考库迁移与测试脚本路径更新](033-R-参考库迁移与测试脚本路径更新.md) | 参考库迁入版本桶与归档目录后，更新 3 个测试脚本的参考路径；W4b 与两个 W5 检查通过 |

## 第三方资料留档

`3.DOCS/online-docs/` 保存调研期抓取的官方/库文档原文，属于引用证据，不做改写：

- `BaseLib-Wiki-CustomAncientModel.html`、`BaseLib-Wiki-CustomRelic.html`、`BaseLib-Wiki-Features.html`：BaseLib Wiki 页面
- `ModTemplate-Wiki-Adding-Ancients.md`、`ModTemplate-Wiki-Modding-Basics.md`、`ModTemplate-Wiki-Setup.md`：Alchyr 官方 mod 模板 Wiki
- `RitsuLib-README.md`、`RitsuLibModTemplate-README.md`：RitsuLib 与模板仓库 README
- `SpireCodex-Darv-Event.html`：SpireCodex 上的达弗事件条目

## 参考库（本机路径）

以下目录均位于 `C:\Users\<用户名>\Desktop\Mod\STS2-Reference\`：

- `0.STS1-Reference\`：杀戮尖塔 1 参考（Java/libGDX，CFR 反编译 + 本地化）。
- `1.STS2-107Reference\`：v0.107（default）历史参考；当前不承诺支持。
- `2.STS2-111Reference\`：v0.111 参考；构建用 0.111.1 程序集位于 `2.STS2-111Reference/assemblies/sts2.dll`（0Harmony 从游戏目录补齐）。
- `3.STS2-113Reference\`：v0.113.0 已弃用，仅历史参考。
- `4.STS2-113.1Reference\`：v0.113.1 上一版参考；当前不承诺支持。
- `5.STS2-114Reference\`：v0.114.0 历史参考（反编译、本地化、留存 `assemblies/sts2.dll`）。
- `6.STS2-115Reference\`：v0.115.0 当前参考（反编译、本地化、留存 `assemblies/sts2.dll` 与 `sts2.xml`）。
- `6.STS2-Decompiled\`、`7.Mod-Decompiled\`：历史整包与 mod 反编译快照。
- `8.Mod-Sources\BaseLib-StS2\`、`8.Mod-Sources\STS2-RitsuLib\`：基础库本地仓库副本；RitsuLib 解包产物在 `7.Mod-Decompiled/ritsulib-decompiled*`。
- `8.Mod-Sources\ModTemplate-StS2\`：Alchyr 官方 mod 模板（BaseLib 依赖）。
- 线上：BaseLib Wiki（alchyr.github.io/BaseLib-Wiki）、RitsuLib 文档（sts2-ritsulib.ritsukage.com）、ModTemplate Wiki。
- 游戏：`C:\Game\Steam\steamapps\common\Slay the Spire 2`（当前安装 v0.115.0；0.111.1 参考程序集用于主程序集编译；RitsuLib 0.6.19）。

## 目录结构

- `1.PRD/` — 产品需求与验收（索引 `PRD.md`）
- `1.ADR/` — 架构决策记录（索引 `ADR.md`）
- `2.PLANS/` — 施工计划与施工记录回填（索引 `PLANS.md`）
- `3.DOCS/` — 本索引、知识与报告（`DOCS.md`）
- `4.SDD/` — 软件设计文档（索引 `SDD.md`）
- `6.SPEC/` — 对外规范（索引 `SPEC.md`）
- `7.ChangeLog/` — 版本日志分片（索引 `ChangeLog.md`）
- `8.TEST/` — 测试工具、数据与记录（索引 `TEST.md`）
- `9.SRC/DarvRelicPoolMod/` — 源码工程
- `10.OUTPUT/` — 构建产物与发布包（索引 `OUTPUT.md`）
