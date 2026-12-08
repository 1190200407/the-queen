using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     人面柱：设计表（Things/docs/cards_spec.json 索引 19）未给出效果文本，暂无实装内容。
///     来源：琐事 THINGS_HUMAN_FACE_COLUMN（人面柱）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_HUMAN_FACE_COLUMN")]
public sealed class QueenThingsHumanFacedColumn : QueenThingsCardModel
{
    private const int energyCost = 1;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Uncommon;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsHumanFacedColumn()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): spec 的 effect 为空字符串（note 也为空），缺少可实装的效果描述，
        // 需要策划补全后再实现；当前打出后不产生任何效果。
        return Task.CompletedTask;
    }
}
