using System.Linq;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Events;
using STS2RitsuLib.Patching.Models;

namespace DarvRelicPoolMod.Patches;

/// <summary>
/// 达弗 AllPossibleOptions 替换：图鉴"先古 → 达弗"子分类、控制台补全等依赖该枚举。
/// 需与选项生成保持一致（槽位1+槽位2+符文金字塔+尘封魔典+6 件塔1遗物+储君/亡灵 6 件先古遗物；0.114.0 再加愚者 3 件，共 24/27 件）。
/// </summary>
public sealed class DarvAllPossibleOptionsPatcher : IPatchMethod
{
    public static string PatchId => "darv_relic_pool_all_possible";
    public static string Description => "Replace Darv.AllPossibleOptions with the full custom pool";
    public static bool IsCritical => true;

    public static ModPatchTarget[] GetTargets() =>
    [
        PatchTarget.Getter<Darv>(nameof(Darv.AllPossibleOptions)),
    ];

    public static bool Prefix(Darv __instance, ref IEnumerable<EventOption> __result)
    {
        if (!ModEntry.CustomBehaviorEnabled)
        {
            return true;
        }

        try
        {
            // Build 是迭代器；必须在此处物化，异常才能被本 Prefix 的 catch 捕获并回退原版。
            __result = DarvAllPossibleOptions.Build(__instance).ToList();
            return false;
        }
        catch (Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: AllPossibleOptions failed, falling back to vanilla: {e}");
            return true;
        }
    }
}
