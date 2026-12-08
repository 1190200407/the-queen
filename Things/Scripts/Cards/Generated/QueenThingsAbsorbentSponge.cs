using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>吸水体质：召唤海绵吸水，自己长出积水。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_WATER_SPONGE")]
public sealed class QueenThingsAbsorbentSponge : QueenThingsCardModel
{
	private const int energyCost = 1;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal summonAmount = 5m;
	private const decimal absorbentStacks = 1m;
	private const decimal puddleStacks = 1m;

	public QueenThingsAbsorbentSponge()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override bool ShouldSummonBeforeLearnIntent => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
		new IntVar("Absorbent", absorbentStacks),
		new IntVar("Puddle", puddleStacks),
	];

	protected override Task AfterSummonBeforeLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 聚合体获得「吸水体质」——主表与 Things 侧都没有该 power，
		// 需要新增 AmalgamAbsorbentPower（受到攻击时获得积水层数）。

		return Task.CompletedTask;
	}

	protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 学习意图应为「获得 1 层积水」，但积水 power 不存在，
		// 因此这里暂时不产生任何意图（保持可编译）。
		return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
	}
}
