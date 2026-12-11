using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using DarvRelicPoolMod.Relics;

namespace DarvRelicPoolMod.Fool;

/// <summary>
/// 愚者专属内容装配器。只有 0.115 及以上主程序集通过版本门与预检后加载本程序集时才会实例化。
/// 因此这里的官方愚者类型引用不会影响 111.1。
/// </summary>
public sealed class FoolIntegration : IFoolIntegration
{
    public void AddSlot3Relics(Player owner, List<RelicModel> pool)
    {
        if (!HasRelic(owner, ModelDb.Relic<ConductorsBaton>()))
        {
            pool.Add(ModelDb.Relic<AncientConductorsBaton>());
        }
        if (!HasRelic(owner, ModelDb.Relic<Fertilizer>()))
        {
            pool.Add(ModelDb.Relic<AncientFertilizer>());
        }
        if (!HasRelic(owner, ModelDb.Relic<Twine>()))
        {
            pool.Add(ModelDb.Relic<AncientTwine>());
        }
    }

    public void AddAllPossibleRelics(List<RelicModel> pool)
    {
        pool.Add(ModelDb.Relic<AncientConductorsBaton>());
        pool.Add(ModelDb.Relic<AncientFertilizer>());
        pool.Add(ModelDb.Relic<AncientTwine>());
    }

    private static bool HasRelic(Player owner, RelicModel relic)
    {
        foreach (var owned in owner.Relics)
        {
            if (owned.Id == relic.Id)
            {
                return true;
            }
        }
        return false;
    }
}
