using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Events;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 达弗选项生成替换：Prefix 拦截 Darv.GenerateInitialOptions（两版本签名一致）。
/// </summary>
public sealed class DarvOptionsPatcher : IPatchMethod
{
    public static string PatchId => "darv_relic_pool_generate";
    public static string Description => "Replace Darv.GenerateInitialOptions with the custom three-slot pool";
    public static bool IsCritical => true;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Method<Darv>("GenerateInitialOptions"),
    ];

    public static bool Prefix(Darv __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            if (__instance.Owner == null)
            {
                return true; // 无 Owner 时不干预（理论不发生）
            }
            // 未知角色、mod 角色、关闭职业：交还原版方法。
            // 113/114 的原版 GenerateInitialOptions 内部会执行 AllowedOptions；
            // 旧实现复制回退逻辑会绕过这层过滤，也会错过未来版本的修正。
            if (!DarvOptionPool.ShouldUseCustomPool(__instance.Owner))
            {
                return true;
            }
            __result = DarvOptionPool.Generate(__instance, __instance.Owner);
            return false;
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: DarvOptionPool failed, falling back to vanilla: {e}");
            return true;
        }
    }
}
