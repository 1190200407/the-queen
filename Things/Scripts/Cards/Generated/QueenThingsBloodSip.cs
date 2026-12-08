using System.Collections.Generic;
using System.Threading.Tasks;

using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace TheQueen.Things.Cards;

/// <summary>啜血：抽一张牌并给随机手牌附上寄生，用完就消逝。</summary>
[RegisterCard(typeof(ThingsCardPool))]
[CaptureRewardFor("THINGS_SANGUINE_LEECH")]
public sealed class QueenThingsBloodSip : QueenThingsCardModel
{
	private const int energyCost = 0;
	private const CardType type = CardType.Skill;
	private const CardRarity rarity = CardRarity.Common;
	private const TargetType targetType = TargetType.Self;
	private const bool shouldShowInCardLibrary = true;

	private const int drawCount = 1;
	private const decimal enchantAmount = 2m;

	public QueenThingsBloodSip()
		: base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
	{
	}

	// 本卡一次性设计，不提供升级。
	public override int MaxUpgradeLevel => 0;

	protected override IEnumerable<CardKeyword> AdditionalKeywords =>
	[
		ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade),
		CardKeyword.Innate,
	];

	protected override IEnumerable<DynamicVar> CanonicalVars =>
	[
		new CardsVar(drawCount),
		new IntVar("EnchantAmount", enchantAmount),
	];

	protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
	[
		.. base.AdditionalHoverTips,
		HoverTipFactory.FromKeyword(ModKeywordRegistry.GetCardKeyword(QueenKeyword.Fade)),
		HoverTipFactory.FromKeyword(CardKeyword.Innate),
	];

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		_ = cardPlay;

		await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner);

		// TODO(mechanic): 附魔「寄生」2（随机一张手牌）。主表没有寄生附魔，
		// 现有附魔只有 soul light / slimed / dazed / toxic / burn / infested / withering，
		// 需要先实现 ParasiticEnchantment 才能落地。
	}
}
