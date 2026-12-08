using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Afflictions;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>探掌窃牌：消逝；学习「抓取目标并在下回合造成伤害」的意图；打出后自身魂缚。</summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsGraspingTheft : QueenThingsCardModel
{
    private const int energyCost = 3;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Rare;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;
    private const decimal learnIntentDamage = 20m;

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new AmalgamLearnIntentDamageVar(learnIntentDamage, ValueProp.Move),
    ];

    protected override IEnumerable<CardKeyword> AdditionalKeywords => [ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        ..base.AdditionalHoverTips,
        ModKeywordRegistry.CreateHoverTip(QueenKeyword.Fade),
    ];

    protected override bool ShouldSummonBeforeLearnIntent => true;

    public QueenThingsGraspingTheft()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task AfterSummonBeforeLearnIntentsAsync(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // 魂缚：打出后自身被侵蚀。
        await CardCmd.Afflict<Bound>(this, 1m);
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;

        decimal dmg = AmalgamLearnIntentDamageVar.GetEffectiveFlatForOffenseIntent(this, "LearnIntentDamage");

        // 用「对受击目标造成伤害」近似「抓取一个目标并在下回合造成伤害」。
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateOffense(dmg, cardPlay.Target);

        // TODO(mechanic): 「抓取」缺少 API——没有把目标标记为「下回合只能攻击它」的拘束/嘲讽机制，
        // 也没有 AmalgamActionRegistry 的 grab/target-lock 工厂；目前只保留锁定的受击目标与伤害数值。
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
