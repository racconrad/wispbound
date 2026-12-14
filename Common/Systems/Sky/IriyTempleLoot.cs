using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Sky;

using Wispbound.Content.Items.Weapons.Storm;
namespace Wispbound.Common.Systems.Sky
{
	public static class IriyTempleLoot
	{
		private const int SkywareChest = 13;

		// Slot 1 is the guardians' chest: it always holds the Crystal Egg.
		public static void Place(int x, int bottomY, int slot, bool staff) {
			int index = WorldGen.PlaceChest(x, bottomY, TileID.Containers, false, SkywareChest);
			if (index < 0 || index >= Main.maxChests) return;
			Chest chest = Main.chest[index];
			int next = 0;
			if (slot == 1) Add(chest, ref next, ModContent.ItemType<ChoralFeather>(), 1);
			Add(chest, ref next, slot switch {
				0 => ModContent.ItemType<DownfeatherCloak>(),
				1 => ModContent.ItemType<FulminantPlume>(),
				_ => ModContent.ItemType<IriyWings>(),
			}, 1);
			Add(chest, ref next, slot == 2 ? ModContent.ItemType<StaticTuningFork>() : ModContent.ItemType<ChoralPlume>(), slot == 2 ? 1 : WorldGen.genRand.Next(3, 7));
			if (staff) Add(chest, ref next, ModContent.ItemType<RaijuStaff>(), 1);
			Add(chest, ref next, ModContent.ItemType<StormShard>(), WorldGen.genRand.Next(5, 10));
			Add(chest, ref next, ItemID.FeatherfallPotion, WorldGen.genRand.Next(2, 4));
			Add(chest, ref next, ItemID.SoulofFlight, WorldGen.genRand.Next(4, 9));
			Add(chest, ref next, ItemID.GreaterHealingPotion, WorldGen.genRand.Next(3, 6));
			Add(chest, ref next, ItemID.GoldCoin, WorldGen.genRand.Next(4, 9));
			WorldStructure.Sync(x, bottomY - 1, 2, 2, index, SkywareChest);
		}

		private static void Add(Chest chest, ref int slot, int type, int stack) {
			if (slot >= chest.item.Length || type <= 0 || stack <= 0) return;
			chest.item[slot].SetDefaults(type);
			chest.item[slot].stack = stack;
			slot++;
		}
	}
}
