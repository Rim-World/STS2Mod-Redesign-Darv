using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Relics;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 先古遗物图标渲染层翻转：
/// 六件旧先古遗物通过 override IconBaseName 复用官方图集帧，图标方向为"官方原版"；
/// 本 patch 在渲染层做水平镜像，恢复"左右翻转"视觉。
/// 0.114 新增的愚者三件先古遗物按用户要求**旋转 180°**（同时翻转 X/Y）：
/// 小图/轮廓素材保持官方原始方向，由本 patch 旋转；大图素材已预旋转，
/// Large NRelic 直接使用预旋转素材并跳过本 patch，避免二次旋转。
/// 翻转范围：NRelic 下所有 TextureRect 子节点（Icon、Outline 光效层、背景层），
/// 覆盖 NRelic 场合（图鉴、战斗遗物栏、检视/宝箱等）；达弗事件按钮使用普通 TextureRect，
/// 由 NEventOptionIconPatcher 单独处理。仅对本 mod 的先古遗物生效。
/// Large 的 BigIcon 由预旋转素材负责，本 patch 只处理 Small；非 NRelic 的 BigIcon 展示同样使用预旋转素材。
/// 尺寸未就绪（任一子节点 Size 为 0）时用 Tree timer 延迟一帧重跑（布局完成后 Size 才确定）。
/// 注意：不翻转 NRelic 自身 Scale——图鉴条目 hover 动画会覆盖 NRelic.Scale（1.25），
/// 子节点翻转不受其影响。
/// 0.113 起 NRelic._Ready 可能早于 Model 赋值，Model getter 会抛 InvalidOperationException。
/// 双入口：Reload 覆盖 Model setter 的晚赋值；_Ready 保留原始“节点就绪后”的最终时序。
/// 两个入口都先安全判空，重复应用幂等。
/// </summary>
public sealed class NRelicMirrorPatcher : IPatchMethod
{
    private const string AncientPrefix = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_";

    internal static readonly string[] FoolAncientIds =
    [
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_FERTILIZER",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE",
    ];

    public static string PatchId => "darv_nrelic_mirror";
    internal static bool IsFoolAncient(RelicModel model)
    {
        return System.Array.IndexOf(FoolAncientIds, model.Id.Entry) >= 0;
    }

    public static string Description => "Mirror old ancient Darv relic icons horizontally and rotate The Fool's ancient relic icons 180 degrees at render level";
    public static bool IsCritical => false;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Method<NRelic>("_Ready"),
        PatchTarget.Method<NRelic>("Reload"),
    ];

    public static void Postfix(NRelic __instance)
    {
        try
        {
            RelicModel? model = TryGetModel(__instance);
            if (model == null ||
                !model.Id.Entry.StartsWith(AncientPrefix, System.StringComparison.Ordinal))
            {
                return;
            }

            bool isFoolAncient = IsFoolAncient(model);
            // 愚者三件的 BigIcon 素材已预旋转；Large 节点直接使用该素材，不能再旋转一次。
            if (isFoolAncient && IsLargeIcon(__instance))
            {
                // Model setter 可能早于 _iconSize=Large 执行，先前对小图的旋转需要撤销。
                if (ApplyTransformToTextureRects(__instance, Vector2.One))
                {
                    ScheduleTransform(__instance, Vector2.One);
                }
                return;
            }
            var scale = isFoolAncient
                ? new Vector2(-1f, -1f)
                : new Vector2(-1f, 1f);
            if (ApplyTransformToTextureRects(__instance, scale))
            {
                ScheduleTransform(__instance, scale);
            }
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: NRelic mirror patch failed: {e}");
        }
    }

    /// <summary>
    /// 0.113 的 Model getter 在未赋值时抛 InvalidOperationException；Reload 在 _Ready 中可能先于 Model 赋值执行。
    /// 返回 null 表示模型尚未就绪，本次跳过；后续 Model setter 会再次触发 Reload。
    /// </summary>
    private static RelicModel? TryGetModel(NRelic nRelic)
    {
        try
        {
            return nRelic.Model;
        }
        catch (System.InvalidOperationException)
        {
            return null;
        }
    }

    private static readonly System.Reflection.FieldInfo? IconSizeField = typeof(NRelic).GetField(
        "_iconSize",
        System.Reflection.BindingFlags.Instance
        | System.Reflection.BindingFlags.NonPublic
        | System.Reflection.BindingFlags.Public);

    /// <summary>读取 NRelic 的图标尺寸；Large 使用已预旋转的 BigIcon 素材，避免二次旋转。</summary>
    private static bool IsLargeIcon(NRelic nRelic)
    {
        if (IconSizeField?.GetValue(nRelic) is NRelic.IconSize size)
        {
            return size == NRelic.IconSize.Large;
        }

        // 字段改名时的稳定回退：Large 的 Icon.Texture 就是 BigIcon。
        try
        {
            return nRelic.Icon?.Texture != null && nRelic.Icon.Texture == nRelic.Model.BigIcon;
        }
        catch (System.InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>布局未就绪时延迟一帧重跑；尺寸就绪后设置中心 pivot 与目标缩放。</summary>
    private static void ScheduleTransform(NRelic nRelic, Vector2 scale)
    {
        var tree = nRelic.GetTree();
        if (tree == null)
        {
            return;
        }
        var timer = tree.CreateTimer(0f);
        timer.Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(nRelic))
            {
                ApplyTransformToTextureRects(nRelic, scale);
            }
        };
    }

    /// <summary>对 NRelic 下所有 TextureRect 子节点应用指定缩放；返回是否有节点因尺寸未就绪而跳过。</summary>
    private static bool ApplyTransformToTextureRects(NRelic nRelic, Vector2 scale)
    {
        bool skipped = false;
        foreach (var child in nRelic.GetChildren())
        {
            if (child is TextureRect texture)
            {
                if (ApplyTransform(texture, scale))
                {
                    skipped = true;
                }
            }
        }
        return skipped;
    }

    /// <summary>对单个 TextureRect 应用缩放；尺寸未就绪时返回 true（调用方延迟重试）。</summary>
    private static bool ApplyTransform(TextureRect texture, Vector2 scale)
    {
        if (!GodotObject.IsInstanceValid(texture))
        {
            return false;
        }
        if (texture.Size.X <= 0f || texture.Size.Y <= 0f)
        {
            return true;
        }
        texture.PivotOffset = texture.Size * 0.5f;
        texture.Scale = scale;
        return false;
    }
}
