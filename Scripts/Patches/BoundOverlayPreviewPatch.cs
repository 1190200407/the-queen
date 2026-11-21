using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Afflictions;
using STS2RitsuLib.Patching.Models;

namespace ComicChess.TheQueen;

internal sealed class BoundOverlayPreviewPatch : IPatchMethod
{
	private const string BoundAfflictionOverlayInnerPath = "vfx/ui/card/afflictions/bound/vfx_ui_card_affliction_bound";

	public static string PatchId => "thequeen_bound_overlay_preview";
	public static string Description => "Self-bound queen cards use bound affliction overlay";
	public static bool IsCritical => false;

	public static ModPatchTarget[] GetTargets() =>
	[
		new(typeof(CardModel), nameof(CardModel.CreateOverlay)),
	];

	public static bool Prefix(CardModel __instance, ref Control __result)
	{
		bool previewBound =
			(__instance is QueenCardModel queen && queen.HasSelfBound) ||
			__instance.Enchantment is SoulLight;

		if (!previewBound)
		{
			return true;
		}

		if (__instance.CombatState != null && __instance.Affliction is not Bound)
		{
			return true;
		}

		Control? boundOverlay = TryInstantiateBoundOverlay();
		if (boundOverlay != null)
		{
			__result = boundOverlay;
			return false;
		}

		// 原版 bound 叠层资源缺失时不能直接放行：本 mod 的卡没有 res://scenes/cards/overlays/<id>.tscn，
		// 放行后原版会在 Instantiate() 上抛 NullReferenceException，把整个卡牌网格初始化打断。
		if (HasOwnOverlayScene(__instance))
		{
			return true;
		}

		Entry.Logger.Warn($"[BoundOverlayPreviewPatch] no overlay scene for '{__instance.Id.Entry}', using empty overlay fallback.");
		__result = new Control
		{
			Name = "TheQueenMissingOverlay",
			MouseFilter = Control.MouseFilterEnum.Ignore,
		};
		return false;
	}

	private static Control? TryInstantiateBoundOverlay()
	{
		string path = SceneHelper.GetScenePath(BoundAfflictionOverlayInnerPath);
		if (!ResourceLoader.Exists(path))
		{
			Entry.Logger.Warn($"[BoundOverlayPreviewPatch] bound overlay scene not found: {path}");
			return null;
		}

		return PreloadManager.Cache.GetScene(path)?.Instantiate<Control>(PackedScene.GenEditState.Disabled);
	}

	private static bool HasOwnOverlayScene(CardModel instance)
	{
		string? overlayPath = instance.OverlayPath;
		if (string.IsNullOrEmpty(overlayPath))
		{
			return false;
		}

		return ResourceLoader.Exists(SceneHelper.GetScenePath(overlayPath));
	}
}
