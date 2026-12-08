using System;

using STS2RitsuLib;
using STS2RitsuLib.Content;

namespace TheQueen.Things;

/// <summary>
///     琐事联动子程序集的初始化入口：由女王本体在加载 TheQueen.Things.dll 后反射调用。
/// </summary>
internal static class ThingsModInit
{
	private const string ModId = "TheQueen";

	public static void Initialize()
	{
		try
		{
			// 卡牌图鉴：把琐事牌池作为独立筛选项插入（插在无色池之后），否则图鉴里看不到。
			RitsuLibFramework.GetContentRegistry(ModId)
				.RegisterCardLibraryCompendiumSharedPoolFilter<ThingsCardPool>(
					"enemy_things",
					"res://TheQueen/images/charui/monster_card.png",
					[
						new CardLibraryCompendiumPlacementRule
						{
							VanillaFilterAnchorUniqueName = CardLibraryCompendiumVanillaFilterNames.ColorlessPool,
							Relation = CardLibraryCompendiumFilterInsertRelation.After,
						},
					]);

			Godot.GD.Print("[Things] compendium pool filter registered.");
		}
		catch (Exception ex)
		{
			Godot.GD.PushWarning($"[Things] compendium pool filter registration failed: {ex.Message}");
		}
	}
}