# 重做达弗（STS2Mod-Redesign-Darv）

《杀戮尖塔2》mod：重构先古之民「达弗（Darv）」的三个选项，把原版的随机集合换成固定三槽位结构，并引入《杀戮尖塔1》的 BOSS 遗物、储君/亡灵契约师的先古遗物，以及 0.115.0 愚者的三件先古遗物。

Redesigns the three options of Ancient Darv in *Slay the Spire 2*: a fixed three-slot layout replaces the vanilla random relic sets, with Boss relics ported from *Slay the Spire 1* and new Ancient relics for the Regent and Necrobinder.

| 项 | 值 |
|---|---|
| Mod id | `DarvRelicPoolMod` |
| 显示名 | 重做达弗（Redesign Darv） |
| 版本 | 1.3.0 |
| 作者 | steam@再玩小卡组找人弄你<br>github@Rim-World |
| 依赖 | `STS2-RitsuLib ≥ 0.6.19` |
| 最低游戏版本 | 0.111.1（同一包体支持 0.111.1 与 0.115.0；0.115.0 游戏预加载愚者，预检后注册） |

## 功能

### 三槽位结构

- **选项 1**：星盘 / 潘多拉魔盒 / 黑星 / 召唤铃铛 / 空鸟笼 五选一；清空起始牌组的修饰下剔除潘多拉魔盒；符文金字塔先做一次 **20%** 判定占位。
- **选项 2**：添水 / 灵体外质 / 贤者之石 / 天鹅绒颈圈 / 异蛇之眼 五选一；仅在选项 1 未命中时再对符文金字塔做一次 **20%** 判定。两槽位互斥，金字塔合计概率约 **36%**。
- **选项 3**：尘封魔典 **50%** / 职业专属遗物池 **50%**（池内均等）。

### 职业专属池

| 职业 | 池内容 |
|---|---|
| 铁甲战士 | 符文立方体、痛楚印记 |
| 静默猎手 | 悬浮风筝、袖剑 |
| 故障机器人 | 核能电池、机械臂 |
| 储君 | 先古月亮糕点、先古迷你储君、先古橙色团块 |
| 亡灵契约师 | 先古书签、先古大帽子、先古象牙麻将牌 |
| 愚者（0.115.0） | 先古指挥棒、先古肥料、先古合股线 |

前三个职业的 6 件来自《杀戮尖塔1》，效果照搬；储君/亡灵/愚者的 9 件是其稀有遗物的加强版，与稀有版**双向互斥**：已持有稀有版则达弗不再给出对应先古版，获得先古版则本局该稀有版不再从任何渠道出现。

愚者三件先古遗物：

- **先古指挥棒**：当你持有至少两种旋律时，在你的下个回合开始前，受到的攻击伤害减少 30%。
- **先古肥料**：每当你生成悲伤或喜悦时，获得 1 点力量、2 点格挡、3 点瞄准。
- **先古合股线**：每当你让一支箭矢松脱时，获得 1 点费用和 5 点格挡。

### 设置页（RitsuLib）

1. 5 个基础职业开关；0.115.0 复用游戏预加载的可选程序集，并在预检通过后额外显示愚者开关；关闭后该职业三个选项完全回退到**该版本原版**逻辑；
2. 铁甲战士「痛楚印记」与 故障机器人「核能电池」互换（塔2 把塔1 的状态牌体系给了故障机器人）；
3. 6 个「槽位 2 异蛇之眼出现开关」按职业分开（0.115.0 通过预检后含愚者；0.111.1 为 5 个。蛇眼的加费逻辑对储君适配很差）；
4. 联机说明；
5. **保存并退出**：只有点击该按钮才写盘，未保存的改动不会生效，退出设置界面即丢弃。

## 兼容性

- 1.3.0 单包体支持 0.111.1 与 0.115.0；0.114.0、0.107、0.113 不再支持。1.3.0 把愚者版本门改为数字版本 `>=0.115.0`，并在加载前后检查游戏 API 与可选程序集；预检失败时隐藏愚者内容。1.2.8 的先古指挥棒 30% 与两行作者信息继续保留。RitsuLib 最低 0.6.19。
- 主程序集只引用两版共有 API；0.111.1 不加载 `DarvRelicPoolMod.Fool.dll`；0.115.0 由游戏按 `extra_dlls` 预加载，主程序集复用，并在版本门与预检通过后注册。预加载发生在版本门之前；额外程序集损坏或未来版本类型不兼容时可能使整个 mod 失败，0.115.0 正常安装已验证。
- 0.115.0 的未知角色和关闭职业直接走原版方法；五个基础职业与愚者使用 `IsAllowed` 过滤。1.3.0 的 0.115.0 无头启动已显示游戏预加载、主程序集复用、愚者预检通过并注册；用户 2026-12-13 在 0.111.1 与 0.115.0 实机验收通过。见 `8.TEST/1.3.0/headless-115.stdout.log`。
- 仅对基础五职业与 0.115.0 愚者生效；其他 mod 角色和未来新角色走原版回退。
- 联机兼容性未经仔细测试（各玩家按自己的设置生成选项）。
- 不保证与盗版、修改版、移动版、老旧版本、冷门 mod、次级 mod 的兼容性。
- 语言：eng、zhs、zht、deu、esp、fra、ind、ita、jpn、kor、pol、ptb、rus、spa 共 14 种。

## 安装

> 当前 1.3.0 快照在 `10.OUTPUT/01-构建产物/1.3.0-115适配第24版/`（4 个运行文件，不含 PDB）；1.3.0 已发布 [GitHub Release v1.3.0](https://github.com/Rim-World/STS2Mod-Redesign-Darv/releases/tag/v1.3.0)，附件含安装包与源码包。`10.OUTPUT/02-发布包/` 的 1.0.0 zip 是历史包，不含 `DarvRelicPoolMod.Fool.dll`，不要用于 1.3.0。

1. 通过创意工坊订阅 `STS2-RitsuLib`（最低 0.6.19；当前工作坊运行时为 0.6.19）；
2. 把主 DLL、`DarvRelicPoolMod.Fool.dll`、pck、json 放入
   `Slay the Spire 2/mods/DarvRelicPoolMod/`；
3. 启动游戏，在 mod 列表中确认已加载。

## 构建

前置：.NET SDK（net9.0）、Godot 4.5.1（带 .NET 支持）、本机已安装《杀戮尖塔2》。

```powershell
./9.SRC/DarvRelicPoolMod/build.ps1 -MainSts2DataDir "<0.111.1 reference directory>"
```

`build.ps1` 依次构建主程序集与愚者可选程序集，再执行 Godot `--headless --import` → `--export-pack`，最后把主/愚者两个 dll，加上 pck、json 复制到游戏 `mods/DarvRelicPoolMod/`；发布构建不再复制 PDB。`-MainSts2DataDir` 为必填，必须指向含 `sts2.dll` 与 `0Harmony.dll` 的 0.111.1 参考目录；脚本会强制 `Rebuild` 主程序集。本机游戏若切在 0.111.1，必须另传 `-FoolSts2DataDir "<0.115.0 reference directory>"`，否则愚者程序集找不到 0.115 专属类型。相对参考目录路径从仓库根目录解析；不要先 `cd` 到工程目录。

两条必须遵守的约束：

- pck 内所有资源必须带 `res://DarvRelicPoolMod/` 前缀，否则会覆盖游戏同名资源且不会被本地化合并；
- `export_presets.cfg` 的 `export_filter` 必须是 `selected_resources`。

## 目录结构

```
STS2Mod-达弗修改/
├── AGENTS.md            # 工作区通用规范（拷贝自上级目录）
├── README.md            # 本文件
├── CHANGELOG.md         # Keep a Changelog 单文件更新日志
├── LICENSE              # MITNC-1.0（MIT + No Claude）
├── 1.PRD/               # 产品需求与验收（索引 PRD.md；用户 prompt 不入库）
├── 1.ADR/               # 架构决策记录（索引 ADR.md）
├── 2.PLANS/             # 施工计划与回填（索引 PLANS.md）
├── 3.DOCS/              # 知识与调研报告（索引 DOCS.md）
├── 4.SDD/               # 软件设计文档（索引 SDD.md）
├── 6.SPEC/              # 对外规范（索引 SPEC.md）
├── 7.ChangeLog/         # 版本日志分片（索引 ChangeLog.md）
├── 8.TEST/              # 测试工具、数据与记录（索引 TEST.md）
├── 9.SRC/               # 主工程 DarvRelicPoolMod/ 与愚者可选工程 DarvRelicPoolMod.Fool/
├── 10.OUTPUT/           # 构建产物与发布包（索引 OUTPUT.md，其余不入库）
├── PRIVACY/             # 隐私与机密（索引 PRIVACY.md，不入库）
├── TMP/                 # 临时与过程文件（索引 TMP.md，其余不入库）
├── TOOLS/               # 自写脚本（索引 TOOLS.md）
├── description/         # 创意工坊/发布文案（中英文）
└── pics/                # 封面与素材图
```

## 文档索引

- 需求与验收：[1.PRD/PRD.md](1.PRD/PRD.md)
- 决策：[1.ADR/ADR.md](1.ADR/ADR.md)
- 计划：[2.PLANS/PLANS.md](2.PLANS/PLANS.md)
- 知识与报告：[3.DOCS/DOCS.md](3.DOCS/DOCS.md)
- 设计：[4.SDD/SDD.md](4.SDD/SDD.md)
- 规范：[6.SPEC/SPEC.md](6.SPEC/SPEC.md)
- 版本日志：[7.ChangeLog/ChangeLog.md](7.ChangeLog/ChangeLog.md)
- 测试：[8.TEST/TEST.md](8.TEST/TEST.md)
- 发布文案：[description/重做达弗_中文.md](description/重做达弗_中文.md)、[description/重做达弗_英文.md](description/重做达弗_英文.md)

## 版本

当前 `1.3.0`（2026-12-11）。详见 [CHANGELOG.md](CHANGELOG.md)。

## 致谢

- 使用 Deepseek Harness（WebUI）+ DeepSeek V4 Flash（0731 GA）开发；感谢 Saint Liang。
- 感谢《杀戮尖塔2》团队让 mod 制作对玩家更友好。
- 感谢 BaseLib 与 RitsuLib 的开发者提供的开源实现与文档。

## 仓库地址

https://github.com/Rim-World/STS2Mod-Redesign-Darv

许可：[MITNC-1.0（MIT + No Claude）](https://github.com/the-shop/mitnc)，许可证全文见 [LICENSE](LICENSE)。该许可基于 MIT 风格条款，排除了 Anthropic, PBC 及其关联方，并要求衍生作品保留相同的排除条款；它是源码可用许可，不是 OSI 认可的开源许可。

欢迎在仓库 issue 与创意工坊评论区反馈。
