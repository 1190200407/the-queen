using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ComicChess.TheQueen;

/// <summary>
/// 「捕获不给奖励」的占位卡。
///
/// 存在的唯一理由是给 <see cref="CaptureRewardForAttribute"/> 一个挂靠点：
/// 把不该产出奖励卡的怪物挂到本类上，扫描后映射到 <see cref="BlackListCard"/>，
/// 捕获结算时识别到本类型就直接返回 <c>null</c>（连 <see cref="UnknownSoul"/> 兜底都不给）。
///
/// 本类<strong>刻意不标</strong> <c>[RegisterCard]</c>：不进任何卡池、不会出现在图鉴与掉落里，
/// 也不会被创建成实体卡。
/// </summary>
[CaptureRewardFor(MonsterCaptureRewardCatalog.Queen)]
[CaptureRewardFor(MonsterCaptureRewardCatalog.BattleFriendV1)]
[CaptureRewardFor(MonsterCaptureRewardCatalog.BattleFriendV2)]
[CaptureRewardFor(MonsterCaptureRewardCatalog.BattleFriendV3)]
[CaptureRewardFor(MonsterCaptureRewardCatalog.FakeMerchantMonster)]
public sealed class BlackListCard : QueenCardModel
{
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = false;

    public BlackListCard()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;
        return Task.CompletedTask;
    }
}
