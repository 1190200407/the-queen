using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>鱼子爆发：把 6 张虚化加入手牌，并获得 3 点魂灯。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsRoeBurst : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal intangibleCardCount = 6m;
    private const decimal soulLampAmount = 3m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new IntVar("IntangibleCardCount", intangibleCardCount),
        new IntVar("SoulLampOnPlay", soulLampAmount),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromPower<SoulLampPower>(),
    ];

    public QueenThingsRoeBurst()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = cardPlay;
        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        decimal count = base.DynamicVars["IntangibleCardCount"].BaseValue;
        for (int i = 0; i < count; i++)
        {
            await QueenCardCmd.CreateInHand<QueenThingsIntangible>(base.Owner, combatState);
        }

        int soulLamp = base.DynamicVars["SoulLampOnPlay"].IntValue;
        if (soulLamp > 0)
        {
            await QueenCardCmd.AddSoulLamp(choiceContext, base.Owner, soulLamp);
        }
    }
}
