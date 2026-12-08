using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>
///     岩壳固守：消逝。召唤 5。学习意图 → 将 1 张「岩帽冲撞」加入手牌。聚合-异彩。
///     来源：琐事 ThingsChromaticSlimeMediumAmber（琥金史莱姆·中）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsSTONESHELL : QueenThingsCardModel
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 5m;
    private const decimal generateCount = 1m;

    public QueenThingsSTONESHELL()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)];

    // 先召唤，再挂学习意图（和本体其它召唤牌一致）。
    protected override bool ShouldSummonBeforeLearnIntent => true;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromCard<QueenThingsGEOTACKLE>(),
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
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateGenerateCard<QueenThingsGEOTACKLE>(generateCount);
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
