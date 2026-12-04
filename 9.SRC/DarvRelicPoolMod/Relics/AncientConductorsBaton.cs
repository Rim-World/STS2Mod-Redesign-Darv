#if STS2_FOOL
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DarvRelicPoolMod.Relics;

/// <summary>
/// 先古指挥棒（指挥棒 的先古版）：
/// 一回合内获得至少两种旋律后，直到下个回合开始前，受到的攻击伤害减少 35%。
/// 参照官方 ConductorsBaton：同回合只触发一次，官方能力只减少 powered attack 伤害；
/// 本遗物不新增可见能力，直接挂在遗物的伤害修正钩子上。
/// 图标：小图/轮廓走官方帧并在渲染层旋转 180°；大图素材已预旋转，Large 节点跳过渲染层。
/// </summary>
[RegisterRelic(typeof(DarvModRelicPool))]
public sealed class AncientConductorsBaton : RelicModel
{
    private bool _triggeredThisTurn;
    private bool _damageReductionActive;

    public override string IconBaseName => "conductors_baton";

    public override string PackedIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_conductors_baton_small.png";

    // 0.113.1 叫 *_small_stroke.tres，0.114 改名为无后缀帧；两版均优先使用官方轮廓。
    public override string PackedIconOutlinePath
    {
        get
        {
            var normal = "res://images/atlases/relic_outline_atlas.sprites/conductors_baton.tres";
            if (ResourceLoader.Exists(normal))
            {
                return normal;
            }
            var legacy = "res://images/atlases/relic_outline_atlas.sprites/conductors_baton_small_stroke.tres";
            if (ResourceLoader.Exists(legacy))
            {
                return legacy;
            }
            return "res://DarvRelicPoolMod/images/relics/ancient_conductors_baton_small.png";
        }
    }

    public override string BigIconPath =>
        "res://DarvRelicPoolMod/images/relics/ancient_conductors_baton.png";

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.WahMelody),
        HoverTipFactory.Static(StaticHoverTip.ChoMelody),
        HoverTipFactory.Static(StaticHoverTip.KiMelody),
    };

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner
            && CombatManager.Instance.IsInProgress
            && !_triggeredThisTurn
            && MelodyCmd.MelodiesThisTurn(Owner) >= 2)
        {
            _triggeredThisTurn = true;
            _damageReductionActive = true;
            Flash();
        }
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            _triggeredThisTurn = false;
            _damageReductionActive = false;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _triggeredThisTurn = false;
        _damageReductionActive = false;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (!_damageReductionActive || target != Owner.Creature || !props.IsPoweredAttack())
        {
            return 1m;
        }
        return 0.65m;
    }

    public override Task AfterObtained()
    {
        try
        {
            Owner.RelicGrabBag.Remove(ModelDb.Relic<ConductorsBaton>());
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error(
                $"{ModEntry.ModId}: failed to remove ConductorsBaton from grab bag: {e}");
        }
        return Task.CompletedTask;
    }
}
#endif
