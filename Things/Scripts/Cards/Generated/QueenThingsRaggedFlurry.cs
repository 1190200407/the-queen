using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>连振：召唤飞蛾，给聚合体缠上牵丝，然后连打两下。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_SILK_MOTH")]
public sealed class QueenThingsRaggedFlurry : QueenThingsCardModel
{
	private const int energyCost = 1;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal summonAmount = 7m;
	private const decimal silkStacks = 1m;
	private const decimal learnIntentDamage = 5m;
	private const int learnIntentHits = 2;

	public QueenThingsRaggedFlurry()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override bool ShouldSummonBeforeLearnIntent => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
		new IntVar("SilkThread", silkStacks),
		new AmalgamLearnIntentDamageVar(learnIntentDamage, ValueProp.Move),
	];

	protected override Task AfterSummonBeforeLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 聚合体获得「牵丝」——主表与 Things 侧都没有该 power，
		// 需要新增 AmalgamSilkThreadPower（每层使聚合体意图伤害 +1 或类似效果）。

		return Task.CompletedTask;
	}

	protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// 学习意图：聚合体下次行动时造成 5 点伤害 2 次。
		AmalgamActionModel? intent = AmalgamActionRegistry.CreateOffenseMulti(learnIntentDamage, learnIntentHits);
		return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
	}
}
