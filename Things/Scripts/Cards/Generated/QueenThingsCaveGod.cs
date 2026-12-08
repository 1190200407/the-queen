using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>活体巨岩：召唤，把探掌窃牌与凌空暴扣加入手牌，并获得魂灯。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsCaveGod : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal summonAmount = 20m;
    private const decimal soulLampAmount = 2m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
        new IntVar("SoulLampOnPlay", soulLampAmount),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromPower<SoulLampPower>(),
    ];

    public QueenThingsCaveGod()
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

        await FriendlyAmalgamCmd.Summon(choiceContext, base.Owner, base.DynamicVars.Summon.BaseValue, this);

        // 探掌窃牌
        await QueenCardCmd.CreateInHand<HandOfSeizure>(base.Owner, combatState);
        // 凌空暴扣：与 spec 索引 10 的 QueenThingsSkySlam 同一批次实现。
        await QueenCardCmd.CreateInHand<QueenThingsSkySlam>(base.Owner, combatState);

        int soulLamp = base.DynamicVars["SoulLampOnPlay"].IntValue;
        if (soulLamp > 0)
        {
            await QueenCardCmd.AddSoulLamp(choiceContext, base.Owner, soulLamp);
        }
    }
}
