using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>消化：召唤，聚合体获得「消化」，并学习「生成噬尸蛞蝓尸体」的意图。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsGravetideDigestion : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal summonAmount = 15m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    public QueenThingsGravetideDigestion()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「聚合体获得消化」缺少 API——不存在消化 power（AmalgamDigestionPower 之类的
        // 聚合体 power 均未定义），回合结束吞噬尸体回血＋得力量的效果无处挂载。
        // TODO(mechanic): 「在敌方位置生成1个噬尸蛞蝓尸体（场上最多3个）」缺少 API——没有把尸体作为
        // 敌方站位单位加入战斗的命令（FriendlyAmalgamCmd 只处理玩家侧聚合体，也无尸体数量上限查询）。
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
    }
}
