using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>
///     炽晶涌动：消逝。聚合体获得 2 点力量。学习意图 → 将 1 张「赤刺突击」加入手牌。聚合-异彩。
///     来源：琐事 ThingsChromaticSlimeMediumCrimson（炽红史莱姆·中）。
/// </summary>
[RegisterCard(typeof(ThingsCardPool))]
public sealed class QueenThingsCRYSTALSURGE : QueenThingsCardModel
{
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Common;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    private const decimal strengthAmount = 2m;
    private const decimal generateCount = 1m;

    public QueenThingsCRYSTALSURGE()
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)];

    public override int MaxUpgradeLevel => 0;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(strengthAmount),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        .. base.AdditionalHoverTips,
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromCard<QueenThingsRUBYPRICK>(),
        ModKeywordRegistry.CreateHoverTip(QueenKeyword.Fade),
    ];

    // 本牌不召唤，只借用这个钩子在挂意图之前先给聚合体上力量。
    protected override async Task AfterSummonBeforeLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = cardPlay;
        if (base.Owner.Creature.CombatState is not { } combatState)
        {
            return;
        }

        Creature? amalgam = FriendlyAmalgamCmd.GetExisting(combatState, base.Owner);
        if (amalgam is not { IsAlive: true })
        {
            return;
        }

        await PowerCmd.Apply<StrengthPower>(
            choiceContext, amalgam, base.DynamicVars.Strength.BaseValue, base.Owner.Creature, this);
    }

    protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        _ = choiceContext;
        _ = cardPlay;

        // TODO(mechanic): 「聚合-异彩」需要新的 AmalgamCompositeKey 取值（现有只有 Bowlbug / Kin /
        // Evolution），该枚举属于共享文件 Scripts/Minion/AmalgamCompositeKey.cs，本次未改动；
        // 补齐后在本类构造函数里设置 CompositeKey，并同步关键字文案。
        AmalgamActionModel? intent = AmalgamActionRegistry.CreateGenerateCard<QueenThingsRUBYPRICK>(generateCount);
        return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
    }
}
