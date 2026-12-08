using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>弱点探寻：召唤，并让聚合体学习「缩小所有敌人」的意图。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsWeaknessSeeker : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const decimal summonAmount = 15m;
    private const decimal shrinkAmount = 15m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
        new PowerVar<ShrinkPower>(shrinkAmount),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromPower<ShrinkPower>(),
    ];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    public QueenThingsWeaknessSeeker()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        decimal turns = base.DynamicVars.Power<ShrinkPower>().BaseValue;
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateShrinkRay(turns);

        // TODO(mechanic): 「所有玩家和聚合体获得15层放大」缺少 API——游戏与本 mod 都没有「放大」
        // （Enlarge/Grow）聚合体 power，也没有 AmalgamActionRegistry 工厂；已核对的 306 个 power 名里
        // 只有语义不符的 GigantificationPower，故只实现缩小射线部分，放大待上游提供 power 后在此追加。
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
