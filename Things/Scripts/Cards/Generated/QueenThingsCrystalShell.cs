using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>晶壳：给一个敌人套上晶壳，壳碎时给你一张晶片。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_CRYSTAL_SNAIL")]
public sealed class QueenThingsCrystalShell : QueenThingsCardModel
{
	private const int energyCost = 1;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.AnyEnemy;
	private const bool shouldShowInCardLibrary = true;

	private const decimal shellStacks = 1m;
	private const decimal shardCount = 1m;

	public QueenThingsCrystalShell()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<CardKeyword> AdditionalKeywords => [CardKeyword.Exhaust];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new IntVar("Shell", shellStacks),
		new IntVar("Shard", shardCount),
	];

	protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
	[
		.. base.AdditionalHoverTips,
		HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
	];

	protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 使目标获得 1 层「壳」；目标「破壳」时，将 1 张「晶片」放入你的手牌。
		// 壳 / 破壳 / 晶片三个机制在主表与 Things 侧都不存在，需要新增
		// ShellPower（层数 + OnBreak 回调）以及 QueenThingsShard 这张衍牌。

		return Task.CompletedTask;
	}
}
