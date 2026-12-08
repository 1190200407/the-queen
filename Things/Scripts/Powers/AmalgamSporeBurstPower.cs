using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using TheQueen.Things.Cards;

namespace TheQueen.Things.Powers;

/// <summary>
///     芽孢爆发（聚合体独立实现，故用 Amalgam 前缀；不是琐事原版同名能力）：
///     携带者受到未被格挡的伤害时，往女王手牌里加入一张「馈赠」。
/// </summary>
public sealed class AmalgamSporeBurstPower : QueenThingsPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        _ = choiceContext;
        _ = props;
        _ = dealer;
        _ = cardSource;

        if (target != base.Owner || result.UnblockedDamage <= 0m)
        {
            return;
        }

        if (base.Owner.CombatState is not { } combatState
            || base.Owner.PetOwner is not { } queen
            || !queen.Creature.IsAlive)
        {
            return;
        }

        await QueenCardCmd.CreateInHand<QueenThingsGift>(queen, combatState, false);
    }
}
