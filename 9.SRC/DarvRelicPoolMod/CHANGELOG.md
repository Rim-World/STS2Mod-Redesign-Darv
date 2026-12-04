# Changelog

本文件遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/) 与[语义化版本](https://semver.org/lang/zh-CN/)。版本日志的完整七字段记录见 `7.ChangeLog/`。

## 未发布

### 变更

- 仓库整理为 AGENTS 十目录结构：`adr/`→`1.ADR/`、`plans/`→`2.PLANS/`、`docs/`+`research/`→`3.DOCS/`、`src/`→`9.SRC/`、`mods/`→`10.OUTPUT/01-构建产物/`、`TEMP/`→`TMP/`+`TOOLS/scripts/`。
- 文档按编号重命名并重建索引；新增 `4.SDD/`、`7.ChangeLog/`、`PRIVACY/`、`TMP/`、`TOOLS/` 与根 `CHANGELOG.md`、`.gitignore`。
- 2026-12-04：补 `1.PRD/`、`6.SPEC/`、`8.TEST/`；`5.ChangeLog/`→`7.ChangeLog/`；`10.OUTPUT/output.md`→`10.OUTPUT/OUTPUT.md`；TMP 按版本归档；源码根新增 `9.SRC/DarvRelicPoolMod/CHANGELOG.md`。
- 代码内容未做任何修改。

提交编号：`8fe5b8b1ccdb340387eabd7c541bd1db8171eda3`

2026-12-04 的目录规范整理提交编号：`f43a344`。

## [1.0.5] - 2026-12-04

### 修复

- v0.114.0 beta：未知角色、mod 角色和关闭职业现在直接执行游戏原版 `GenerateInitialOptions`，不再使用旧逻辑副本；愚者与未来角色自动继承原版 `AllowedOptions` 过滤。
- v0.114.0 beta：五个自定义职业在槽位 1、槽位 2、槽位 3 抽取前执行 `RelicModel.IsAllowed(owner.RunState)`；Blitz 不再出现黑星、灵体外质，第三幕后期禁用遗物不再出现。
- 过滤后无法生成三个允许选项时，补丁抛异常并回退原版方法，不再返回未过滤的符文金字塔。

### 变更

- 版本号 `1.0.5`；三槽位结构、概率、设置页、本地化与图鉴外观不变。
- `VanillaFallbackPool` 从主路径移除并标记为历史审计代码。

提交编号：`44e466b`。

## [1.0.4] - 2026-11-14

### 修复

- 修复袖剑（WristBlade）+4 伤害在 0.113 静默失效：1.0.3 的 `Type.GetType` 在该加载环境返回 `null`，只注册了 5 参 `ModifyDamageAdditive`，而 0.113 只有 6 参方法。1.0.4 改为从已加载的 `sts2` 程序集取 `CardPlay` 类型，并用 `GetMethod` 检查 6 参签名；107 选 5 参，111/113 选 6 参。
- 修复 0.113 图鉴整页空白（1.0.2）以及外观/排序补丁叠加在已占用方法上产生的 333 条 MonoMod JIT 异常（1.0.3）：外观与排序合并到 `NRelicCollectionCategory.LoadRelicNodes` 单 Postfix，并加 Finalizer 兜底。

### 变更

- 版本号 `1.0.4`；三槽位结构、设置页、本地化、图鉴轮廓与排序不变。

## [1.0.1] - 2026-11-14

### 修复

- 适配游戏 v0.113.0：`AncientEventModel.RelicOption` 删除三参重载后，mod 的 `AllPossibleOptions` 与选项生成不再抛 `MissingMethodException`。新增运行时反射垫片，兼容 0.107 / 0.111 / 0.113。
- 修复 v0.113 打开遗物图鉴时整页空白：`AllPossibleOptions` 迭代器改为在补丁 `try/catch` 内立即枚举，异常可回退原版，不再中断 `NRelicCollection.LoadRelics`。
- 修复 v0.113 `Loadout` 面板条目缺失：同一异常不再从 `AllPossibleOptions` 逃出。
- 修复 v0.113 先古遗物图标镜像补丁读取未赋值 `NRelic.Model` 抛异常：改为 `NRelic._Ready` + `NRelic.Reload` 双入口，并安全处理模型未就绪。
- 修复图鉴光效补丁读取未赋值 `NRelic.Model` 刷错误日志。

### 变更

- `build.ps1` 新增可选 `-Sts2DataDir`，可用缓存的旧版本 `sts2.dll` 编译并验证三版本兼容。
- 版本号 `1.0.1`；玩法、选项池、设置和本地化未改动。

## [1.0.0] - 2026-08-29

### 新增

- 三槽位选项结构：槽位 1 五件（星盘/潘多拉魔盒/黑星/召唤铃铛/空鸟笼）、槽位 2 五件加费遗物、槽位 3 尘封魔典 50% + 职业专属池 50%。
- 符文金字塔在槽位 1、槽位 2 各做一次 20% 判定且互斥，合计约 36%。
- 6 件《杀戮尖塔1》BOSS 遗物：符文立方体、痛楚印记、悬浮风筝、袖剑、核能电池、机械臂。
- 6 件储君/亡灵契约师先古遗物：先古月亮糕点、先古迷你储君、先古橙色团块、先古书签、先古大帽子、先古象牙麻将牌。
- 先古版与稀有版的双向互斥（达弗池剔除 + 获得后从遗物袋移除）。
- 设置页：5 职业开关、痛楚印记↔核能电池互换、5 个蛇眼按角色开关、联机说明、保存并退出；eng/zhs/zht 三语。
- 图鉴角色光效（铁甲红、静默绿、故障蓝、储君橙、亡灵粉）、五职业顺序排序、先古图标渲染层翻转。

### 变更

- 尘封魔典分支保留原版 `SetupForPlayer` 的按角色发牌机制。
- 未知角色与关闭开关的职业统一回退到该版本原版 `_validRelicSets` 逻辑。

### 修复

- `pck` 资源缺少 `res://DarvRelicPoolMod/` 前缀导致覆盖官方遗物本地化表、文本显示为 key。
- 新遗物缺图标 override 导致图标缺失。
- default 107 下袖剑 +4 伤害静默失效（`ModifyDamageAdditive` 两版签名不同）。
- 设置页退出即保存、未保存改动残留显示（改为暂存 + 保存并退出唯一落盘）。
- 遗物描述缺少能量/星辉图标与关键词配色。

### 已知问题

- 联机兼容性未经仔细测试。
- 与盗版、移动版、冷门 mod、次级 mod 的兼容性不保证。
- 仓库没有自动化测试，验证依赖 `3.DOCS/010-T-手动测试方案.md` 的手动流程。
