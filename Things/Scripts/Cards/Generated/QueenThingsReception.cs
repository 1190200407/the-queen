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
///     收音：召唤 5。聚合体获得收音（回合开始时记录你打出的前 2 张攻击牌或技能牌：
///     攻击牌则聚合体回合结束时额外攻击 1 次 6 点伤害，技能牌则额外格挡 1 次 5 点格挡）。
///     来源：琐事 THINGS_RADIO_JELLYFISH（收音水母）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_RADIO_JELLYFISH")]
public sealed class QueenThingsReception : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 5m;

    public QueenThingsReception()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override bool ShouldSummonBeforeLearnIntent => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [..base.AdditionalHoverTips];

    protected override Task AfterSummonBeforeLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「聚合体获得收音」缺少实现：工程内没有收音（Reception）power，
        // 也没有聚合体回合结束额外攻击/额外格挡的动作工厂（AmalgamActionRegistry 只有单次 offense/block），
        // 本批次不允许新建共享文件。召唤 5 已实装。
        return Task.CompletedTask;
    }
}
