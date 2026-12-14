using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Temple;

namespace Wispbound.Common.Systems.Temple;

internal static partial class TempleChambers
{
	private static void Dress(RoomKind kind, Rectangle room) {
		int floor = room.Bottom, middle = room.Center.X, chestFloor = floor;
		switch (kind) {
			case RoomKind.SunShrine or RoomKind.SunKeyHoard:
				Disc(middle, room.Y + 4, ItemID.YellowStainedGlass, 0);
				TempleBrush.Put(middle - 6, floor - 1, ItemID.LihzahrdCandelabra);
				break;
			case RoomKind.MoonKeyHoard:
				Disc(middle, room.Y + 4, ItemID.BlueStainedGlass, 3);
				TempleBrush.Put(middle - 6, floor - 1, ItemID.LihzahrdLamp);
				break;
			case RoomKind.Offering:
				for (int x = room.X + 4; x < room.Right - 4; x++)
					if (Floored(x, floor))
						TempleBrush.Brick(x, floor - 1, TileID.WoodenSpikes);
				TempleBrush.Put(room.X + 2, floor - 1, ItemID.LihzahrdStatue);
				TempleBrush.Put(room.Right - 3, floor - 1, ItemID.LihzahrdGuardianStatue);
				chestFloor = room.Bottom - 6;
				break;
			case RoomKind.Vault:
				for (int x = room.X + 1; x < room.Right - 1; x++)
					if ((x - middle) is < -2 or > 3 && Floored(x, floor))
						TempleBrush.Brick(x, floor - 1, TileID.GoldCoinPile);
				break;
			case RoomKind.Workshop:
				TempleBrush.Put(room.X + 3, floor - 1, ItemID.LihzahrdFurnace);
				TempleBrush.Put(room.Right - 4, floor - 1, ItemID.LihzahrdTable);
				break;
			case RoomKind.Prison:
				for (int x = room.X + 2; x < room.Right - 2; x += 4)
					for (int y = room.Y; y < room.Y + 4 + x % 3; y++)
						TempleBrush.Brick(x, y, TileID.Chain);
				Pair(room, floor, ItemID.LihzahrdWatcherStatue);
				break;
			case RoomKind.Garden:
				for (int x = room.X; x < room.Right; x++) {
					if (Floored(x, floor)) {
						TempleBrush.Brick(x, floor, TileID.Mud);
						WorldGen.PlaceTile(x, floor, TileID.JungleGrass, mute: true, forced: true);
					}
					for (int y = room.Y; y < room.Y + 2 + x % 5; y++)
						TempleBrush.Brick(x, y, TileID.VineRope);
				}
				break;
		}
		(int item, int min, int max)[] prize = kind switch {
			RoomKind.SunKeyHoard => [(ModContent.ItemType<SunKey>(), 1, 1), (ItemID.LifeforcePotion, 2, 3)],
			RoomKind.MoonKeyHoard => [(ModContent.ItemType<MoonKey>(), 1, 1), (ItemID.WrathPotion, 2, 3)],
			RoomKind.SunShrine => [(ItemID.LunarTabletFragment, 4, 8), (ItemID.LihzahrdPowerCell, 1, 1)],
			RoomKind.Offering => [(ItemID.LihzahrdPowerCell, 2, 3), (ItemID.LifeforcePotion, 3, 5)],
			RoomKind.Vault => [(ItemID.GoldCoin, 30, 50), (ItemID.LunarTabletFragment, 2, 4)],
			RoomKind.Workshop => [(ItemID.LihzahrdFurnace, 1, 1), (ModContent.ItemType<SpiritEssence>(), 10, 16)],
			RoomKind.Prison => [(ItemID.EndurancePotion, 3, 5), (ItemID.RagePotion, 3, 5)],
			_ => [(ItemID.ChlorophyteBar, 6, 12), (ItemID.WrathPotion, 3, 5)],
		};
		StructureChest.Place(middle - 1, chestFloor, StructureChest.Lihzahrd,
			[.. prize, (ItemID.GreaterHealingPotion, 4, 8), (ItemID.GoldCoin, 8, 15)]);
	}

	// False over the shaft of a doorway, which nothing may cover.
	private static bool Floored(int x, int floor) =>
		Main.tile[x, floor].HasTile && Main.tile[x, floor].TileType == TileID.LihzahrdBrick;

	// A disc of coloured glass; a bite out of it makes the crescent.
	private static void Disc(int centerX, int centerY, int glass, int bite) {
		ushort wall = (ushort)ContentSamples.ItemsByType[glass].createWall;
		for (int x = -4; x <= 4; x++)
			for (int y = -4; y <= 4; y++)
				if (x * x + y * y <= 18 && (bite == 0 || (x - bite) * (x - bite) + y * y > 14)) {
					Tile tile = Main.tile[centerX + x, centerY + y];
					tile.WallType = wall;
				}
	}

	private static void Pair(Rectangle room, int floor, int item) {
		TempleBrush.Put(room.Center.X - 6, floor - 1, item);
		TempleBrush.Put(room.Center.X + 5, floor - 1, item);
	}
}
