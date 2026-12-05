using Godot;
using MegaCrit.Sts2.Core.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 先古遗物图标方向的唯一判定与缩放来源。
/// 旧六件使用官方小图/轮廓并水平镜像 (-1, 1)；
/// 愚者三件使用官方小图/轮廓并旋转 180°，即 (-1, -1)。
/// 大图素材均为预先镜像或预旋转，调用方必须先判断 Large 并跳过渲染层缩放。
/// </summary>
internal static class AncientRelicIconTransform
{
    internal const string AncientPrefix = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_";

    private static readonly string[] FoolAncientIds =
    [
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_FERTILIZER",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE",
    ];

    internal static bool IsAncient(RelicModel model) =>
        model.Id.Entry.StartsWith(AncientPrefix, System.StringComparison.Ordinal);

    internal static bool IsFoolAncient(RelicModel model) =>
        System.Array.IndexOf(FoolAncientIds, model.Id.Entry) >= 0;

    /// <summary>返回目标缩放；旧六件保留 Y 方向正号，愚者三件 X/Y 同时取负。</summary>
    internal static Vector2 ScaleFor(RelicModel model, float factor) =>
        IsFoolAncient(model)
            ? new Vector2(-factor, -factor)
            : new Vector2(-factor, factor);
}
