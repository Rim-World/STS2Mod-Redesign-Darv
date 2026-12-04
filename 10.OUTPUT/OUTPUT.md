# OUTPUT 索引

本目录存放构建产物、发布包与历史快照。目录内容不入库（`.gitignore` 只放行本文件），本表是索引入口。

## 01-构建产物

按新 `AGENTS.md` 只保留最近三个构建快照。2026-12-04 已将更早的 8 个快照移入 Windows 回收站。

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-08-29 02:38 | 新设计定稿第9版 | 1.0.0 | 786 KB / 117 文件 | 官方图集帧 + 渲染层翻转、三语文案定稿、新封面图标；对应远端 `bb5aeab` |
| 2026-11-14 00:32 | 113兼容修复第10版 | 1.0.1 | 451 KB / 5 文件 | v0.113 最小兼容：反射 `RelicOption`、迭代器立即枚举、镜像 `_Ready`/`Reload` 双入口 |
| 2026-12-04 21:50 | 114适配第11版 | 1.0.5 | 约 440 KB / 5 文件 | v0.114 适配：未知/愚者交还原版、五职业补 `IsAllowed` 过滤；已安装，实机待回归 |

## 02-发布包

| 时间 | 名称 | 版本号 | 大小 | 说明 |
|---|---|---|---|---|
| 2026-11-01 | `DarvRelicPoolMod.v1.0.0.zip` | 1.0.0 | 366 KB / 4 文件 | v1.0.0 安装包，取自游戏 `mods/DarvRelicPoolMod/`，排除 `.sts2-workshop-uploader` 等点开头条目 |
| 2026-11-01 | `DarvRelicPoolModSourceCode.zip` | 1.0.0 | 288 KB / 125 条目 | v1.0.0 源码包，取自 `9.SRC/DarvRelicPoolMod/`，排除 `.godot/`、`bin/`、`obj/`、`*.dll`、`*.pck`、`*.pdb` |

发布页：https://github.com/Rim-World/STS2Mod-Redesign-Darv/releases/tag/v1.0.0

## 说明

- 构建产物的真源始终是 `9.SRC/DarvRelicPoolMod/`。
- 旧快照已放入回收站，可从回收站恢复；本次未做永久删除。
- 1.0.5 已安装到 `C:\Game\Steam\steamapps\common\Slay the Spire 2\mods\DarvRelicPoolMod\`。
- 发布包仍是 1.0.0；1.0.5 尚未制作工坊发布包。
