using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>
/// A biome vault: torches and a touch of its biome over dungeon walls. The biome blocks stay far below the number
/// that would turn the room into that biome.
/// </summary>
internal static class BiomeVaultLooks
{
	public static void Dress(AnnexBrush brush, Rectangle room, RoomKind kind, ushort chestType, int style, Item[] loot) {
		int floor = room.Bottom, middle = room.Center.X;
		bool crimson = kind == RoomKind.EvilVault && WorldGen.crimson;
		(byte paint, ushort block, int torch, int pot) = kind switch {
			RoomKind.JungleVault => (PaintID.GreenPaint, TileID.Mud, ItemID.JungleTorch, 7),
			RoomKind.EvilVault when crimson => (PaintID.RedPaint, TileID.Crimstone, ItemID.CrimsonTorch, 22),
			RoomKind.EvilVault => (PaintID.PurplePaint, TileID.Ebonstone, ItemID.CorruptTorch, 16),
			RoomKind.HallowVault => (PaintID.PinkPaint, TileID.Pearlstone, ItemID.HallowedTorch, 1),
			RoomKind.FrozenVault => (PaintID.SkyBluePaint, TileID.IceBlock, ItemID.IceTorch, 4),
			_ => (PaintID.YellowPaint, TileID.SandstoneBrick, ItemID.DesertTorch, 34),
		};
		brush.Vault(room, 5);
		brush.Paint(new Rectangle(middle - 7, room.Y + 3, 14, room.Height - 3), paint);
		// Growths of the biome: patches underfoot and in the roof.
		for (int x = room.X + 1; x < room.Right - 1; x++) {
			if ((x - room.X) % 8 < 3) {
				brush.Solid(x, floor, block);
				if (kind == RoomKind.JungleVault) {
					WorldGen.PlaceTile(x, floor, TileID.JungleGrass, mute: true, forced: true);
					WorldGen.PlaceTile(x, floor - 1, TileID.JunglePlants, mute: true, style: x % 8);
				}
			}
			if ((x - room.X) % 9 == 4)
				for (int y = room.Y + 4; y < room.Y + 5 + x % 3; y++)
					brush.Solid(x, y, kind == RoomKind.JungleVault ? TileID.VineRope : block);
		}
		foreach (int x in new[] { room.X + 2, middle - 6, middle + 5, room.Right - 3 })
			for (int y = floor - 4; y > floor - 11; y -= 6)
				brush.Put(x, y, torch);
		for (int x = room.X + 3; x < room.Right - 4; x += 6)
			WorldGen.PlacePot(x, floor - 1, TileID.Pots, pot);
		// The chest on its step.
		for (int x = middle - 4; x < middle + 4; x++)
			for (int y = floor - 4; y < floor; y++)
				brush.Air(x, y);
		brush.Fill(middle - 4, floor - 1, 8, 1, brush.Brick);
		int index = WorldGen.PlaceChest(middle - 1, floor - 2, chestType, false, style);
		if (index >= 0)
			for (int i = 0; i < loot.Length; i++)
				Main.chest[index].item[i] = loot[i].Clone();
	}
}
