using System;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Temple;

/// <summary>A few flames, the old guardians and the greenery creeping into the sanctum.</summary>
internal static class TempleSanctumLights
{
	public static void Dress(Microsoft.Xna.Framework.Rectangle room) {
		int floor = room.Bottom, middle = room.Center.X;
		foreach (int side in new[] { -1, 1 }) {
			foreach ((int off, int item) in new[] { (24, ItemID.LihzahrdCandelabra), (28, ItemID.LihzahrdGuardianStatue),
				(39, ItemID.LihzahrdWatcherStatue), (48, ItemID.LihzahrdLamp) })
				TempleBrush.Put(middle + side * off, floor - 1, item);
		}
		// Growth creeping in from the corners.
		for (int x = room.X; x < room.Right; x++) {
			int edge = Math.Min(x - room.X, room.Right - 1 - x);
			if (edge >= 18 || Main.tile[x, floor - 1].HasTile)
				continue;
			TempleBrush.Brick(x, floor, TileID.Mud);
			WorldGen.PlaceTile(x, floor, TileID.JungleGrass, mute: true, forced: true);
			if (WorldGen.genRand.NextBool(2))
				WorldGen.PlaceTile(x, floor - 1, TileID.JunglePlants, mute: true, style: WorldGen.genRand.Next(8));
		}
	}
}
