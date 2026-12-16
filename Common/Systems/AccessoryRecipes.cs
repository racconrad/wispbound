using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Content.Items;

namespace Wispbound.Common.Systems;

/// <summary>Accessories that could only be found can also be made, at the station and price of their stage.
/// Every vanilla drop stays.</summary>
public class AccessoryRecipes : ModSystem
{
	public override void AddRecipes() {
		if (!WispboundWorldConfig.Now.AccessoryRecipes) return;
		Early();
		Forge();
		Charms();
		Hardmode();
		AfterPlantera();
	}

	private static void Make(int result, int station, params (int Item, int Count)[] ingredients) {
		Recipe recipe = Recipe.Create(result);
		foreach ((int item, int count) in ingredients) {
			if (item == ItemID.IronBar) recipe.AddRecipeGroup(RecipeGroupID.IronBar, count);
			else recipe.AddIngredient(item, count);
		}
		recipe.AddTile(station).Register();
	}

	private static void Early() {
		Make(ItemID.HermesBoots, TileID.Loom, (ItemID.Silk, 10), (ItemID.Feather, 4), (ItemID.SwiftnessPotion, 3));
		Make(ItemID.ShinyRedBalloon, TileID.Loom, (ItemID.Silk, 12), (ItemID.Gel, 40), (ItemID.Feather, 3));
		Make(ItemID.WaterWalkingBoots, TileID.Loom, (ItemID.Silk, 10), (ItemID.WaterWalkingPotion, 5));
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			Make(ItemID.LuckyHorseshoe, TileID.SkyMill, (bar, 10), (ItemID.SunplateBlock, 20));
			Make(ItemID.BandofRegeneration, TileID.Anvils, (bar, 6), (ItemID.LifeCrystal, 1), (ItemID.Mushroom, 10));
		}
		Make(ItemID.Aglet, TileID.Anvils, (ItemID.IronBar, 6), (ItemID.Silk, 4));
		Make(ItemID.AnkletoftheWind, TileID.Anvils, (ItemID.JungleSpores, 10), (ItemID.Feather, 4));
		Make(ItemID.ClimbingClaws, TileID.Anvils, (ItemID.IronBar, 10), (ItemID.Cobweb, 30));
		Make(ItemID.IceSkates, TileID.Anvils, (ItemID.IronBar, 8), (ItemID.IceBlock, 40), (ItemID.Silk, 5));
		Make(ItemID.Flipper, TileID.Anvils, (ItemID.Silk, 6), (ItemID.SharkFin, 3));
		Make(ItemID.DivingHelmet, TileID.Anvils, (ItemID.IronBar, 10), (ItemID.Glass, 10), (ItemID.SharkFin, 3));
	}

	private static void Forge() {
		Make(ItemID.LavaCharm, TileID.Hellforge, (ItemID.Obsidian, 30), (ItemID.HellstoneBar, 10));
		Make(ItemID.ObsidianRose, TileID.Hellforge, (ItemID.Obsidian, 20), (ItemID.Fireblossom, 6), (ItemID.HellstoneBar, 5));
		Make(ItemID.FeralClaws, TileID.TinkerersWorkbench, (ItemID.JungleSpores, 8), (ItemID.Stinger, 8), (ModContent.ItemType<SporeGland>(), 6));
	}

	// The status charms, otherwise a long hunt each.
	private static void Charms() {
		int bench = TileID.TinkerersWorkbench;
		Make(ItemID.ArmorPolish, bench, (ItemID.SoulofNight, 6), (ItemID.CrystalShard, 10));
		Make(ItemID.Vitamins, bench, (ItemID.SoulofLight, 6), (ItemID.BottledHoney, 10));
		Make(ItemID.Bezoar, bench, (ItemID.SoulofNight, 4), (ItemID.Stinger, 10), (ItemID.JungleSpores, 6));
		Make(ItemID.AdhesiveBandage, bench, (ItemID.Silk, 15), (ItemID.PixieDust, 12));
		Make(ItemID.Nazar, bench, (ItemID.SoulofNight, 8), (ItemID.Lens, 6));
		Make(ItemID.Megaphone, bench, (ItemID.SoulofLight, 8), (ItemID.IronBar, 10));
		Make(ItemID.Blindfold, bench, (ItemID.SoulofNight, 6), (ItemID.Silk, 10), (ItemID.BlackInk, 2));
		Make(ItemID.TrifoldMap, bench, (ItemID.SoulofLight, 6), (ItemID.Silk, 20));
		Make(ItemID.FastClock, bench, (ItemID.PixieDust, 12), (ItemID.IronBar, 8), (ItemID.Glass, 10));
	}

	private static void Hardmode() {
		int essence = ModContent.ItemType<SpiritEssence>();
		foreach (int bar in new[] { ItemID.AdamantiteBar, ItemID.TitaniumBar }) {
			Make(ItemID.TitanGlove, TileID.MythrilAnvil, (bar, 8), (ItemID.Leather, 5), (ItemID.SoulofNight, 10));
			Make(ItemID.MagicQuiver, TileID.MythrilAnvil, (bar, 6), (ItemID.WoodenArrow, 500), (ItemID.SoulofLight, 10));
			Make(ItemID.CrossNecklace, TileID.MythrilAnvil, (bar, 6), (ItemID.Chain, 10), (ItemID.SoulofLight, 10));
			foreach (int emblem in new[] { ItemID.WarriorEmblem, ItemID.RangerEmblem, ItemID.SorcererEmblem, ItemID.SummonerEmblem })
				Make(emblem, TileID.MythrilAnvil, (bar, 10), (ItemID.SoulofLight, 8), (ItemID.SoulofNight, 8), (emblem == ItemID.WarriorEmblem ? ItemID.SharkFin
					: emblem == ItemID.RangerEmblem ? ItemID.Lens : emblem == ItemID.SorcererEmblem ? ItemID.FallenStar : ItemID.Stinger, 10));
		}
		Make(ItemID.StarCloak, TileID.MythrilAnvil, (ItemID.Silk, 15), (ItemID.FallenStar, 20), (ItemID.SoulofLight, 10), (essence, 6));
		Make(ItemID.PhilosophersStone, TileID.CrystalBall, (ItemID.LifeCrystal, 3), (ItemID.SoulofLight, 12), (ItemID.SoulofNight, 12), (essence, 8));
		Make(ItemID.MoonCharm, TileID.CrystalBall, (ItemID.Silk, 8), (ItemID.SoulofNight, 15), (essence, 6));
		Make(ItemID.NeptunesShell, TileID.CrystalBall, (ItemID.Seashell, 10), (ItemID.SharkFin, 5), (ItemID.SoulofNight, 10), (essence, 6));
	}

	private static void AfterPlantera() {
		int anvil = TileID.MythrilAnvil;
		Make(ItemID.RifleScope, anvil, (ItemID.Lens, 10), (ItemID.SoulofSight, 10), (ItemID.Ectoplasm, 8));
		Make(ItemID.BlackBelt, anvil, (ItemID.Silk, 15), (ItemID.SoulofNight, 10), (ItemID.Ectoplasm, 8));
		Make(ItemID.Tabi, anvil, (ItemID.Silk, 15), (ItemID.SoulofFlight, 10), (ItemID.Ectoplasm, 8));
		Make(ItemID.PaladinsShield, anvil, (ItemID.HallowedBar, 12), (ItemID.SoulofMight, 10), (ItemID.Ectoplasm, 10));
		Make(ItemID.NecromanticScroll, anvil, (ItemID.SpookyWood, 100), (ItemID.Ectoplasm, 10));
		Make(ItemID.HerculesBeetle, anvil, (ItemID.ChlorophyteBar, 8), (ItemID.BeetleHusk, 6));
	}
}
