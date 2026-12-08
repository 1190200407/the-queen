using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>投食：召唤洞口的巨口，让聚合体抽牌并附上碎屑。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_CAVE_MAW")]
public sealed class QueenThingsOffering : QueenThingsCardModel
{
	private const int energyCost = 0;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal summonAmount = 3m;
	private const int intentDrawCount = 2;

	public QueenThingsOffering()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override bool ShouldSummonBeforeLearnIntent => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
		new CardsVar(intentDrawCount),
	];

	protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 学习意图应为「抽 2 张牌并附魔：碎屑」。
		// 现成动作 AmalgamActionRegistry.CreateDrawAndEnchant<TEnchantment> 需要一个
		// EnchantmentModel 子类，而「碎屑」附魔不存在，因此暂时无法创建该意图。
		// 补上 CrumbEnchantment 后改成：
		// AmalgamActionRegistry.CreateDrawAndEnchant<CrumbEnchantment>(intentDrawCount)。
		return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([]);
	}
}
