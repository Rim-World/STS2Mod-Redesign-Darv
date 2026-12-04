using Godot;
using MegaCrit.Sts2.Core.Nodes.Relics;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 战斗遗物栏/顶栏的 hover 直接 tween NRelic.Icon.Scale，会覆盖 NRelicMirrorPatcher 的 180°。
/// 对愚者三件先古遗物改为带符号的目标缩放，保证 hover 前后图标与轮廓同向。
/// </summary>
public sealed class NRelicInventoryHoverPatcher : IPatchMethod
{
    public static string PatchId => "darv_inventory_hover_focus_rotation";
    public static string Description => "Keep The Fool's ancient relic icons at 180 degrees and enlarged while focusing the combat relic bar";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NRelicInventoryHolder>("OnFocus"),
    ];

    public static void Postfix(NRelicInventoryHolder __instance)
    {
        try
        {
            var relic = __instance.Relic;
            if (relic == null || !NRelicMirrorPatcher.IsFoolAncient(relic.Model))
            {
                return;
            }
            __instance._hoverTween?.Kill();
            ApplyScale(relic, 1.25f);
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: inventory hover focus rotation failed: {e}");
        }
    }

    internal static void ApplyScale(NRelic relic, float factor)
    {
        var icon = relic.Icon;
        if (icon == null)
        {
            return;
        }
        icon.PivotOffset = icon.Size * 0.5f;
        icon.Scale = new Vector2(-factor, -factor);
        if (relic.Outline != null)
        {
            relic.Outline.PivotOffset = relic.Outline.Size * 0.5f;
            relic.Outline.Scale = new Vector2(-factor, -factor);
        }
    }
}

/// <summary>战斗遗物栏失焦：恢复带负号的 1 倍缩放。</summary>
public sealed class NRelicInventoryUnfocusPatcher : IPatchMethod
{
    public static string PatchId => "darv_inventory_hover_unfocus_rotation";
    public static string Description => "Restore The Fool's ancient relic icon scale after leaving the combat relic bar";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NRelicInventoryHolder>("OnUnfocus"),
    ];

    public static void Postfix(NRelicInventoryHolder __instance)
    {
        try
        {
            var relic = __instance.Relic;
            if (relic == null || !NRelicMirrorPatcher.IsFoolAncient(relic.Model))
            {
                return;
            }
            __instance._hoverTween?.Kill();
            NRelicInventoryHoverPatcher.ApplyScale(relic, 1f);
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: inventory hover unfocus rotation failed: {e}");
        }
    }
}

/// <summary>同 NRelicInventoryHoverPatcher，处理 NRelicBasicHolder（顶栏/跑团历史等）。</summary>
public sealed class NRelicBasicHoverPatcher : IPatchMethod
{
    public static string PatchId => "darv_basic_hover_rotation";
    public static string Description => "Keep The Fool's ancient relic icons at 180 degrees while hovering basic relic holders";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NRelicBasicHolder>("OnFocus"),
    ];

    public static void Postfix(NRelicBasicHolder __instance)
    {
        try
        {
            var relic = __instance.Relic;
            if (relic == null || !NRelicMirrorPatcher.IsFoolAncient(relic.Model))
            {
                return;
            }
            __instance._hoverTween?.Kill();
            NRelicInventoryHoverPatcher.ApplyScale(relic, 1.25f);
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: basic hover focus rotation failed: {e}");
        }
    }
}

/// <summary>顶栏/跑团历史失焦：恢复带负号的 1 倍缩放。</summary>
public sealed class NRelicBasicUnfocusPatcher : IPatchMethod
{
    public static string PatchId => "darv_basic_hover_unfocus_rotation";
    public static string Description => "Restore The Fool's ancient relic icon scale after leaving a basic relic holder";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NRelicBasicHolder>("OnUnfocus"),
    ];

    public static void Postfix(NRelicBasicHolder __instance)
    {
        try
        {
            var relic = __instance.Relic;
            if (relic == null || !NRelicMirrorPatcher.IsFoolAncient(relic.Model))
            {
                return;
            }
            __instance._hoverTween?.Kill();
            NRelicInventoryHoverPatcher.ApplyScale(relic, 1f);
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: basic hover unfocus rotation failed: {e}");
        }
    }
}
