using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     逆流：回合结束时，将上回合最后打出的可回流牌拉回手牌并附魔：回流。
///     来源：琐事 THINGS_REVERSE_SALAMANDER（逆流蝾螈）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_REVERSE_SALAMANDER")]
public sealed class QueenThingsReverseCurrent : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsReverseCurrent()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「回流（Reflow）」附魔与「上回合最后打出的可回流牌」记录都缺少实现：
        // 工程内没有 Reflow 附魔/关键词，也没有跨回合记录最后打出牌的基础设施；
        // 能力牌需要承载回合结束效果的 power，本批次不允许新建共享文件。此牌当前是空效果。
        return Task.CompletedTask;
    }
}
