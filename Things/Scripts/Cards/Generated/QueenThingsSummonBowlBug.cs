using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>召唤虫虫：召唤，学习「把随机 1 张虫虫牌加入手牌」的意图；聚合-虫虫。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsSummonBowlBug : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal summonAmount = 20m;

    private static readonly string[] BowlbugCardIds = ["Bite", "Buff", "Headbutt", "RollOut", "ToxicSpit"];

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    public QueenThingsSummonBowlBug()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
        CompositeKey = AmalgamCompositeKey.Bowlbug;
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        if (base.Owner.RunState is not { } runState)
        {
            return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
        }

        string? picked = runState.Rng.CombatCardSelection.NextItem(BowlbugCardIds);
        AmalgamActionModel? intent = picked switch
        {
            "Bite" => AmalgamActionRegistry.CreateGenerateCard<Bite>(1m),
            "Buff" => AmalgamActionRegistry.CreateGenerateCard<Buff>(1m),
            "Headbutt" => AmalgamActionRegistry.CreateGenerateCard<Headbutt>(1m),
            "RollOut" => AmalgamActionRegistry.CreateGenerateCard<RollOut>(1m),
            "ToxicSpit" => AmalgamActionRegistry.CreateGenerateCard<ToxicSpit>(1m),
            _ => null,
        };

        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
