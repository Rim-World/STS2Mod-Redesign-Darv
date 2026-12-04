using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace DarvRelicPoolMod.Relics;

/// <summary>
/// 先古迷你储君（迷你储君 的先古版）：你每回合第一次获得辉星、和每回合第一次消耗辉星时，
/// 各获得 1 点力量、2 点活力、3 点格挡（一回合最多两次）。
/// 参考官方 MiniRegent（仅消耗辉星 +1 力/每回合一次），增加"获得辉星"通道（AfterStarsGained）。
/// </summary>
[RegisterRelic(typeof(DarvModRelicPool))]
public sealed class AncientMiniRegent : RelicModel
{
    private bool _strengthFromSpentUsedThisTurn;
    private bool _strengthFromGainedUsedThisTurn;
    private decimal _pendingBlock;
    public override string IconBaseName => "mini_regent";
    
    public override string BigIconPath => "res://DarvRelicPoolMod/images/relics/ancient_mini_regent.png";
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<StrengthPower>(1m),
        new PowerVar<VigorPower>(2m),
        new BlockVar(3m, ValueProp.Unpowered),
    };

    public override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<VigorPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block),
    };

    public override async Task AfterStarsSpent(int amount, Player spender)
    {
        if (spender == Owner && !_strengthFromSpentUsedThisTurn)
        {
            _strengthFromSpentUsedThisTurn = true;
            Flash();
            await GrantRewards();
        }
    }

    public override async Task AfterStarsGained(int amount, Player gainer)
    {
        if (gainer == Owner && !_strengthFromGainedUsedThisTurn)
        {
            _strengthFromGainedUsedThisTurn = true;
            Flash();
            await GrantRewards();
        }
    }

    private async Task GrantRewards()
    {
        var context = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<StrengthPower>(
            context,
            Owner.Creature,
            DynamicVars.Strength.BaseValue,
            Owner.Creature,
            null);
        await PowerCmd.Apply<VigorPower>(
            context,
            Owner.Creature,
            DynamicVars["VigorPower"].BaseValue,
            Owner.Creature,
            null);

        // 初始遗物 DivineRight 在 AfterRoomEntered 给辉星；此时战斗尚未 IsInProgress，
        // CreatureCmd.GainBlock 会直接返回 0。先攒到 BeforeCombatStart，再真正加格挡。
        if (CombatManager.Instance.IsInProgress)
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, null);
        }
        else
        {
            _pendingBlock += DynamicVars.Block.BaseValue;
        }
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

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature))
        {
            _strengthFromSpentUsedThisTurn = false;
            _strengthFromGainedUsedThisTurn = false;
        }
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _strengthFromSpentUsedThisTurn = false;
        _strengthFromGainedUsedThisTurn = false;
        _pendingBlock = 0m;
        return Task.CompletedTask;
    }

    public override Task AfterObtained()
    {
        try
        {
            Owner.RelicGrabBag.Remove(ModelDb.Relic<MiniRegent>());
        }
        catch (System.Exception e)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"{ModEntry.ModId}: failed to remove MiniRegent from grab bag: {e}");
        }
        return Task.CompletedTask;
    }
}
