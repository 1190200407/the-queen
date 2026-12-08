using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>
///     酸液飞滴：消逝。学习意图 → 造成 5 点伤害，给予 1 层虚弱。聚合-异彩。
///     来源：琐事 ThingsChromaticSlimeSmallAzure（苍碧史莱姆·小）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsACIDDROP : QueenThingsCardModel
{
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal intentDamage = 5m;
    private const decimal intentWeak = 1m;

    public QueenThingsACIDDROP()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)];

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new AmalgamLearnIntentDamageVar(intentDamage, ValueProp.Move),
        new AmalgamLearnIntentWeakVar(intentWeak),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<WeakPower>(),
        ModKeywordRegistry.CreateHoverTip(QueenKeyword.Fade),
    ];

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「聚合-异彩」需要新的 AmalgamCompositeKey 取值（现有只有 Bowlbug / Kin /
        // Evolution），该枚举属于共享文件 Scripts/Minion/AmalgamCompositeKey.cs，本次未改动；
        // 补齐后在本类构造函数里设置 CompositeKey，并同步关键字文案。
        decimal damage = AmalgamLearnIntentDamageVar.GetEffectiveFlatForOffenseIntent(this, "LearnIntentDamage");
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateAttackAndWeak(damage, intentWeak);
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
