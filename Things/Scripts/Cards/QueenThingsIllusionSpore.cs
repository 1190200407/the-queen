using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.CardPools;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

using TheQueen.Things.Powers;

namespace TheQueen.Things.Cards;

/// <summary>
///     幻象孢子：召唤 15。聚合体获得「芽孢爆发」。学习意图：在你的手牌中加入一张「馈赠」。
///     来源：琐事 THINGS_ORIGIN_FOGMOG（始源雾菇）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_ORIGIN_FOGMOG")]
public sealed class QueenThingsIllusionSpore : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 15m;
    private const decimal sporeBurstStacks = 1m;
    private const decimal giftCount = 1m;

    public QueenThingsIllusionSpore()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    // 先召唤，再上芽孢爆发，最后挂学习意图（和本体「酸液」的顺序一致）。
    protected override bool ShouldSummonBeforeLearnIntent => true;

    // 老卡设计一次强化到底，不提供升级。
    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromPower<AmalgamSporeBurstPower>(),
        HoverTipFactory.FromCard<QueenThingsGift>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    protected override async Task AfterSummonBeforeLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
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

        await PowerCmd.Apply<AmalgamSporeBurstPower>(
            choiceContext, amalgam, sporeBurstStacks, base.Owner.Creature, this);
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // 学习意图：聚合体下次行动时，往女王手里塞一张「馈赠」。
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateGenerateCard<QueenThingsGift>(giftCount);
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
