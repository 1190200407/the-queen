using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     岩壳：使一个敌人获得「壳」。目标破壳 3 次时，将被晕眩。消耗。
///     来源：琐事 ThingsRockSnail（爬岩蜗牛）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsRockShell : QueenThingsCardModel
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsRockShell()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「壳 / 破壳」机制还没有落地（既没有 ShellPower，也没有破壳计数与晕眩的公共指令），
        // 因此这里只保留目标选择与「消耗」。机制实现后应在此为 cardPlay.Target 施加 1 层壳，
        // 并在该目标的壳累计被打破 3 次时晕眩它。
        return Task.CompletedTask;
    }
}
