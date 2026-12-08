using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     悲叹面：保留，召唤 20。被保留时，对所有敌人施加 5 层悲叹，并将此牌变化为缄默面。
///     来源：琐事 THINGS_HUMAN_FACE_TOWER_LAMENT（人面塔·悲叹）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_HUMAN_FACE_TOWER_LAMENT")]
public sealed class QueenThingsLamentVisage : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;
    private const decimal lamentStacks = 5m;

    public QueenThingsLamentVisage()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Retain];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromKeyword(CardKeyword.Retain),
        HoverTipFactory.Static(StaticHoverTip.Transform),
        HoverTipFactory.FromCard<QueenThingsBastionVisage>(),
    ];

    public override Task AfterFlush(
        PlayerChoiceContext choiceContext,
        Player player,
        IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        _ = choiceContext;
        _ = flushedCards;
        if (player != base.Owner || !retainedCards.Contains(this))
        {
            return Task.CompletedTask;
        }

        // TODO(mechanic): 「对所有敌人施加 5 层悲叹」缺少实现：工程里没有悲叹（Lament）power/关键词，
        // 也没有「每层使目标受到你和聚合体的伤害 +1」的伤害修正钩子，因此无法实装。
        _ = lamentStacks;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _ = choiceContext;
        if (player != base.Owner || base.Pile?.Type != PileType.Hand)
        {
            return;
        }

        // 被保留时：变为缄默面。
        await CardCmd.Transform(this, ModelDb.Card<QueenThingsBastionVisage>(), CardPreviewStyle.None);
    }
}
