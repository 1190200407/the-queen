using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     嗔怒面：保留，召唤 20。被保留时，此牌在手牌时你每次攻击造成未被格挡的伤害，你和聚合体获得 1 点力量；
///     被保留时，将此牌变化为悲叹面。
///     来源：琐事 THINGS_HUMAN_FACE_TOWER_WRATH（人面塔·嗔怒）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_HUMAN_FACE_TOWER_WRATH")]
public sealed class QueenThingsWrathVisage : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;
    private const decimal strengthPerHit = 1m;

    public QueenThingsWrathVisage()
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
        HoverTipFactory.FromCard<QueenThingsLamentVisage>(),
    ];

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel cardSource)
    {
        _ = props;
        _ = target;

        // 只在此牌被保留、留在手牌期间生效。
        if (base.Pile?.Type != PileType.Hand || dealer != base.Owner.Creature)
        {
            return;
        }

        if (result.UnblockedDamage <= 0 || cardSource is not { Type: CardType.Attack } || cardSource.Owner != base.Owner)
        {
            return;
        }

        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, strengthPerHit, base.Owner.Creature, this);

        Creature? amalgam = FriendlyAmalgamCmd.GetExisting(combatState, base.Owner);
        if (amalgam is { IsAlive: true })
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, amalgam, strengthPerHit, base.Owner.Creature, this);
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _ = choiceContext;
        if (player != base.Owner || base.Pile?.Type != PileType.Hand)
        {
            return;
        }

        // 被保留时：变为悲叹面。
        await CardCmd.Transform(this, ModelDb.Card<QueenThingsLamentVisage>(), CardPreviewStyle.None);
    }
}
