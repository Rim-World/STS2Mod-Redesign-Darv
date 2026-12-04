# 仓库结构与 AGENTS 合规整理

- 日期：2026-12-04
- 范围：仓库根目录的文档结构、索引、命名、临时文件与输出登记
- 方式：按新 `AGENTS.md` 逐项对照；只移动/新建文档，未改游戏代码
- 状态：结构补齐已完成；提交 `f43a344`。历史产物清理与 114 玩法回归未完成

## 1. 新增目录

| 路径 | 内容 |
|---|---|
| `1.PRD/` | `PRD.md`、`001-项目范围与验收.md`、`用户prompt/`（不入库） |
| `6.SPEC/` | `SPEC.md`、001~004 规范分篇 |
| `8.TEST/` | `TEST.md`、1.0.4 两份测试记录 |

## 2. 重命名与移动

| 原路径 | 新路径 | 原因 |
|---|---|---|
| `5.ChangeLog/` | `7.ChangeLog/` | 十目录编号规范 |
| `10.OUTPUT/output.md` | `10.OUTPUT/OUTPUT.md` | 索引文件名规范 |
| `TMP/analysis-114/` | `TMP/1.0.5/analysis-114/` | 按版本归档 |
| `TMP/compat-build/` | `TMP/1.0.4/compat-build/` | 按版本归档 |
| `TMP/final-build-1.0.1/` | `TMP/1.0.4/final-build-1.0.1/` | 按版本归档 |
| `TMP/*.il` | `TMP/1.0.4/il/` | 单文件散落改为分类目录 |
| `TMP/reflection-target/` 等 | `TMP/1.0.4/verify/` | 验证临时目录归类 |
| `TMP/01-旧Git仓库/`、`02-缓存与临时/` | `TMP/1.0.0/` | 版本归档；当前为空 |

## 3. 索引更新

- `README.md`：补 1.PRD、6.SPEC、8.TEST、7.ChangeLog、OUTPUT.md 路径。
- `3.DOCS/DOCS.md`：补 018、019，修正 `10.OUTPUT` 索引名和目录结构。
- `4.SDD/SDD.md`：新增 002 兼容与补丁组件，补模块表。
- `2.PLANS/PLANS.md`：新增 010 结构整理计划与回填。
- `7.ChangeLog/ChangeLog.md`：目录改名后的索引保持有效。
- `TMP/TMP.md`：改为按版本分组，补六列登记；新增 `out-of-project.md`。
- `10.OUTPUT/OUTPUT.md`：改名并补历史产物说明。

## 4. 未完成

- `10.OUTPUT/01-构建产物/` 仍有 10 个历史快照。新规范要求只保留最近三个版本；删除旧快照需要用户明确许可，当前未动。
- v0.114.0 的完整适配（愚者原版回退、`AllowedOptions` 过滤、玩法回归）未实施，见 `018-R`。
- 早期对话的 prompt 没有完整原件，`1.PRD/用户prompt/` 只从本轮开始保存。

## 5. 验证

- 已执行：目录/索引静态检查、旧路径残留搜索、Markdown 链接检查。
- 未执行：游戏启动与玩法回归。
