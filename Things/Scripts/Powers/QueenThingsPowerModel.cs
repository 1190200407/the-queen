using ComicChess.TheQueen;

namespace TheQueen.Things.Powers;

/// <summary>
///     琐事联动能力的公共基类：统一把图标解析到 <c>res://Things/Art/powers/</c>（大图在 <c>big/</c>），
///     能力自身只写逻辑，不再重复声明图标路径。
/// </summary>
public abstract class QueenThingsPowerModel : QueenPowerModel
{
    /// <summary>能力小图标。</summary>
    public override string? CustomIconPath => $"res://Things/Art/powers/{ResolveIconKey()}.png";

    /// <summary>能力大图标。</summary>
    public override string? CustomBigIconPath => $"res://Things/Art/powers/big/{ResolveIconKey()}.png";

    /// <summary>
    ///     <c>the_queen_power_amalgam_spore_burst_power</c> → <c>amalgam_spore_burst</c>。
    /// </summary>
    private string ResolveIconKey()
    {
        string key = Id.Entry.ToLowerInvariant().Replace("the_queen_power_", string.Empty);
        if (key.EndsWith("_power"))
        {
            key = key[..^"_power".Length];
        }

        return key;
    }
}
