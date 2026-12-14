using System;
using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Weapons.Corruption;
using Wispbound.Content.Items.Weapons.Crimson;
using Wispbound.Content.Items.Weapons.Desert;
using Wispbound.Content.Items.Weapons.Forest;
using Wispbound.Content.Items.Weapons.Mire;
using Wispbound.Content.Items.Weapons.Mushroom;
using Wispbound.Content.Items.Weapons.Ocean;
using Wispbound.Content.Items.Weapons.Snow;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.Items.Weapons.Storm;

namespace Wispbound.Common.Systems;

// Weapons found in the world: in the chests of their place, or in crates fished up.
internal static class BiomeWeapons
{
	// Chance and CrateChance are "one in N"; Styles null means any style of that chest tile.
	internal readonly record struct Find(int Item, ushort Tile, int[] Styles, int[] Crates, int Chance = 4,
		int CrateChance = 6, Func<Chest, bool> Where = null);

	internal static Find[] Chests => [
		new(ModContent.ItemType<MirageBow>(), TileID.Containers2, [10], [ItemID.OasisCrate, ItemID.OasisCrateHard]),
		// Rich mahogany and ivy chests are the jungle's.
		new(ModContent.ItemType<StrayingSickle>(), TileID.Containers, [8, 10], [ItemID.JungleFishingCrate, ItemID.JungleFishingCrateHard]),
		new(ModContent.ItemType<TideLadle>(), TileID.Containers, [17], [ItemID.OceanCrate, ItemID.OceanCrateHard]),
		new(ModContent.ItemType<SnowMaidenStaff>(), TileID.Containers, [11], [ItemID.FrozenCrate, ItemID.FrozenCrateHard]),
		new(ModContent.ItemType<SerpentCoilTome>(), TileID.Containers, [8, 10], [ItemID.JungleFishingCrate, ItemID.JungleFishingCrateHard]),
		// Locked golden chests standing on dungeon walls.
		new(ModContent.ItemType<UpirSaber>(), TileID.Containers, [2], [ItemID.DungeonFishingCrate, ItemID.DungeonFishingCrateHard],
			Where: chest => Main.wallDungeon[Main.tile[chest.x, chest.y].WallType]),
		new(ModContent.ItemType<SporeRingBow>(), TileID.Containers, null, [], Chance: 3, Where: InMushrooms),
		// Living wood chests, inside the giant trees. Wooden crates are common, so the odds are long.
		new(ModContent.ItemType<MillwheelRod>(), TileID.Containers, [12], [ItemID.WoodenCrate, ItemID.WoodenCrateHard], CrateChance: 20),
	];

	private static bool InMushrooms(Chest chest) {
		int growth = 0;
		for (int x = chest.x - 30; x <= chest.x + 30; x += 2)
			for (int y = chest.y - 20; y <= chest.y + 20; y += 2)
				if (WorldGen.InWorld(x, y) && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.MushroomGrass)
					growth++;
		return growth >= 8;
	}
}

public class BiomeWeaponChests : ModSystem
{
	// The first matching chest always holds its weapon, the rest by chance.
	public override void PostWorldGen() {
		foreach (var find in BiomeWeapons.Chests) {
			int placed = 0;
			foreach (Chest chest in Main.chest) {
				if (chest == null) continue;
				Tile tile = Main.tile[chest.x, chest.y];
				if (tile.TileType != find.Tile || find.Styles != null && !find.Styles.Contains(tile.TileFrameX / 36)
					|| find.Where != null && !find.Where(chest) || placed > 0 && !WorldGen.genRand.NextBool(find.Chance)) continue;
				int slot = Array.FindIndex(chest.item, item => item.IsAir);
				if (slot < 0) continue;
				chest.item[slot].SetDefaults(find.Item);
				placed++;
			}
			Mod.Logger.Info($"Structures, {ItemLoader.GetItem(find.Item).Name} chests: {placed}");
		}
	}
}

// Worlds already generated find them by fishing.
public class BiomeWeaponCrates : GlobalItem
{
	public override void ModifyItemLoot(Item item, ItemLoot itemLoot) {
		foreach (var find in BiomeWeapons.Chests)
			if (find.Crates.Contains(item.type)) itemLoot.Add(ItemDropRule.Common(find.Item, find.CrateChance));
		// The sluice hook only comes out of the water.
		if (item.type is ItemID.IronCrate or ItemID.IronCrateHard)
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SluiceHook>(), 8));
		if (item.type is ItemID.WoodenCrate or ItemID.WoodenCrateHard)
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SluiceHook>(), 20));
		// The tome sits on dungeon shelves, not in chests.
		if (item.type is ItemID.DungeonFishingCrate or ItemID.DungeonFishingCrateHard)
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<EvilEyeTome>(), 6));
		// Temples already built keep their chests; hardmode sky crates give the staff there.
		if (item.type == ItemID.FloatingIslandFishingCrateHard)
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<RaijuStaff>(), 8));
	}
}
