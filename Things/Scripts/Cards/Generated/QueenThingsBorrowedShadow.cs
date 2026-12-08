using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>
///     借影：聚合体获得「借影」和 3 层「消逝」。
///     来源：琐事 ThingsFleetingEcho（余影魔）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsBorrowedShadow : QueenThingsCardModel
{
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsBorrowedShadow()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「借影」与「消逝」层数都还没有对应能力：
        //   - 借影（聚合体造成伤害时你获得等量格挡）没有 BorrowedShadowPower；
        //   - 消逝（攻击时层数 -1，归零时死亡）没有可挂在聚合体上的层数型能力。
        // 机制落地后应在此给聚合体依次施加借影 1 层与消逝 3 层（拿聚合体沿用 FriendlyAmalgamCmd.GetExisting）。
        return Task.CompletedTask;
    }
}
