using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;

namespace DarvRelicPoolMod;

/// <summary>
/// 旧版原版逻辑回退实现（1.0.5 起不再调用）。
/// 1.0.5 将未知角色和关闭职业直接交还原版 GenerateInitialOptions，
/// 以继承 113/114 的 AllowedOptions 过滤与未来修正；本类保留用于历史审计，禁止重新接入主路径。
/// </summary>
public static class VanillaFallbackPool
{
    public static IReadOnlyList<EventOption> Generate(Darv darv, Player owner)
    {
        var rng = darv.Rng;
        var source = new List<EventOption>();
        foreach (var relicSet in Darv._validRelicSets)
        {
            if (relicSet.filter(owner))
            {
                source.Add(RelicOptionCompat.Create(darv, rng.NextItem(relicSet.relics).ToMutable()));
            }
        }

        source.UnstableShuffle(rng);

        // 魔典守卫：角色无先古卡时魔典分支降级为 3 候选（防崩溃，官方原版同样存在此边界）
        if (rng.NextBool() && DarvOptionPool.HasAncientCards(owner))
        {
            var list = source.Take(2).ToList();
            var tome = (DustyTome)ModelDb.Relic<DustyTome>().ToMutable();
            if (owner != null)
            {
                tome.SetupForPlayer(owner);
            }
            list.Add(RelicOptionCompat.Create(darv, tome));
            return list;
        }

        return source.Take(3).ToList();
    }
}
