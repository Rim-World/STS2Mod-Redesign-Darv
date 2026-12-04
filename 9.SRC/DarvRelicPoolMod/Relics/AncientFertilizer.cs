#if STS2_FOOL
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DarvRelicPoolMod.Relics;

/// <summary>
/// 先古肥料（肥料 的先古版）：
/// 每当你生成一张悲伤或喜悦时，获得 1 点力量、2 点格挡、3 点瞄准。
/// 使用官方 Fertilizer 的 AfterCardGeneratedForCombat 钩子；三个数值均走
/// PowerVar / BlockVar，描述里的数字与图标由游戏统一格式化。
/// 喜悦来自「喜悦之拳」「狂喜」等变化效果；CardCmd.Transform 也会调用同一生成钩子。
/// </summary>
[RegisterRelic(typeof(DarvModRelicPool))]
public sealed class AncientFertilizer : RelicModel
{
    private decimal _pendingBlock;

    public override string IconBaseName => "fertilizer";

    public override string PackedIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_fertilizer_small.png";

    public override string PackedIconOutlinePath
    {
        get
        {
            var normal = "res://images/atlases/relic_outline_atlas.sprites/fertilizer.tres";
            if (ResourceLoader.Exists(normal))
            {
                return normal;
            }
            var legacy = "res://images/atlases/relic_outline_atlas.sprites/fertilizer_small_stroke.tres";
            if (ResourceLoader.Exists(legacy))
            {
                return legacy;
            }
            return "res://DarvRelicPoolMod/images/relics/ancient_fertilizer_small.png";
        }
    }

    public override string BigIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_fertilizer.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<StrengthPower>(1m),
        new BlockVar(2m, ValueProp.Unpowered),
        new PowerVar<AimPower>(3m),
    };

    public override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<Sadness>(),
        HoverTipFactory.FromCard<Joy>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<AimPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block),
    };

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (creator != Owner || (card is not Sadness && card is not Joy))
        {
            return;
        }

        Flash();
        var context = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<StrengthPower>(
            context,
            Owner.Creature,
            DynamicVars.Strength.BaseValue,
            Owner.Creature,
            null);
        if (CombatManager.Instance.IsInProgress)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
        }
        else
        {
            // 生成可能发生在战斗正式 IsInProgress 之前；GainBlock 此时会返回 0。
            _pendingBlock += DynamicVars.Block.BaseValue;
        }

        await PowerCmd.Apply<AimPower>(
            context,
            Owner.Creature,
            DynamicVars["AimPower"].BaseValue,
            Owner.Creature,
            null);
    }

    public override async Task BeforeCombatStart()
    {
        if (_pendingBlock <= 0m)
        {
            return;
        }

        var block = _pendingBlock;
        _pendingBlock = 0m;
        await CreatureCmd.GainBlock(
            Owner.Creature,
            block,
            DynamicVars.Block.Props,
            null,
            fast: true);
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _pendingBlock = 0m;
        return Task.CompletedTask;
    }

    public override Task AfterObtained()
    {
        try
        {
            Owner.RelicGrabBag.Remove(ModelDb.Relic<Fertilizer>());
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error(
                $"{ModEntry.ModId}: failed to remove Fertilizer from grab bag: {e}");
        }
        return Task.CompletedTask;
    }
}
#endif
