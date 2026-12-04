#if STS2_FOOL
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DarvRelicPoolMod.Relics;

/// <summary>
/// 先古合股线（合股线 的先古版）：
/// 每当你让一支箭矢松脱时，获得 1 点费用和 5 点格挡。
/// 1 点费用走 EnergyVar + energyIcons()，避免把“1点费用”写成纯文本；
/// 5 点格挡走 BlockVar，与官方 Twine 使用同一种格挡命令。
/// </summary>
[RegisterRelic(typeof(DarvModRelicPool))]
public sealed class AncientTwine : RelicModel
{
    public override string IconBaseName => "twine";

    public override string PackedIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_twine_small.png";

    public override string PackedIconOutlinePath
    {
        get
        {
            var normal = "res://images/atlases/relic_outline_atlas.sprites/twine.tres";
            if (ResourceLoader.Exists(normal))
            {
                return normal;
            }
            var legacy = "res://images/atlases/relic_outline_atlas.sprites/twine_small_stroke.tres";
            if (ResourceLoader.Exists(legacy))
            {
                return legacy;
            }
            return "res://DarvRelicPoolMod/images/relics/ancient_twine_small.png";
        }
    }

    public override string BigIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_twine.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new EnergyVar(1),
        new BlockVar(5m, ValueProp.Unpowered),
    };

    public override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        base.ArrowHoverTip,
        HoverTipFactory.ForEnergy(this),
        HoverTipFactory.Static(StaticHoverTip.Block),
    };

    public override async Task AfterArrowDislodged(
        ImpaledPower power,
        ArrowSlot arrow,
        PlayerChoiceContext context,
        CardModel? source)
    {
        if (arrow.owner != Owner)
        {
            return;
        }

        Flash();
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
    }

    public override Task AfterObtained()
    {
        try
        {
            Owner.RelicGrabBag.Remove(ModelDb.Relic<Twine>());
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error(
                $"{ModEntry.ModId}: failed to remove Twine from grab bag: {e}");
        }
        return Task.CompletedTask;
    }
}
#endif
