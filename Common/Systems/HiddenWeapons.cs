using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems;

// Weapons without their final sprite cannot be obtained: no recipe, drop or chest. Owned copies keep working.
public static class HiddenWeapons
{
	private static readonly HashSet<string> Final = new() {
		"EchoStaff", "FacetYoyo", "KnockerCrewWhistle", "KnockerMaul", "MinersLampBlaster", "LanternDisc", "MoonhoundBlade", "WhisperBow", "WispLanternStaff",
		"MirageBow", "StrayingSickle", "TideLadle", "SnowMaidenStaff",
		"UpirSaber", "SporeRingBow", "EvilEyeTome", "MillwheelRod",
		"CauterizingBlade", "GashadokuroSutra", "RaijuStaff", "PrismRock",
		"SluiceHook", "ShardCaster", "SerpentCoilTome",
		"VoidReaver", "WispiteSword", "PilgrimBlade", "VowBow", "BeadWhip", "DeepSong", "HollowCrownBow", "GauntletScepter",
		"FaeMoteWand", "SpiritRiftScepter", "BloomcapLauncher", "BogLash", "Thunderfork", "CloudCaller",
		"KarakasaParasol", "ChochinLantern", "ProcessionBell", "ProcessionBanner",
	};

	public static bool IsHidden(Item item) {
		ModItem mod = item?.ModItem;
		if (mod?.Mod is not Wispbound) return false;
		string area = mod.GetType().Namespace ?? "";
		return area.StartsWith("Wispbound.Content.Items.Weapons") && !area.Contains(".Guardians") && !Final.Contains(mod.Name);
	}
}

public class HiddenWeaponSources : ModSystem
{
	public override void PostAddRecipes() {
		foreach (Recipe recipe in Main.recipe)
			if (HiddenWeapons.IsHidden(recipe.createItem)) recipe.DisableRecipe();
	}

	public override void PostWorldGen() {
		foreach (Chest chest in Main.chest) {
			if (chest == null) continue;
			foreach (Item item in chest.item)
				if (HiddenWeapons.IsHidden(item)) item.TurnToAir();
		}
	}
}

public class HiddenWeaponDrops : GlobalItem
{
	// Loot only: a copy the player throws down or already carries is left alone.
	public override void OnSpawn(Item item, IEntitySource source) {
		if (source is EntitySource_Loot or EntitySource_ItemOpen && HiddenWeapons.IsHidden(item)) item.TurnToAir();
	}
}
