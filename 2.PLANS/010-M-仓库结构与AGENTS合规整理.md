# 010-M 仓库结构与 AGENTS 合规整理

- 状态：已完成（提交 `f43a344`）
- 时间：2026-12-04
- 关联：新 `AGENTS.md`、`3.DOCS/019-T-仓库结构与AGENTS合规整理.md`
- 目标：补齐 PRD/SPEC/TEST，修正 ChangeLog 与 OUTPUT 索引，整理临时文件目录，统一文档路径。

## 范围

1. 创建 `1.PRD/`、`6.SPEC/`、`8.TEST/`。
2. `5.ChangeLog/` 重命名为 `7.ChangeLog/`。
3. `10.OUTPUT/output.md` 重命名为 `10.OUTPUT/OUTPUT.md`。
4. `TMP/` 按版本归档，重写 `TMP.md`，补 `out-of-project.md`。
5. 更新 README、DOCS、SDD、PLANS 等索引。
6. 检查旧路径引用与 Markdown 链接。
7. 提交并推送；不删除任何历史产物。

## 验收

- 根目录出现新 AGENTS 要求的十目录及索引。
- 旧路径 `5.ChangeLog`、`10.OUTPUT/output.md` 不再出现在有效链接中。
- 普通 Markdown 链接目标存在。
- `git status` 只包含本次文档/目录改动，不包含游戏代码改动。

## 施工记录

| 时间 | 内容 | 状态 |
|---|---|---|
| 2026-12-04 21:00 | 盘点结构、读取索引与核心源码 | 完成 |
| 2026-12-04 21:06 | 重命名目录、整理 TMP、建立 1.PRD/6.SPEC/8.TEST | 完成 |
| 2026-12-04 21:10 | 写 PRD、SPEC、TEST、DOCS/SDD/README 更新 | 完成 |
| 2026-12-04 21:20 | 链接检查通过；提交 `f43a344`；推送 | 已完成 |

## 遗留

- 旧构建快照超过三个版本，清理需用户许可。
- v0.114.0 玩法适配未实施。
