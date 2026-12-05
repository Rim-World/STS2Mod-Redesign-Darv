using System;
using STS2RitsuLib.Patching.Models;
using STS2RitsuLib.Settings;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 自定义设置行的生命周期刷新。
/// - OnSubmenuOpened Postfix：ritsulib 已完成 EnsureUiUpToDate；随后按清空暂存后的 Read() 同步蛇眼行。
/// - OnLocaleChanged Postfix：语言切换后按当前 I18N 重设职业名；旧页面缓存可能随后被 ritsulib 释放，
///   所以 RefreshSneckoRows 对每个节点检查 IsInstanceValid，不操作已释放对象。
/// 只由这两个生命周期触发，不做逐帧轮询。
/// </summary>
public sealed class SettingsVisualRefreshPatcher : IPatchMethod
{
    public static string PatchId => "darv_settings_visual_refresh";
    public static string Description => "Refresh custom settings rows after the submenu opens or the locale changes";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Method<RitsuModSettingsSubmenu>("OnSubmenuOpened"),
        PatchTarget.Method<RitsuModSettingsSubmenu>("OnLocaleChanged"),
    ];

    public static void Postfix()
    {
        try
        {
            DarvSettingsUi.RefreshSneckoRows();
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error(
                $"{ModEntry.ModId}: failed to refresh settings visuals: {e}");
        }
    }
}
