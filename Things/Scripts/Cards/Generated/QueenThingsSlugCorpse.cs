using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>蛞蝓尸体：0 费，在敌方位置生成 1 个噬尸蛞蝓尸体。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsSlugCorpse : QueenThingsCardModel
{
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

    public QueenThingsSlugCorpse()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「在敌方位置生成1个噬尸蛞蝓尸体」缺少 API——没有把尸体作为敌方站位单位
        // 加入战斗的命令（MonsterModel 的生成走 encounter 配置，运行期没有 AddEnemy/SummonCorpse 之类）。
        return Task.CompletedTask;
    }
}
