using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     震甲重砸：学习意图 → 造成等同于你当前格挡数的伤害。消耗。
///     来源：琐事 ThingsScalePeeler（刮甲石蚓）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsPlatedSlam : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsPlatedSlam()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override int MaxUpgradeLevel => 0;

    // 伤害值取决于出牌瞬间的格挡，卡面不写死数字，所以不声明 LearnIntentDamage。
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        decimal damage = base.Owner.Creature.Block;
        if (damage <= 0m)
        {
            return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
        }

        AmalgamActionModel? intent = AmalgamActionRegistry.CreateOffense(damage);
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
