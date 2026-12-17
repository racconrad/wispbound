using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace Wispbound.Common.Fishing;

// What a fished miniboss leaves: crates, coin, a life crystal and one treasure that fits where it came from.
internal static class FishingReward
{
	public static void Drop(NPC npc) {
		IEntitySource source = npc.GetSource_Loot();
		void Give(int item, int count = 1) => Item.NewItem(source, npc.Hitbox, item, count);
		bool hard = Main.hardMode;
		Give(hard ? ItemID.GoldenCrateHard : ItemID.IronCrate, 3);
		Give(hard ? ItemID.GoldenCrateHard : ItemID.GoldenCrate);
		Give(ItemID.GoldCoin, hard ? 10 : 2);
		Give(ItemID.LifeCrystal);
		Give(ItemID.MasterBait, 5);
		int[] treasure = npc.type switch {
			NPCID.Zombie => [ItemID.SailfishBoots, ItemID.TsunamiInABottle, ItemID.Extractinator],
			NPCID.Crab => [ItemID.WaterWalkingBoots, ItemID.Flipper, ItemID.Trident],
			NPCID.IceSlime => [ItemID.IceSkates, ItemID.BlizzardinaBottle, ItemID.IceBoomerang],
			NPCID.GiantShelly => [ItemID.LuckyHorseshoe, ItemID.CloudinaBottle, ItemID.MagicMirror],
			// The angler's own prizes, without the errands.
			_ => [ItemID.HighTestFishingLine, ItemID.AnglerEarring, ItemID.TackleBox],
		};
		Give(treasure[Main.rand.Next(treasure.Length)]);
	}
}
