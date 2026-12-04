using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Events;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 达弗事件选项图标旋转：NEventOptionButton 使用普通 TextureRect，不经过 NRelicMirrorPatcher。
/// 只处理愚者三件先古遗物；小图标/轮廓来自官方原始方向，在此旋转 180°。
/// </summary>
public sealed class NEventOptionIconPatcher : IPatchMethod
{
    public static string PatchId => "darv_event_option_icon";
    public static string Description => "Rotate The Fool's ancient relic icons in Darv event option buttons by 180 degrees";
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
            if (relic == null || !NRelicMirrorPatcher.IsFoolAncient(relic))
            {
                return;
            }

            TextureRect? icon = __instance.GetNodeOrNull<TextureRect>("%RelicIcon");
            if (icon == null)
            {
                return;
            }

            Apply(icon);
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
                            Apply(icon);
                        }
                    };
                }
            }
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: event option icon rotation failed: {e}");
        }
    }

    private static void Apply(TextureRect icon)
    {
        if (icon.Size.X <= 0f || icon.Size.Y <= 0f)
        {
            return;
        }
        icon.PivotOffset = icon.Size * 0.5f;
        icon.Scale = new Vector2(-1f, -1f);
    }
}
