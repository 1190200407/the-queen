using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using STS2RitsuLib.Interop.AutoRegistration;

namespace TheQueen.Things.Cards;

/// <summary>补壳：给一个敌人补上格挡，然后这张牌回到手里继续用。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_SLIME_SNAIL")]
public sealed class QueenThingsRepairShell : QueenThingsCardModel
{
	private const int energyCost = 1;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.AnyEnemy;
	private const bool shouldShowInCardLibrary = true;

	private const decimal blockAmount = 5m;

	public QueenThingsRepairShell()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(blockAmount, ValueProp.Move)];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = choiceContext;

		if (cardPlay.Target is not { } target)
		{
			return;
		}

		// 「补壳」：把格挡补到敌人身上（不是自己）。
		await CreatureCmd.GainBlock(target, base.DynamicVars.Block, cardPlay);
	}

	/// <summary>打出后不进弃牌堆/消耗堆，直接回到手牌。</summary>
	protected override CardLocation GetResultLocationForCardPlay()
	{
		CardLocation location = base.GetResultLocationForCardPlay();
		if (location.pileType != PileType.Discard && location.pileType != PileType.Exhaust)
		{
			return location;
		}

		return new CardLocation(location.player, PileType.Hand, location.position);
	}
}
