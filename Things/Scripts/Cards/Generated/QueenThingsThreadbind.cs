using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>牵丝：缠住一个敌人，让它接下来两回合的牌变便宜（对它自己不利）。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_GREAT_SILK_MOTH")]
public sealed class QueenThingsThreadbind : QueenThingsCardModel
{
	private const int energyCost = 1;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const decimal silkStacks = 2m;
	private const decimal silkTurns = 2m;

	public QueenThingsThreadbind()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new IntVar("SilkThread", silkStacks),
		new IntVar("Turns", silkTurns),
	];

	protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;
		_ = cardPlay;

		// TODO(mechanic): 获得 2 层「牵丝」；接下来 2 回合，你打出附着「牵丝1」的牌时，
		// 附着「牵丝2」的牌耗能 -1。主表与 Things 侧都没有牵丝附魔（SilkThreadEnchantment）
		// 也没有「打出某张牌时另一批牌临时降费」的公开挂钩，需要先补附魔 + 临时费用修正。

		return Task.CompletedTask;
	}
}
