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

/// <summary>
///     异彩裂变：召唤 10。学习意图 → 随机获得 2 张中型异彩史莱姆的怪物卡牌。聚合-异彩。消耗。
///     来源：琐事 ThingsChromaticSlimeLarge（异彩史莱姆·大）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsChromaticFission : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 10m;

    public QueenThingsChromaticFission()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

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
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    ];

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「随机获得 2 张中型异彩史莱姆的怪物卡牌」暂缺 API ——
        // AmalgamActionRegistry 只有指定卡名的 CreateGenerateCard<T>（以及写死两种候选的
        // AmalgamFabricateIntentAction），没有「从一组候选卡里随机取 N 张」的意图动作；
        // 补齐后在此返回该意图。
        //
        // TODO(mechanic): 「聚合-异彩」需要新的 AmalgamCompositeKey 取值（现有只有 Bowlbug / Kin /
        // Evolution），该枚举属于共享文件 Scripts/Minion/AmalgamCompositeKey.cs，本次未改动；
        // 补齐后在本类构造函数里设置 CompositeKey，并同步关键字文案。
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
    }
}
