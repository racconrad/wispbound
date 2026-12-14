using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Common.Systems.Fae
{
	public static class FaeGrottoBuilder
	{
		public static Point Build(int cx, int cy, int rx, int ry, FaeGrottoVariant variant) {
			// Every grotto is stone, whatever grows in it.
			const ushort wall = WallID.GrassUnsafe, shellTile = TileID.Stone;
			int floorY = cy + Math.Max(4, ry / 2);
			float phase = WorldGen.genRand.NextFloat(MathHelper.TwoPi);

			for (int dx = -rx - 4; dx <= rx + 4; dx++) {
				for (int dy = -ry - 4; dy <= ry + 4; dy++) {
					int x = cx + dx;
					int y = cy + dy;
					if (!WorldGen.InWorld(x, y, 10)) continue;
					float angle = MathF.Atan2(dy, dx);
					float wobble = 1f + 0.08f * MathF.Sin(angle * 3f + phase) + 0.05f * MathF.Cos(angle * 5f - phase);
					float nx = dx / (rx * wobble);
					float ny = dy / (ry * wobble);
					float d = nx * nx + ny * ny;

					float ox = dx / ((rx + 3.5f) * wobble);
					float oy = dy / ((ry + 3.5f) * wobble);
					float od = ox * ox + oy * oy;

					Tile t = Main.tile[x, y];
					if (d < 1f && y < floorY) {
						t.ClearEverything();
						if (d < 0.88f) t.WallType = wall;
					}
					else if (od <= 1f) {
						t.LiquidAmount = 0;
						if (y >= floorY && d < 1.15f)
							SetSolid(t, ChooseLining(shellTile, true));
						else if (d >= 0.92f)
							SetSolid(t, ChooseLining(shellTile, d < 1.08f));
						if (d < 1.05f && t.WallType == WallID.None)
							t.WallType = wall;
					}
				}
			}

			FlattenCenter(cx, floorY, shellTile, wall);
			FaeGrottoTreasure.Bury(cx, cy, rx, ry, floorY);
			DecorateFloor(cx, cy, rx, ry, floorY, variant);
			PlaceCenterFeatures(cx, floorY, variant);
			Cave.GreenCaveWorld.Plant(cx, cy);
			return new Point(cx, floorY - 1);
		}

		private static void FlattenCenter(int cx, int floorY, ushort shellTile, ushort wall) {
			for (int x = cx - 10; x <= cx + 10; x++) {
				for (int y = floorY - 5; y < floorY; y++) {
					Main.tile[x, y].ClearEverything();
					Main.tile[x, y].WallType = wall;
				}
				for (int y = floorY; y <= floorY + 2; y++) {
					ushort block = y == floorY ? TileID.GreenMoss : shellTile;
					SetSolid(Main.tile[x, y], block);
				}
			}
		}

		private static void PlaceCenterFeatures(int cx, int floorY, FaeGrottoVariant variant) {
			WorldGen.PlaceObject(cx, floorY - 1, ModContent.TileType<FairyRingTile>(), mute: true);

			ushort chestTile = (ushort)ModContent.TileType<FaeChestTile>();
			int chestIdx = WorldGen.PlaceChest(cx + 6, floorY - 1, chestTile, false, 0);
			if (chestIdx < 0)
				chestIdx = WorldGen.PlaceChest(cx - 7, floorY - 1, chestTile, false, 0);
			if (chestIdx >= 0)
				FaeGrottoLoot.PopulateChest(chestIdx, variant);
		}

		private static void DecorateFloor(int cx, int cy, int rx, int ry, int floorY, FaeGrottoVariant variant) {
			for (int x = cx - rx + 4; x <= cx + rx - 4; x++) {
				if (Math.Abs(x - cx) <= 9) continue;
				if (!WorldGen.genRand.NextBool(3)) continue;

				int y = floorY - 1;
				if (y <= cy - ry + 2 || Main.tile[x, y].HasTile || Main.tile[x, y - 1].HasTile) continue;
				if (!Main.tile[x, y + 1].HasTile || !Main.tileSolid[Main.tile[x, y + 1].TileType]) continue;

				switch (variant) {
					case FaeGrottoVariant.Crystal:
						int cType = WorldGen.genRand.NextBool()
							? ModContent.TileType<FaeCrystalClusterTile>()
							: ModContent.TileType<FaeCrystalClusterSmallTile>();
						WorldGen.PlaceObject(x, y, cType, mute: true, style: WorldGen.genRand.Next(2));
						break;
					case FaeGrottoVariant.LanternCap:
						WorldGen.PlaceObject(x, y, ModContent.TileType<LanternCapTile>(), mute: true, style: WorldGen.genRand.Next(2));
						break;
					case FaeGrottoVariant.Blighted:
						WorldGen.PlaceObject(x, y, ModContent.TileType<BlightBloomTile>(), mute: true, style: WorldGen.genRand.Next(2));
						break;
					case FaeGrottoVariant.Amber:
						WorldGen.PlaceObject(x, y, ModContent.TileType<LanternCapTile>(), mute: true, style: WorldGen.genRand.Next(2));
						break;
					case FaeGrottoVariant.Moonmoss:
						if (WorldGen.genRand.NextBool(4))
							WorldGen.PlaceObject(x, y, ModContent.TileType<LanternCapTile>(), mute: true, style: WorldGen.genRand.Next(2));
						break;
				}
			}
		}

		// Every inner surface is moss; GreenCaveWorld.Plant then grows ferns, fungus and vines on it.
		private static ushort ChooseLining(ushort shell, bool innerEdge) => innerEdge ? TileID.GreenMoss : shell;

		private static void SetSolid(Tile t, ushort tileType) {
			t.HasTile = true;
			t.TileType = tileType;
			t.Slope = SlopeType.Solid;
			t.IsHalfBlock = false;
			t.LiquidAmount = 0;
		}
	}
}
