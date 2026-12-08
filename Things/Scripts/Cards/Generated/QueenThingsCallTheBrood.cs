using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Afflictions;

using STS2RitsuLib.Cards.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>唤子：召唤吸血母体，让聚合体下一次行动往手里塞两张「啜血」。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_LEECH_MOTHER")]
public sealed class QueenThingsCallTheBrood : QueenThingsCardModel
{
	private const int energyCost = 2;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal summonAmount = 5m;
	private const decimal giftCount = 2m;

	public QueenThingsCallTheBrood()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

	protected override bool ShouldSummonBeforeLearnIntent => true;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new SummonVar(summonAmount).WithSharedTooltip("QUEEN_SUMMON_DYNAMIC"),
	];

	protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
	[
		.. base.AdditionalHoverTips,
		HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
		HoverTipFactory.FromCard<QueenThingsBloodSip>(),
		.. HoverTipFactory.FromAffliction<Bound>(),
	];

	public override async Task BeforeCombatStart()
	{
		await base.BeforeCombatStart();
		await TryApplyBoundAsync();
	}

	public override async Task AfterCardEnteredCombat(CardModel card)
	{
		await base.AfterCardEnteredCombat(card);
		if (card == this)
		{
			await TryApplyBoundAsync();
		}
	}

	protected override Task<IReadOnlyList<AmalgamActionModel?>> CreateLearnIntentsAsync(
		PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// 学习意图：聚合体下次行动时，往女王手里塞两张「啜血」。
		AmalgamActionModel? intent = AmalgamActionRegistry.CreateGenerateCard<QueenThingsBloodSip>(giftCount);
		return Task.FromResult<IReadOnlyList<AmalgamActionModel?>>([intent]);
	}

	/// <summary>自带魂缚：跨程序集无法覆写 HasSelfBound，手动挂 Bound。</summary>
	private async Task TryApplyBoundAsync()
	{
		if (base.Owner?.Creature?.CombatState == null)
		{
			return;
		}

		await QueenCardCmd.TryAfflictBoundOnCard(this, 1m);
	}
}
