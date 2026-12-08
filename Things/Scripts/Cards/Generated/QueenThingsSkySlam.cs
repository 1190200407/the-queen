using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Afflictions;

using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>
///     凌空暴扣：消逝；学习意图「抓取目标对应的卡牌，若手中已有抓取卡牌则将其打出」；打出后自身魂缚。
///     来源：琐事 THINGS_CAVE_GOD_RIGHT_HAND（岩神·右腕）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_CAVE_GOD_RIGHT_HAND")]
public sealed class QueenThingsSkySlam : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;

    public QueenThingsSkySlam()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        ModKeywordRegistry.CreateHoverTip(QueenKeyword.Fade),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「抓取目标对应的卡牌」缺少按目标怪物生成捕获奖励卡并转成学习意图的工厂
        // （AmalgamActionRegistry 只有 CreateGenerateCard<T> 这种固定卡牌版本），
        // 「若手中已有抓取卡牌则将其打出」也缺少抓取牌识别 + 自动打出的接口。
        // 目前只保留可编译的「消逝 + 魂缚」。

        // 魂缚：打出后自身被侵蚀。
        await CardCmd.Afflict<Bound>(this, 1m);
    }
}
