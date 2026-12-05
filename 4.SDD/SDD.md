# SDD 索引

本目录是《重做达弗（DarvRelicPoolMod）》的软件设计文档：总体设计一份，模块级文档按需增补，编号三位递增。

| 编号 | 文档 | 说明 |
|---|---|---|
| 001 | [总体设计](001-总体设计.md) | 设计目标、系统架构、模块划分、达弗选项生成数据流、补丁策略、设置数据结构与写入语义、遗物实现要点、异常兜底、兼容策略、构建与测试方案、未验证项 |
| 002 | [兼容与补丁组件](002-兼容与补丁组件.md) | 跨版本反射垫片、选项/图鉴/镜像/设置补丁的职责、边界、失败方式与依赖方向 |
| 003 | [单包体与愚者可选程序集](003-单包体与愚者可选程序集.md) | 主/可选程序集边界、版本下限、加载前后预检、失败降级、构建顺序 |

## 模块划分（当前）

| 模块 | 对应源码 | 设计文档 |
|---|---|---|
| 入口装配 | `ModEntry.cs` | 001 §2、§3 |
| 选项生成 | `DarvOptionPool.cs`、`DarvAllPossibleOptions.cs` | 001 §4、002 §1.3 |
| 遗物 | `DarvModRelicPool.cs`、`Relics/*.cs` | 001 §7 |
| 愚者版本门与预检 | `FoolSupport.cs`、`FoolVersionGate.cs`、`FoolGamePreflight.cs`、`FoolCompanionPreflight.cs`、`9.SRC/DarvRelicPoolMod.Fool/*` | 003、001 §3、§8 |
| 设置 | `DarvSettings.cs`、`DarvSettingsUi.cs`、`DeferredSaveBinding.cs` | 001 §6 |
| 兼容层 | `RelicOptionCompat.cs`、`Patches/WristBladeCompatPatcher.cs` | 002 §1.1、§1.4 |
| 失败开关 | `CustomBehaviorGate.cs` | 001 §2、§8 |
| 补丁 | `Patches/*.cs` | 001 §5、002 |
| 构建与资源 | `build.ps1`、`export_presets.cfg`、`project.godot` | 001 §9 |

> 模块划分如需增减，先在 2.PLANS/ 立项并在本表登记，再动代码。
