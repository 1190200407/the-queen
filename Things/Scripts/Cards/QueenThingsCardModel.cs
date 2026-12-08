using ComicChess.TheQueen;

using MegaCrit.Sts2.Core.Entities.Cards;

namespace TheQueen.Things.Cards;

/// <summary>
///     琐事联动卡牌的公共基类：统一把卡图解析到 <c>res://Things/Art/card_portraits/</c>，
///     卡牌自身只写逻辑，不再重复声明 PortraitPath。
/// </summary>
public abstract class QueenThingsCardModel : LearnIntentCardModel
{
    protected QueenThingsCardModel(
        int energyCost,
        CardType type,
        CardRarity rarity,
        TargetType targetType,
        bool shouldShowInCardLibrary)
        : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    /// <summary>卡面用大图（1000×760）。</summary>
    public override string PortraitPath => $"res://Things/Art/card_portraits/big/{ResolveArtKey()}.png";

    public override string? CustomPortraitPath => PortraitPath;

    /// <summary>
    ///     <c>the_queen_card_queen_things_gift</c> → <c>queen_things_gift</c>。
    /// </summary>
    private string ResolveArtKey()
    {
        return Id.Entry.ToLowerInvariant().Replace("the_queen_card_", string.Empty);
    }
}
