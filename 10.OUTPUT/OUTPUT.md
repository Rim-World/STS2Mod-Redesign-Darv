# OUTPUT 索引

本目录存放构建产物、发布包与历史快照。目录内容不入库（`.gitignore` 只放行本文件），本表是索引入口。

## 01-构建产物

2026-12-06 按 W8 与“仅保留最近三个版本成品”规则，把 1.2.0 ~ 1.2.3 的五个快照移入 Windows 回收站。当前保留 1.2.4、1.2.5、1.2.6、1.2.7 四个快照；1.2.4 待回收。

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-12-05 07:26 | RitsuLib依赖升级第18版 | 1.2.4 | 873 KB / 6 文件 | RitsuLib 0.6.16；主工程 0.111.0 兼容包、愚者主包；无业务代码改动 |
| 2026-12-05 19:16 | 首回合辉星重复触发修复第19版 | 1.2.5 | 874 KB / 6 文件 | 首回合保留战前首次辉星标记；修复「崇拜」重复触发 |
| 2026-12-06 01:05 | 1.2.5审阅修复第20版 | 1.2.6 | 890 KB / 6 文件 | 汇总 REV-01~REV-23 修复；双程序集版本 1.2.6.0；主/愚者 DLL 与 pck 已安装；历史快照含 PDB |
| 2026-12-06 03:11 | 1.2.7审阅处置第21版 | 1.2.7 | 857 KB / 4 文件 | SAVE-02 磁盘回滚、SET-01 必选组、REL-03 无 PDB/源码、LOC-01、BUILD-04；主/愚者 DLL 与 pck |

## 02-发布包

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-11-01 | `DarvRelicPoolMod.v1.0.0.zip` | 1.0.0 | 366 KB / 4 文件 | v1.0.0 安装包，取自游戏 `mods/DarvRelicPoolMod/`，排除 `.sts2-workshop-uploader` 等点开头条目 |
| 2026-11-01 | `DarvRelicPoolModSourceCode.zip` | 1.0.0 | 288 KB / 125 条目 | v1.0.0 源码包，取自 `9.SRC/DarvRelicPoolMod/`，排除 `.godot/`、`bin/`、`obj/`、`*.dll`、`*.pck`、`*.pdb` |

发布页：https://github.com/Rim-World/STS2Mod-Redesign-Darv/releases/tag/v1.0.0

## 说明

- 构建产物的真源始终是 `9.SRC/DarvRelicPoolMod/`。
- 旧快照已放入回收站，可从回收站恢复；本次未做永久删除。
- 1.2.7 已安装到 `C:\Game\Steam\steamapps\common\Slay the Spire 2\mods\DarvRelicPoolMod\`，含主程序集、`DarvRelicPoolMod.Fool.dll` 与最终封面的 pck；不含 PDB；manifest 版本 1.2.7。
- 1.2.7 构建快照为 `10.OUTPUT/01-构建产物/1.2.7审阅处置第21版/`，4 个文件，约 857 KB。
- 发布包仍是 1.0.0；该历史 zip 不含 `DarvRelicPoolMod.Fool.dll`，不能用于 1.2.7。1.2.7 尚未制作工坊/GitHub 发布包。
- 当前表内保留 1.2.4、1.2.5、1.2.6、1.2.7 四个构建快照；1.2.4 待用户批准后回收。
