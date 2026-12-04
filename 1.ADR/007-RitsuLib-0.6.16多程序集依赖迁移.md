# 007 RitsuLib 0.6.16 多程序集依赖迁移

- 状态：已接受
- 日期：2026-12-05
- 项目版本：1.2.4
- 相关文件：`9.SRC/DarvRelicPoolMod/DarvRelicPoolMod.csproj`、`9.SRC/DarvRelicPoolMod.Fool/DarvRelicPoolMod.Fool.csproj`、`9.SRC/DarvRelicPoolMod/DarvRelicPoolMod.json`、`README.md`

## 背景

本项目自 1.0.0 起以 RitsuLib 0.5.14 为编译基线。运行时环境已经更新到 RitsuLib 0.6.16，历史日志显示本 mod 在 0.6.16 的 0.111.0 与 0.114.0 兼容分支下都能加载：

- 0.111.0：主程序集注册 13/13；设置页和 10 个 cosmetic 补丁、3 个必选补丁全部应用。
- 0.114.0：主程序集 13/13、愚者程序集 3/3；同样补丁全部应用。
- 证据：`C:\Users\13167\AppData\Roaming\SlayTheSpire2\logs\godot.log` 与 `godot2026-12-05T06.57.02.log`；归纳见 `3.DOCS/026-T-RitsuLib-0.6.16升级核对.md`。

RitsuLib 0.6.0 是一次破坏性重构：

- 程序集拆分为 loader、Runtime、Shared、Ui、Settings；只复制根 DLL 不够。
- 运行时按游戏 API 分支选择 `compat/<version>/` 变体。
- 自动注册的归属解析改为 `RitsuLibOwnedBy` → `RegisterModAssembly` → 游戏清单。
- 删除了本项目未使用的若干 API（Act 权重基线、日志镜像开关等）。

0.6.16 支持 0.107.1、0.111.0、0.113.0、0.114.0 四个兼容目标；本项目只需 0.111.1 与 0.114.0。

## 决策

1. 主程序集编译引用 `STS2.RitsuLib.Compat.0.111.0` 0.6.16，因为主程序集必须在 0.111.1 上完成类型加载，不得按 0.114.0 表面编译。
2. 愚者可选程序集编译引用 `STS2.RitsuLib` 0.6.16，因为它只在 0.114.0 加载，使用最高 API 表面。
3. 发布清单的最低 RitsuLib 版本从 0.5.14 提高到 0.6.16。
4. 不修改遗物、设置、补丁或本地化代码；本次只做依赖与构建链迁移，版本升至 1.2.4。
5. 保留 `ModTypeDiscoveryHub.RegisterModAssembly` 对主程序集与愚者程序集的归属登记，保持内容 ID 不变。

## 备选方案

| 方案 | 否决理由 |
|---|---|
| 继续编译引用 0.5.14 | 编译基线与运行时长期不一致；无法防止未来使用 0.6 专属 API 时误编译；清单仍会声明过期最低版本 |
| 主、愚者都引用 `STS2.RitsuLib` 0.6.16 | 主包按最高 API（0.114.0）构建，主程序集在 0.111.1 上存在类型加载风险 |
| 两个工程都引用 `STS2.RitsuLib.Compat.0.111.0` | 愚者程序集只面向上 0.114.0，使用 0.111.0 表面会丢掉 0.114 专属 API，后续愚者代码无法扩展 |
| 用本机目录引用替代 NuGet | 构建依赖本机路径，仓库不可复现；无法固定版本 |
| 只改清单，不改编译包 | 清单声明 0.6.16，但编译仍按 0.5.14，版本声明与二进制不一致 |

## 后果

- 玩家必须安装 RitsuLib 0.6.16 或更高版本；当前工作坊已安装 0.6.16。
- 主程序集在 0.111.1 与 0.114.0 上共用；愚者程序集仍只在 0.114.x 加载。
- RitsuLib 的程序集拆分意味着以后任何按单个程序集枚举类型的代码都必须覆盖 Shared、Ui、Settings 与 Runtime；本项目当前没有这种枚举。
- 自动注册的归属仍由 `RegisterModAssembly` 固定为 `DarvRelicPoolMod`，历史内容 ID 不变；历史日志中 13 个主遗物与 3 个愚者遗物的 ID 均保持原样。
- 0.6.16 的设置页仍保留 `RitsuModSettingsSubmenu.OnSubmenuOpened` 与 `OnSubmenuClosed`，现有“退出设置界面丢弃未保存改动”补丁无需迁移。
- 未来升级到 0.7 或更高版本时，必须重新检查兼容目标、程序集拆分和自动注册归属规则。
