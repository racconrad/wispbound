using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Placeable.Fae.Trinkets;

namespace Wispbound.Common.Systems.Fae
{
	public static class FaeGrottoLoot
	{
		// Rank I gear only; higher ranks are crafted.
		private static readonly string[] GearIds = [
			"HauntForm", "SporeForm", "ShardForm", "StaticForm", "VoidForm",
			"VanguardLens", "MarksmanLens", "ArcanistLens", "ShepherdLens",
		];

		private static readonly int[] UtilityPotions = [
			ItemID.ShinePotion, ItemID.SpelunkerPotion, ItemID.SwiftnessPotion,
			ItemID.RegenerationPotion, ItemID.NightOwlPotion, ItemID.RecallPotion,
		];

		public static void PopulateChest(int chestIndex, FaeGrottoVariant variant) {
			if (chestIndex < 0 || chestIndex >= Main.maxChests || Main.chest[chestIndex] == null)
				return;

			Chest chest = Main.chest[chestIndex];
			int slot = 0;

			AddItem(chest, ref slot, VariantTrinket(variant), 1);

			int gearCount = WorldGen.genRand.Next(1, 3);
			int firstIdx = WorldGen.genRand.Next(GearIds.Length);
			TryAddGear(chest, ref slot, GearIds[firstIdx]);
			if (gearCount > 1) {
				int secondIdx = (firstIdx + WorldGen.genRand.Next(1, GearIds.Length)) % GearIds.Length;
				TryAddGear(chest, ref slot, GearIds[secondIdx]);
			}

			AddItem(chest, ref slot, ItemID.HealingPotion, WorldGen.genRand.Next(2, 5));
			AddItem(chest, ref slot, UtilityPotions[WorldGen.genRand.Next(UtilityPotions.Length)], WorldGen.genRand.Next(1, 3));
			AddItem(chest, ref slot, ItemID.Glowstick, WorldGen.genRand.Next(8, 15));

			if (WorldGen.genRand.NextBool(3))
				AddItem(chest, ref slot, ItemID.GoldCoin, WorldGen.genRand.Next(1, 3));
			else
				AddItem(chest, ref slot, ItemID.SilverCoin, WorldGen.genRand.Next(35, 76));
		}

		private static int VariantTrinket(FaeGrottoVariant variant) => variant switch {
			FaeGrottoVariant.Crystal => ModContent.ItemType<ChimeShard>(),
			FaeGrottoVariant.LanternCap => ModContent.ItemType<CapglowCharm>(),
			FaeGrottoVariant.Moonmoss => ModContent.ItemType<MoonmossLocket>(),
			FaeGrottoVariant.Amber => ModContent.ItemType<AmberAmulet>(),
			FaeGrottoVariant.Blighted => ModContent.ItemType<BlightWard>(),
			_ => ModContent.ItemType<MoonmossLocket>(),
		};

		private static void TryAddGear(Chest chest, ref int slot, string id) {
			if (ModContent.TryFind<ModItem>("Wispbound", id + "1", out ModItem frag))
				AddItem(chest, ref slot, frag.Type, 1);
		}

		private static void AddItem(Chest chest, ref int slot, int itemType, int stack) {
			if (slot >= chest.item.Length || itemType <= 0 || stack <= 0) return;
			chest.item[slot].SetDefaults(itemType);
			chest.item[slot].stack = Math.Min(stack, chest.item[slot].maxStack);
			slot++;
		}
	}
}
