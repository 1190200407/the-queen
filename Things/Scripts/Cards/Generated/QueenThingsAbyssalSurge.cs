using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Afflictions;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     暗潮狂涌：固有，召唤 20，遮蔽你的所有牌；将 2 张主触腕加入手牌；
///     回合开始时随机将 1 张小触腕加入手牌，获得 5 点能量与 5 点魂灯，抽 3 张牌；魂缚。
///     来源：琐事 THINGS_ABYSSAL_INKMAW（深渊墨喉）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_ABYSSAL_INKMAW")]
public sealed class QueenThingsAbyssalSurge : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal summonAmount = 20m;

    public QueenThingsAbyssalSurge()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Innate];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        HoverTipFactory.FromKeyword(CardKeyword.Innate),
    ];

    protected override async Task AfterSummonBeforeLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「遮蔽你的所有牌 / 主触腕 / 小触腕 / 回合开始获得能量与魂灯并抽牌」全部缺少实现：
        // 工程内没有遮蔽（Shroud）、主触腕、小触腕卡牌，也没有承载回合开始效果的 power 资源
        // （本批次禁止新建共享文件）。目前只保留固有 + 召唤 + 魂缚。

        // 魂缚：打出后自身被侵蚀。
        await CardCmd.Afflict<Bound>(this, 1m);
    }
}
