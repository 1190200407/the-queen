using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Afflictions;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>虚化：虚无；获得无实体，并塞 1 张带虚无＋消耗的呼唤进弃牌堆；打出后自身魂缚。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsIntangible : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal intangibleStacks = 2m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<IntangiblePower>(intangibleStacks),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromPower<IntangiblePower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    public QueenThingsIntangible()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = cardPlay;

        // 魂缚：打出后自身被侵蚀。
        await CardCmd.Afflict<Bound>(this, 1m);

        decimal stacks = base.DynamicVars.Power<IntangiblePower>().BaseValue;
        await PowerCmd.Apply<IntangiblePower>(choiceContext, base.Owner.Creature, stacks, base.Owner.Creature, this);

        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        MegaCrit.Sts2.Core.Models.Cards.Beckon beckon =
            combatState.CreateCard<MegaCrit.Sts2.Core.Models.Cards.Beckon>(base.Owner);
        beckon.AddKeyword(CardKeyword.Ethereal);
        beckon.AddKeyword(CardKeyword.Exhaust);
        await CardPileCmd.AddGeneratedCardToCombat(beckon, PileType.Discard, base.Owner);
    }
}
