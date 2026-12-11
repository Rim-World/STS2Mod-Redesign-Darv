using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Random;
using DarvRelicPoolMod.Relics;

namespace DarvRelicPoolMod;

/// <summary>
/// 达弗新选项生成器（设计 v2.2，2026-08-25 用户改版）：
/// 选项1 = 星盘/潘多拉魔盒/黑星/召唤铃铛/空鸟笼 五选一（各 20%，金字塔占用时不出；
///         清空起始牌组时剔除潘多拉，其余四件各 25%）
/// 选项2 = 添水/灵体外质/贤者之石/天鹅绒颈圈/异蛇之眼 五选一（各 20%，金字塔占用时不出；
///         蛇眼开关关闭时剔除异蛇之眼）
/// 符文金字塔：选项1 先独立 20% 判定；未命中则选项2 再 20% 判定（不会同时出现；总概率 36%）
/// 选项3 = 尘封魔典 50% / 角色专属池 50%（池内均等）
///   （铁甲/静默/故障 2 件各 25%；储君/亡灵契约师/0.115.0 及以上愚者 = 三件先古遗物，
///     排除已持有稀有版的对应件；空池（三件稀有全持有）→ 100% 魔典；
///     魔典守卫（无先古卡）→ 100% 角色池）
/// 只处理已适配的原版职业且对应开关开启的情况；未知角色/关闭职业由补丁交还原版方法。
/// 主程序集不编译愚者分支；0.115.0 及以上由可选程序集注入。
/// </summary>
public static class DarvOptionPool
{
    // 槽位1：五选一
    private static readonly RelicModel[] Slot1Pool =
    {
        ModelDb.Relic<Astrolabe>(),
        ModelDb.Relic<PandorasBox>(),
        ModelDb.Relic<BlackStar>(),
        ModelDb.Relic<CallingBell>(),
        ModelDb.Relic<EmptyCage>(),
    };

    // 槽位2：五选一
    private static readonly RelicModel[] Slot2Pool =
    {
        ModelDb.Relic<Sozu>(),
        ModelDb.Relic<Ectoplasm>(),
        ModelDb.Relic<PhilosophersStone>(),
        ModelDb.Relic<VelvetChoker>(),
        ModelDb.Relic<SneckoEye>(),
    };

    /// <summary>
    /// 只有五个原版职业且对应开关开启时才允许自定义池。
    /// 未知角色/关闭职业必须由补丁返回 true，让游戏执行当前版本的原版 GenerateInitialOptions
    /// （0.115.0 的原版方法包含 AllowedOptions 过滤，不能再用旧逻辑副本代替）。
    /// </summary>
    public static bool ShouldUseCustomPool(Player owner)
    {
        if (!ModEntry.CustomBehaviorEnabled)
        {
            return false;
        }

        var entry = owner.Character.Id.Entry.ToUpperInvariant();
        return IsKnownCharacter(entry) && DarvSettings.Current.IsEnabledForCharacter(entry);
    }

    public static IReadOnlyList<EventOption> Generate(Darv darv, Player owner)
    {
        if (!ShouldUseCustomPool(owner))
        {
            throw new InvalidOperationException(
                "Custom Darv pool requested for an unknown or disabled character.");
        }

        var settings = DarvSettings.Current;
        var entry = owner.Character.Id.Entry.ToUpperInvariant();
        var rng = darv.Rng;

        // 只继承 RelicModel.IsAllowed；原版对添水/灵体外质/贤者之石/天鹅绒颈圈的幕数限制是有意不跟随。
        // 0.111.1 的 IsAllowed 恒为 true；0.115.0 的 IsAllowed 规则仍然生效。
        // 潘多拉魔盒的“清空起始牌组”限制单独处理，避免扩大幕数设计变更。
        var slot1Pool = AllowedPool(Slot1Pool, owner);
        var pandoraId = ModelDb.Relic<PandorasBox>().Id;
        DarvPoolGuards.RemovePandora(
            slot1Pool,
            relic => relic.Id == pandoraId,
            owner.RunState.Modifiers.Any(m => m.ClearsPlayerDeck));
        var slot2Pool = AllowedPool(BuildSlot2Pool(settings, entry), owner);
        if (slot1Pool.Count == 0 || slot2Pool.Count == 0)
        {
            throw new InvalidOperationException("No allowed relic remains in slot 1 or slot 2.");
        }

        // 符文金字塔（用户决策）：选项1 先独立 20% 判定；未命中则选项2 再 20% 判定（不会同时出现）。
        // 先保留原有的随机数消耗，再剔除被当前模式禁止的金字塔。
        var pyramid = ModelDb.Relic<RunicPyramid>();
        bool pyramidAllowed = IsAllowed(pyramid, owner);
        bool pyramidInSlot1 = rng.NextDouble() < 0.2;
        if (pyramidInSlot1 && !pyramidAllowed)
        {
            pyramidInSlot1 = false;
        }
        bool pyramidInSlot2 = !pyramidInSlot1 && rng.NextDouble() < 0.2;
        if (pyramidInSlot2 && !pyramidAllowed)
        {
            pyramidInSlot2 = false;
        }

        var options = new List<EventOption>(3)
        {
            MakeRelicOption(darv, pyramidInSlot1 ? pyramid : rng.NextItem(slot1Pool)),
            MakeRelicOption(darv, pyramidInSlot2 ? pyramid : rng.NextItem(slot2Pool)),
            MakeSlot3Option(darv, owner, settings, rng),
        };
        return options;
    }

    private static List<RelicModel> AllowedPool(IEnumerable<RelicModel> source, Player owner)
    {
        return source.Where(relic => IsAllowed(relic, owner)).ToList();
    }

    private static bool IsAllowed(RelicModel relic, Player owner)
    {
        return relic.IsAllowed(owner.RunState);
    }

    /// <summary>
    /// 槽位2 池：按角色"异蛇之眼出现开关"剔除 SneckoEye（默认全开=五选一各 20%）；
    /// 关闭后剩余四件等分（各 25%）。
    /// </summary>
    private static List<RelicModel> BuildSlot2Pool(DarvSettings settings, string characterEntry)
    {
        if (settings.IsSneckoEnabledForCharacter(characterEntry))
        {
            return [.. Slot2Pool];
        }
        var sneckoId = ModelDb.Relic<SneckoEye>().Id;
        return Slot2Pool.Where(r => r.Id != sneckoId).ToList();
    }

    private static bool IsKnownCharacter(string entry)
    {
        return entry is "IRONCLAD" or "SILENT" or "DEFECT" or "REGENT" or "NECROBINDER"
            || (entry == "FOOL" && FoolSupport.IsAvailable);
    }

    /// <summary>
    /// 魔典守卫：检测当前角色卡池是否含先古稀有度卡（与 DustyTome.SetupForPlayer 相同筛选）。
    /// 无卡时魔典不可用（否则选择后崩溃，官方原版同样存在此边界），调用方应将魔典概率并入符文金字塔。
    /// </summary>
    public static bool HasAncientCards(Player owner)
    {
        foreach (var card in owner.Character.CardPool.GetUnlockedCards(owner.UnlockState, owner.RunState.CardMultiplayerConstraint))
        {
            if (card.Rarity == CardRarity.Ancient && !ArchaicTooth.TranscendenceCards.Contains(card))
            {
                return true;
            }
        }
        return false;
    }

    private static EventOption MakeSlot3Option(Darv darv, Player owner, DarvSettings settings, Rng rng)
    {
        bool tomeAvailable = HasAncientCards(owner) && IsAllowed(ModelDb.Relic<DustyTome>(), owner);
        var characterPool = BuildCharacterPool(owner, settings);

        // 空池（储君/亡灵契约师三件稀有遗物全持有）：100% 魔典（用户决策）。
        // 魔典不可用且职业池为空（理论不发生：已适配角色均有先古卡）→ 抛异常，由补丁交还原版并记录 Warn。
        if (characterPool.Count == 0)
        {
            if (!tomeAvailable)
            {
                MegaCrit.Sts2.Core.Logging.Log.Warn($"{ModEntry.ModId}: empty character pool and no Ancient cards; delegating slot 3 to vanilla.");
                throw new InvalidOperationException("No allowed option remains for slot 3.");
            }
            return MakeDustyTomeOption(darv, owner);
        }

        // 正常掷数：50% 尘封魔典 / 50% 角色专属池（池内均等）
        double roll = rng.NextDouble() * 100;
        if (roll < 50)
        {
            // 魔典守卫：无先古卡时魔典概率并入角色池（用户决策兜底）
            if (!tomeAvailable)
            {
                MegaCrit.Sts2.Core.Logging.Log.Warn($"{ModEntry.ModId}: character has no Ancient cards; Dusty Tome disabled (slot 3 -> character pool).");
                return MakeRelicOption(darv, rng.NextItem(characterPool));
            }
            return MakeDustyTomeOption(darv, owner);
        }
        return MakeRelicOption(darv, rng.NextItem(characterPool));
    }

    /// <summary>
    /// 按当前角色构建选项3的专属遗物池（50% 分支内均等随机）。
    /// 储君/亡灵契约师：三件先古遗物，排除"已持有稀有版"的对应件；三件稀有全持有 → 空池（100% 魔典）。
    /// </summary>
    private static List<RelicModel> BuildCharacterPool(Player owner, DarvSettings settings)
    {
        var entry = owner.Character.Id.Entry.ToUpperInvariant();
        switch (entry)
        {
            case "IRONCLAD":
                return AllowedPool(settings.SwapMarkOfPainNuclearBattery
                    ? NewPool(ModelDb.Relic<RunicCube>(), ModelDb.Relic<NuclearBattery>())
                    : NewPool(ModelDb.Relic<RunicCube>(), ModelDb.Relic<MarkOfPain>()), owner);
            case "SILENT":
                return AllowedPool(NewPool(ModelDb.Relic<HoveringKite>(), ModelDb.Relic<WristBlade>()), owner);
            case "DEFECT":
                return AllowedPool(settings.SwapMarkOfPainNuclearBattery
                    ? NewPool(ModelDb.Relic<MarkOfPain>(), ModelDb.Relic<Inserter>())
                    : NewPool(ModelDb.Relic<NuclearBattery>(), ModelDb.Relic<Inserter>()), owner);
            case "REGENT":
            {
                var pool = new List<RelicModel>(3);
                if (!HasRelic(owner, ModelDb.Relic<LunarPastry>())) pool.Add(ModelDb.Relic<AncientLunarPastry>());
                if (!HasRelic(owner, ModelDb.Relic<MiniRegent>())) pool.Add(ModelDb.Relic<AncientMiniRegent>());
                if (!HasRelic(owner, ModelDb.Relic<OrangeDough>())) pool.Add(ModelDb.Relic<AncientOrangeDough>());
                return AllowedPool(pool, owner);
            }
            case "NECROBINDER":
            {
                var pool = new List<RelicModel>(3);
                if (!HasRelic(owner, ModelDb.Relic<Bookmark>())) pool.Add(ModelDb.Relic<AncientBookmark>());
                if (!HasRelic(owner, ModelDb.Relic<BigHat>())) pool.Add(ModelDb.Relic<AncientBigHat>());
                if (!HasRelic(owner, ModelDb.Relic<IvoryTile>())) pool.Add(ModelDb.Relic<AncientIvoryTile>());
                return AllowedPool(pool, owner);
            }
            case "FOOL":
            {
                if (!FoolSupport.IsAvailable || FoolSupport.Integration == null)
                {
                    return [];
                }
                var pool = new List<RelicModel>(3);
                FoolSupport.Integration.AddSlot3Relics(owner, pool);
                return AllowedPool(pool, owner);
            }
            default:
                return [];
        }
    }

    private static List<RelicModel> NewPool(params RelicModel[] relics) => [.. relics];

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

    private static EventOption MakeRelicOption(Darv darv, RelicModel? relic)
    {
        return RelicOptionCompat.Create(darv, relic!.ToMutable());
    }

    private static EventOption MakeDustyTomeOption(Darv darv, Player owner)
    {
        var tome = (DustyTome)ModelDb.Relic<DustyTome>().ToMutable();
        if (owner != null)
        {
            tome.SetupForPlayer(owner);
        }
        return RelicOptionCompat.Create(darv, tome);
    }
}
