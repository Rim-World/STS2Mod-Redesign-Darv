# T-013 RitsuLib 0.6.16 升级验证

- 日期：2026-12-05 07:26
- 对象：`DarvRelicPoolMod` 1.2.4
- 目的：确认依赖升级后的双程序集编译、安装与程序集引用一致；不启动游戏。

## 1. 编译

命令：

```powershell
# 实际执行时用的是 TMP/ref-111 与 TMP/ref-114；
# 完成后已整体移动到 TMP/1.2.4/ref111 与 TMP/1.2.4/ref114，内容与执行时相同。
powershell -NoProfile -ExecutionPolicy Bypass -File "9.SRC/DarvRelicPoolMod/build.ps1" `
  -MainSts2DataDir "TMP/1.2.4/ref111/data_sts2_windows_x86_64" `
  -FoolSts2DataDir "TMP/1.2.4/ref114/data_sts2_windows_x86_64"
```

结果：

| 程序集 | 参考游戏程序集 | 结果 | 警告 |
|---|---|---|---|
| `DarvRelicPoolMod.dll` | 0.111.1 `sts2.dll` | 0 error | 7 个既有警告 |
| `DarvRelicPoolMod.Fool.dll` | 0.114.0 `sts2.dll` | 0 error | 1 个既有警告 |

Godot `--headless --import` 与 `--export-pack` 退出码均为 0。

## 2. 依赖包

| 工程 | PackageReference | 版本 |
|---|---|---|
| 主工程 | `STS2.RitsuLib.Compat.0.111.0` | 0.6.16 |
| 愚者工程 | `STS2.RitsuLib` | 0.6.16 |

`DarvRelicPoolMod.deps.json` 记录 `STS2.RitsuLib.Compat.0.111.0/0.6.16`，五个 RitsuLib 程序集版本均为 `0.6.16.0`。

## 3. 安装

| 检查 | 结果 |
|---|---|
| 安装目录 | `C:\Game\Steam\steamapps\common\Slay the Spire 2\mods\DarvRelicPoolMod\` |
| 文件数 | 6 个游戏文件（另有 `.sts2-workshop-uploader` 目录） |
| manifest 版本 | `1.2.4` |
| RitsuLib `min_version` | `0.6.16` |
| 主程序集版本 | `1.2.4.0` |
| 愚者程序集版本 | `1.2.4.0` |
| 安装目录内 RitsuLib DLL | 无（由工作坊运行时提供） |
| pck 大小 | 732800 字节 |

## 4. 历史运行证据

本次没有启动游戏。以下为同一 RitsuLib 0.6.16 运行时下的历史日志：

- 0.111.0：`RitsuLib Version: 0.6.16 [compat branch: 0.111.0]`；主程序集 13/13；`darv_cosmetic` 10/10；`darv` 3/3。
- 0.114.0：`compat branch: 0.114.0`；`Fool companion loaded`；主程序集 13/13；愚者程序集 3/3；补丁 10/10 与 3/3。

这些日志证明 0.6.16 的加载、自动注册、设置页与补丁链路可用；本次只更换编译引用，不改这些代码路径。

## 5. 结论

静态与构建验证通过；1.2.4 依赖升级未发现需要修改的业务代码。实机启动、设置页与愚者内容未验证。

提交：`9c2fcd30fd`。
