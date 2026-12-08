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

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     诡笑面：保留，召唤 20。此牌在手牌时你每次连续打出 2 张同类型牌，你和聚合体获得 2 点力量；
///     被保留时，将此牌变化为嗔怒面。
///     来源：琐事 THINGS_HUMAN_FACE_TOWER_MOCKERY（人面塔·诡笑）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_HUMAN_FACE_TOWER_MOCKERY")]
public sealed class QueenThingsMockeryVisage : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;
    private const decimal strengthPerPair = 2m;

    private CardType? _lastPlayedType;

    public QueenThingsMockeryVisage()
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
        HoverTipFactory.FromCard<QueenThingsWrathVisage>(),
    ];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 只在此牌被保留、留在手牌期间记录并结算。
        if (base.Pile?.Type != PileType.Hand)
        {
            _lastPlayedType = null;
            return;
        }

        CardModel played = cardPlay.Card;
        if (played.Owner != base.Owner || played.Type is not (CardType.Attack or CardType.Skill or CardType.Power))
        {
            _lastPlayedType = null;
            return;
        }

        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        if (_lastPlayedType != played.Type)
        {
            _lastPlayedType = played.Type;
            return;
        }

        // 连续两张同类型牌：你和聚合体各获得 2 点力量。
        _lastPlayedType = null;

        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, strengthPerPair, base.Owner.Creature, this);

        Creature? amalgam = FriendlyAmalgamCmd.GetExisting(combatState, base.Owner);
        if (amalgam is { IsAlive: true })
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, amalgam, strengthPerPair, base.Owner.Creature, this);
        }
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _ = choiceContext;
        if (player != base.Owner || base.Pile?.Type != PileType.Hand)
        {
            return;
        }

        // 被保留时：变为嗔怒面。
        await CardCmd.Transform(this, ModelDb.Card<QueenThingsWrathVisage>(), CardPreviewStyle.None);
    }
}
