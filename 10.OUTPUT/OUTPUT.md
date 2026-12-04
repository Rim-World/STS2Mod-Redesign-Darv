# OUTPUT 索引

本目录存放构建产物、发布包与历史快照。目录内容不入库（`.gitignore` 只放行本文件），本表是索引入口。

## 01-构建产物

2026-12-05 已按用户批准把「新设计定稿第9版」「113兼容修复第10版」「114适配第11版」「愚者适配第12版」移入 Windows 回收站。当前保留三个快照。

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-12-05 00:58 | 单包体与14语言第13版 | 1.2.0 | 约 728 KB / 6 文件 | 111.1/114 单包体、运行时可选愚者程序集、14 语言；已被 1.2.1 取代 |
| 2026-12-05 02:20 | 先古效果调整第14版 | 1.2.1 | 733 KB / 6 文件 | 先古迷你储君 1 力量/2 活力/3 格挡；先古肥料生成悲伤或喜悦时 1 力量/2 格挡/3 瞄准；已被第15版取代 |
| 2026-12-05 02:48 | 封面定稿第15版 | 1.2.1 | 869 KB / 6 文件 | 最终 1:1 封面，六件塔1遗物放大；pck 内 `mod_image` 与 `pics/Cover_small.png` 逐像素相同 |

## 02-发布包

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-11-01 | `DarvRelicPoolMod.v1.0.0.zip` | 1.0.0 | 366 KB / 4 文件 | v1.0.0 安装包，取自游戏 `mods/DarvRelicPoolMod/`，排除 `.sts2-workshop-uploader` 等点开头条目 |
| 2026-11-01 | `DarvRelicPoolModSourceCode.zip` | 1.0.0 | 288 KB / 125 条目 | v1.0.0 源码包，取自 `9.SRC/DarvRelicPoolMod/`，排除 `.godot/`、`bin/`、`obj/`、`*.dll`、`*.pck`、`*.pdb` |

发布页：https://github.com/Rim-World/STS2Mod-Redesign-Darv/releases/tag/v1.0.0

## 说明

- 构建产物的真源始终是 `9.SRC/DarvRelicPoolMod/`。
- 旧快照已放入回收站，可从回收站恢复；本次未做永久删除。
- 1.2.1 已安装到 `C:\Game\Steam\steamapps\common\Slay the Spire 2\mods\DarvRelicPoolMod\`，含主程序集、`DarvRelicPoolMod.Fool.dll` 与最终封面的 pck。
- 发布包仍是 1.0.0；该历史 zip 不含 `DarvRelicPoolMod.Fool.dll`，不能用于 1.2.1。1.2.1 尚未制作工坊/GitHub 发布包。
