using MegaCrit.Sts2.Core.Nodes.Relics;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 获得遗物动画收尾时恢复古代组图标方向。
/// 官方 PlayNewlyAcquiredAnimation 的 startLocation 分支会把 Icon.Scale tween 到 Vector2.One；
/// 动画结束时两条分支都会调用 DoFlash。这里在 DoFlash 返回后重新应用带符号缩放，
/// 不修改官方 tween 的时长、位置、透明度或缩放幅度。
/// Outline 是 Icon 的子节点，会继承 Icon.Scale，不再单独缩放。
/// </summary>
public sealed class NRelicAcquiredPatcher : IPatchMethod
{
    public static string PatchId => "darv_nrelic_acquired_rotation";
    public static string Description => "Restore ancient relic icon orientation after the newly acquired animation";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NRelicInventoryHolder>("DoFlash"),
    ];

    public static void Postfix(NRelicInventoryHolder __instance)
    {
        try
        {
            var relic = __instance.Relic;
            if (relic == null || !AncientRelicIconTransform.IsAncient(relic.Model))
            {
                return;
            }
            // DoFlash 也会被普通遗物闪光触发；只在获得动画把缩放归一到 One 的收尾点恢复，
            // 避免把 hover 中的 1.25 或失焦 tween 的中间值误当成动画终点。
            if (relic.Icon == null || relic.Icon.Scale != Godot.Vector2.One)
            {
                return;
            }
            NRelicInventoryHoverPatcher.ApplyScale(relic, 1f);
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error(
                $"{ModEntry.ModId}: newly acquired relic rotation restore failed: {e}");
        }
    }
}
