using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Afflictions;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>怪癖：聚合体替你打一拳，但 3 回合后它就会开溜。自带魂缚。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_QUIRKY_HOPPER")]
public sealed class QueenThingsQuirk : QueenThingsCardModel
{
	private const int energyCost = 2;
	private const CardType type = CardType.Attack;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.AnyEnemy;
	private const bool shouldShowInCardLibrary = true;

	private const decimal attackDamage = 15m;

	public QueenThingsQuirk()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(attackDamage, ValueProp.Move)];

	protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
	[
		.. base.AdditionalHoverTips,
		HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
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

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		if (cardPlay.Target is not { } target || base.Owner.Creature.CombatState is not { } combatState)
		{
			return;
		}

		Creature? amalgam = FriendlyAmalgamCmd.GetExisting(combatState, base.Owner);
		if (amalgam is not { IsAlive: true })
		{
			return;
		}

		await FriendlyAmalgamCmd.ExecuteSingleTargetAttack(
			choiceContext, amalgam, target, attackDamage, "Attack", 0.6f, "vfx/vfx_attack_blunt");

		// TODO(mechanic): 3 回合后聚合体逃跑。FriendlyAmalgamHook.OnEscape /
		// RemoveFromCombatWithoutEscapeFlag 是 internal，Things 程序集调不到，需要主工程暴露一个公开入口。
		// TODO(mechanic): 战斗结束时额外追加 1 个药水作为战利品，当前没有"追加战斗奖励"的公开 API。
	}

	/// <summary>
	/// 自带魂缚：QueenCardModel.HasSelfBound 是 internal，跨程序集无法覆写，
	/// 所以在进入战斗 / 首次进入战斗状态时手动挂 Bound。
	/// </summary>
	private async Task TryApplyBoundAsync()
	{
		if (base.Owner?.Creature?.CombatState == null)
		{
			return;
		}

		await QueenCardCmd.TryAfflictBoundOnCard(this, 1m);
	}
}
