using Godot;

using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;

namespace TheQueen.Things;

/// <summary>
///     琐事联动牌池：只在装着琐事（STS2_Things）时才会被加载。
/// </summary>
[RegisterSharedCardPool]
public class ThingsCardPool : TypeListCardPoolModel
{
    public override string Title => "怪物卡牌-琐事";

    public override string EnergyColorName => "Enemy";

    public override string? TextEnergyIconPath => "res://TheQueen/images/charui/text_energy.png";

    public override string? BigEnergyIconPath => "res://TheQueen/images/charui/big_energy.png";

    public override bool IsColorless => false;

    // 与原版怪物卡框（EnemyCardPool）完全一致：HSV(0.6556, 0.5932, 177/255) / rgb(72,79,177)
    public override Color DeckEntryCardColor => new(72f / 255f, 79f / 255f, 177f / 255f);

    public override Color EnergyOutlineColor => new(44f / 255f, 97f / 255f, 24f / 255f);

    private static readonly Material? _poolFrameMaterial = MaterialUtils.CreateHsvShaderMaterial(0.65555555f, 0.59322035f, 177f / 255f);

    public override Material? PoolFrameMaterial => _poolFrameMaterial;
}
