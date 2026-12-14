using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Items.Lost;

internal static class LostRelics
{
	public static int[] Rusted => [
		ModContent.ItemType<RustedBlade>(), ModContent.ItemType<RustedBow>(),
		ModContent.ItemType<RustedStaff>(), ModContent.ItemType<RustedLash>(),
	];
}

// The relics wait in their shrines, so no chest of a new world holds a sword still enchanted.
public class LostRelicChests : ModSystem
{
	public override void PostWorldGen() {
		foreach (Chest chest in Main.chest) {
			if (chest == null || chest.y < Main.worldSurface) continue;
			foreach (Item item in chest.item)
				if (item.type == ItemID.EnchantedSword) item.SetDefaults(ModContent.ItemType<RustedBlade>());
		}
	}
}

// The sword that shrines and crates give comes out rusted. A sword the player already owns is never touched.
public class RustedSwordDrop : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.EnchantedSword;

	public override void OnSpawn(Item item, IEntitySource source) {
		bool shrine = source is EntitySource_TileBreak broken && Main.tile[broken.TileCoords.X, broken.TileCoords.Y].TileType == TileID.LargePiles2;
		if (shrine || source is EntitySource_ItemOpen) item.SetDefaults(ModContent.ItemType<RustedBlade>());
	}
}

// Worlds already generated find them in fished crates.
public class RustedCrateLoot : GlobalItem
{
	public override bool AppliesToEntity(Item item, bool lateInstantiation) =>
		item.type is ItemID.IronCrate or ItemID.GoldenCrate or ItemID.IronCrateHard or ItemID.GoldenCrateHard;

	public override void ModifyItemLoot(Item item, ItemLoot itemLoot) =>
		itemLoot.Add(ItemDropRule.OneFromOptions(8, LostRelics.Rusted));
}
