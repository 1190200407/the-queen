using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>耀闪：召唤灯笼鱼，抽牌并闪瞎全场，再让聚合体连打两下。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_LANTERN_FISH")]
public sealed class QueenThingsDazzle : QueenThingsCardModel
{
	private const int energyCost = 0;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal summonAmount = 5m;
	private const int drawCount = 2;
	private const decimal learnIntentDamage = 6m;
	private const int learnIntentHits = 2;

	public QueenThingsDazzle()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override bool ShouldSummonBeforeLearnIntent => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
		new CardsVar(drawCount),
		new AmalgamLearnIntentDamageVar(learnIntentDamage, ValueProp.Move),
	];

	protected override async Task AfterSummonBeforeLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = cardPlay;

		await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner);

		// TODO(mechanic): 「抽 2 张牌并将其致盲」——主表与 Things 侧都没有致盲
		// affliction / power，需要先新增 BlindAffliction（被致盲的牌打出时失准）才能落地。
	}

	protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// 学习意图：聚合体下次行动时造成 6 点伤害 2 次。
		AmalgamActionModel? intent = AmalgamActionRegistry.CreateOffenseMulti(learnIntentDamage, learnIntentHits);
		return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
	}
}
