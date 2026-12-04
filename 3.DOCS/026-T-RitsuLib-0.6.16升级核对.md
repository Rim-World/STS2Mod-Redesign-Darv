# 026-T RitsuLib 0.6.16 升级核对

- 日期：2026-12-05
- 对象：`DarvRelicPoolMod` 1.2.4
- 结论：**无需代码迁移**。主程序集改用 0.111.0 兼容包、愚者程序集改用主包，清单最低版本升至 0.6.16；构建与安装通过，实机未验证。

## 1. 版本事实

| 项 | 值 | 证据 |
|---|---|---|
| 原编译基线 | RitsuLib 0.5.14 | 旧 csproj |
| 当前运行时 | RitsuLib 0.6.16 | 工作坊 `3747602295/mod_manifest.json` |
| 最新 NuGet | 0.6.16（2026-11-25） | NuGet flat container / GitHub release |
| 兼容目标 | 0.107.1、0.111.0、0.113.0、0.114.0 | `ritsulib-variants.manifest` |
| 本项目目标 | 0.111.1、0.114.0 | PRD/SPEC |

## 2. 0.6.0 破坏性变更核对

| 变更 | 对本 mod 的影响 | 处理 |
|---|---|---|
| 程序集拆分为 loader / Runtime / Shared / Ui / Settings | 编译需引用完整包；运行时需完整目录 | NuGet 包已自动提供；不复制 RitsuLib 到本 mod |
| 运行时按 API 选择 `compat/<version>` | 主程序集必须用 0.111 表面；愚者用 0.114 表面 | 主工程用 `Compat.0.111.0`；愚者工程用主包 |
| 自动注册归属改为 `RitsuLibOwnedBy` → `RegisterModAssembly` → 清单 | 愚者程序集是动态加载，必须显式登记 | 现有 `FoolSupport` 已调用 `RegisterModAssembly(ModId, companion)` |
| 删除 Act 权重基线、日志镜像开关等 API | 本项目未使用 | 无改动 |
| `HookedSingletonModel` 行为变化 | 本项目未使用 | 无改动 |

## 3. 运行证据

历史 0.6.16 日志已经覆盖本 mod 的两个游戏分支：

- 0.111.0：`RitsuLib Version: 0.6.16 [compat branch: 0.111.0]`；主程序集 `13 operation(s), 13 succeeded`；`darv_cosmetic` 10/10、`darv` 3/3。
- 0.114.0：`compat branch: 0.114.0`；`Fool companion loaded`；主程序集 13/13、愚者程序集 3/3；`darv_cosmetic` 10/10、`darv` 3/3。

证据文件：

- `C:\Users\13167\AppData\Roaming\SlayTheSpire2\logs\godot.log`
- `C:\Users\13167\AppData\Roaming\SlayTheSpire2\logs\godot2026-12-05T06.57.02.log`

这些日志对应 1.2.2 的旧编译产物（其中愚者程序集为 1.2.1）；本次 1.2.4 只换编译引用和版本号，未改注册、补丁或设置逻辑。

## 4. API 核对

- `RitsuLibFramework` 的 0.111.0 与 0.114.0 反编译差异只有内部补丁注册，公开入口签名一致。
- 0.6.16 源码中 `RitsuModSettingsSubmenu.OnSubmenuOpened`、`OnSubmenuClosed` 仍存在，`SettingsPendingResetPatcher` 目标有效。
- `ModSettingsToggleControl`、`ModSettingsText.I18N`、`AddCustom`、`IModSettingsUiActionHost.MarkDirty` 仍存在。
- `DeferredSaveBinding` 所需 `IModSettingsBinding`、`IStructuredModSettingsValueBinding<bool>`、`IDefaultModSettingsValueBinding<bool>` 仍存在。
- 默认开关在 0.6.16 中仍执行 `Binding.Write(value)` + `host.MarkDirty(binding)`；本 mod 的 `Save()` 空操作仍能阻止自动落盘。

## 5. 本次验证

- 主工程：0.111.1 参考程序集编译，0 error / 7 个既有警告。
- 愚者工程：0.114.0 参考程序集编译，0 error / 1 个既有警告。
- 安装 manifest：`1.2.4`，RitsuLib `min_version` 0.6.16。
- 安装目录无 RitsuLib DLL 副本；依赖由工作坊运行时提供。
- 未启动游戏。

## 6. 未验证

- 1.2.4 的实际启动日志、设置页视觉、保存并退出、愚者内容与补丁冲突。
- 0.111.1 的实机设置页与达弗事件。
- 0.114.0 的实机愚者内容。

## 7. 后续建议

1. 用户下一次启动游戏后检查日志中的 `RitsuLib Version: 0.6.16`、主/愚者注册数与补丁数。
2. 0.114.0 需要单独切分支测试；0.111.1 当前安装可以直接验证。
3. 若 RitsuLib 升级到 0.7，重新评估程序集拆分与自动注册归属。

## 8. 独立审阅

- 2026-12-05：独立审阅结论为无 blocker，认可无需业务代码迁移。
- 指出三处低优先级文档问题：历史日志实际为 1.2.2（愚者 1.2.1）、测试命令的参考目录归档路径、DOCS 索引仍写 1.2.3；均已修正。
- 审阅同时确认：NuGet 包与工作坊运行时中本 mod 使用的类型公开签名一致；`FlushDirtyBindings`、`OnSubmenuOpened/Closed`、`RegisterModAssembly` 行为未被 0.6.16 破坏。
