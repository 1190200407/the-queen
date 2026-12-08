using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>腐化之遗：召唤，聚合体获得硬化外壳；若已有硬化外壳则把层数减半。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsTheLegacy : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal summonAmount = 15m;
    private const decimal shellStacks = 15m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
        new PowerVar<AmalgamHardenedShellPower>(shellStacks),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromPower<AmalgamHardenedShellPower>(),
    ];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    public QueenThingsTheLegacy()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task AfterSummonBeforeLearnIntentsAsync(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = cardPlay;
        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        Creature? amalgam = FriendlyAmalgamCmd.GetExisting(combatState, base.Owner);
        if (amalgam is not { IsAlive: true })
        {
            return;
        }

        decimal stacks = base.DynamicVars.Power<AmalgamHardenedShellPower>().BaseValue;
        decimal stacksBefore = amalgam.GetPower<AmalgamHardenedShellPower>()?.Amount ?? 0m;

        await PowerCmd.Apply<AmalgamHardenedShellPower>(choiceContext, amalgam, stacks, base.Owner.Creature, this);

        // 若聚合体原本已经有硬化外壳，则把（叠加后的）层数减半。
        if (stacksBefore <= 0m || amalgam.GetPower<AmalgamHardenedShellPower>() is not { } shell)
        {
            return;
        }

        decimal total = shell.Amount;
        decimal halved = decimal.Floor(total / 2m);
        decimal delta = halved - total;
        if (delta != 0m)
        {
            await PowerCmd.ModifyAmount(choiceContext, shell, delta, amalgam, this);
        }
    }
}
