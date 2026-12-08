using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     试炼：召唤 20。选择本回合只能打出攻击牌（不消耗能量）或只能打出技能牌（不消耗能量）。
///     来源：琐事 THINGS_CAVE_GOD_CAPTIVE_CLAW（岩神·囚爪）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_CAVE_GOD_CAPTIVE_CLAW")]
public sealed class QueenThingsThingsCaveGodCaptiveClaw : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;

    public QueenThingsThingsCaveGodCaptiveClaw()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override bool ShouldSummonBeforeLearnIntent => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override Task AfterSummonBeforeLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 二选一「本回合只能打出攻击牌但费用为 0 / 只能打出技能牌但费用为 0」缺少实现：
        // PlayerChoiceContext 不支持自定义二选一，FreeAttackPower / FreeSkillPower 的语义未核实，
        // 也没有经过验证的「本回合费用归零 + 牌型限制」power 组合。召唤部分已实装。
        return Task.CompletedTask;
    }
}
