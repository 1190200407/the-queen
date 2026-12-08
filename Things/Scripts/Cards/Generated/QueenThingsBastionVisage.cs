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
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     缄默面：保留，召唤 20。此牌进入手牌时获得 10 点格挡；被保留时，将此牌变化为诡笑面。
///     来源：琐事 THINGS_HUMAN_FACE_TOWER_BASTION（人面塔·缄默）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_HUMAN_FACE_TOWER_BASTION")]
public sealed class QueenThingsBastionVisage : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;
    private const decimal blockOnEnterHand = 10m;

    public QueenThingsBastionVisage()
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
        HoverTipFactory.FromCard<QueenThingsMockeryVisage>(),
    ];

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel clonedBy)
    {
        _ = clonedBy;
        if (card != this || oldPileType == PileType.Hand || base.Pile?.Type != PileType.Hand)
        {
            return;
        }

        if (base.Owner?.Creature is not { } owner)
        {
            return;
        }

        await CreatureCmd.GainBlock(owner, blockOnEnterHand, ValueProp.Unpowered, null);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _ = choiceContext;
        if (player != base.Owner || base.Pile?.Type != PileType.Hand)
        {
            return;
        }

        // 被保留时：变为诡笑面。
        await CardCmd.Transform(this, ModelDb.Card<QueenThingsMockeryVisage>(), CardPreviewStyle.None);
    }
}
