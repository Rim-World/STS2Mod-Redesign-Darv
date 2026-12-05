using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Events;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 达弗事件选项图标变换：NEventOptionButton 使用普通 TextureRect，不经过 NRelicMirrorPatcher。
/// 旧六件小图水平镜像；愚者三件小图旋转 180°。变换来源统一为 AncientRelicIconTransform。
/// </summary>
public sealed class NEventOptionIconPatcher : IPatchMethod
{
    public static string PatchId => "darv_event_option_icon";
    public static string Description => "Apply the ancient relic icon transform in Darv event option buttons";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.OptionalMethod<NEventOptionButton>("_Ready"),
    ];

    public static void Postfix(NEventOptionButton __instance)
    {
        try
        {
            RelicModel? relic = __instance.Option?.Relic;
            if (relic == null || !AncientRelicIconTransform.IsAncient(relic))
            {
                return;
            }

            TextureRect? icon = __instance.GetNodeOrNull<TextureRect>("%RelicIcon");
            if (icon == null)
            {
                return;
            }

            var scale = AncientRelicIconTransform.ScaleFor(relic, 1f);
            Apply(icon, scale);
            if (icon.Size.X <= 0f || icon.Size.Y <= 0f)
            {
                var tree = __instance.GetTree();
                if (tree != null)
                {
                    var timer = tree.CreateTimer(0f);
                    timer.Timeout += () =>
                    {
                        if (GodotObject.IsInstanceValid(__instance) && GodotObject.IsInstanceValid(icon))
                        {
                            Apply(icon, scale);
                        }
                    };
                }
            }
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: event option icon transform failed: {e}");
        }
    }

    private static void Apply(TextureRect icon, Vector2 scale)
    {
        if (icon.Size.X <= 0f || icon.Size.Y <= 0f)
        {
            return;
        }
        icon.PivotOffset = icon.Size * 0.5f;
        icon.Scale = scale;
    }
}
