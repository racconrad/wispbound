using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Mire;

// What fills the carved dome: living roots across it, floating mud islands, rich mahogany ledges, then grass, vines, plants and torches.
internal static class MireDecor
{
	private static Tile At(Point centre, int dx, int dy) => Main.tile[centre.X + dx, centre.Y + dy];

	private static void Put(Tile tile, int type) {
		tile.HasTile = true;
		tile.TileType = (ushort)type;
		tile.Slope = SlopeType.Solid;
		tile.IsHalfBlock = false;
		tile.LiquidAmount = 0;
	}

	// Two or three thick living mahogany roots from one side of the rim down to the other, bowed like a hanging branch.
	public static void Roots(Point centre, int r, float a, float b) {
		var rand = WorldGen.genRand;
		for (int k = 0; k < (r >= 75 ? 3 : 2); k++) {
			float side = k % 2 == 0 ? 1f : -1f;
			Vector2 from = RimPoint(r, -MathF.PI * rand.NextFloat(0.62f, 0.88f), side, a, b), to = RimPoint(r, MathF.PI * rand.NextFloat(0.08f, 0.22f), side, a, b);
			Vector2 dir = to - from, bow = new Vector2(-dir.Y, dir.X) * rand.NextFloat(0.12f, 0.2f) * (rand.NextBool() ? 1f : -1f);
			Vector2 control = (from + to) / 2f + bow;
			for (float t = 0f, step = 0.5f / dir.Length(); t <= 1f; t += step) {
				Vector2 p = Vector2.Lerp(Vector2.Lerp(from, control, t), Vector2.Lerp(control, to, t), t);
				for (int i = 0; i < 4; i++) {
					int dx = (int)p.X + i % 2, dy = (int)p.Y + i / 2;
					if (!MireShape.Inside(r, dx, dy, a, b, 1)) continue;
					Tile tile = At(centre, dx, dy);
					if (!tile.HasTile || tile.TileType == TileID.Mud) Put(tile, TileID.LivingMahogany);
				}
			}
		}
	}

	// A point just inside the rim in the given direction, mirrored when side is -1.
	private static Vector2 RimPoint(int r, float angle, float side, float a, float b) {
		Vector2 dir = new(MathF.Cos(angle) * side, MathF.Sin(angle));
		return dir * MireShape.Rim(r, (int)(dir.X * 1000f), (int)(dir.Y * 1000f), a, b) * 0.97f;
	}

	// Lens-shaped mud islands in the air, flat on top, at different heights.
	public static void Islands(Point centre, int r) {
		var rand = WorldGen.genRand;
		int wanted = rand.Next(3, 7), top = -(int)(r * 0.62f), bottom = MireShape.WaterLine(r) - 34;
		var made = new List<Rectangle>();
		for (int attempt = 0; attempt < 200 && made.Count < wanted; attempt++) {
			int width = rand.Next(8, 21), depth = rand.Next(3, 5), x = rand.Next(-(int)(r * 0.62f), (int)(r * 0.62f)), y = rand.Next(top, bottom + 1);
			Rectangle box = new(x - width / 2 - 3, y - 6, width + 6, depth + 12);
			float edge = r * 0.88f;
			bool inside = true;
			foreach (Point corner in new[] { box.Location, new Point(box.Right, box.Top), new Point(box.Left, box.Bottom), new Point(box.Right, box.Bottom) })
				inside &= corner.X * corner.X + corner.Y * corner.Y <= edge * edge;
			if (!inside || made.Exists(m => m.Intersects(box))) continue;
			made.Add(box);
			for (int i = -width / 2; i <= width / 2; i++) {
				double fall = 1.0 - Math.Pow(2.0 * i / width, 2);
				for (int j = 0, height = (int)Math.Ceiling(depth * Math.Sqrt(Math.Max(0.0, fall))); j <= height; j++) {
					Tile tile = At(centre, x + i, y + j);
					if (!tile.HasTile) Put(tile, TileID.Mud);
				}
			}
		}
	}

	// Rich mahogany ledges in short runs at three heights, offset from each other so every one can be reached from the next.
	public static void Ledges(Point centre, int r) {
		var rand = WorldGen.genRand;
		foreach (int row in MireShape.PlatformRows(r)) {
			int extent = (int)Math.Sqrt(Math.Max(0.0, Math.Pow(r * 0.88, 2) - row * row));
			for (int dx = -extent + rand.Next(0, 10); dx < extent - 8; dx += rand.Next(8, 17) + rand.Next(8, 15))
				for (int i = 0, length = rand.Next(8, 17); i < length && dx + i < extent; i++)
					if (!At(centre, dx + i, row).HasTile && !At(centre, dx + i, row - 1).HasTile)
						WorldGen.PlaceTile(centre.X + dx + i, centre.Y + row, TileID.Platforms, true, true, -1, 2);
		}
	}

	// Jungle grass on every mud surface that meets dry air, vines under the ceilings, plants and a few torches on the floors.
	public static void Dress(Point centre, int r, float a, float b) {
		var rand = WorldGen.genRand;
		int reach = MireShape.Reach(r), torch = ContentSamples.ItemsByType[ItemID.JungleTorch].placeStyle;
		for (int dx = -reach; dx <= reach; dx++)
			for (int dy = -reach; dy <= reach; dy++) {
				if (!MireShape.Inside(r, dx, dy, a, b, 3)) continue;
				Tile tile = At(centre, dx, dy), above = At(centre, dx, dy - 1), below = At(centre, dx, dy + 1);
				if (!tile.HasTile || tile.TileType != TileID.Mud) continue;
				bool floor = !above.HasTile && above.LiquidAmount == 0, ceiling = !below.HasTile && below.LiquidAmount == 0;
				if (!floor && !ceiling) continue;
				tile.TileType = TileID.JungleGrass;
				int x = centre.X + dx, y = centre.Y + dy;
				if (floor && rand.NextBool(22)) WorldGen.PlaceTile(x, y - 1, TileID.Torches, true, false, -1, torch);
				else if (floor && rand.NextBool(3)) WorldGen.PlaceTile(x, y - 1, TileID.JunglePlants, true, false, -1, rand.Next(8));
				if (ceiling && rand.NextBool(2))
					for (int j = y + 1, end = y + rand.Next(3, 12); j < end && !Main.tile[x, j].HasTile && Main.tile[x, j].LiquidAmount == 0; j++)
						WorldGen.PlaceTile(x, j, TileID.JungleVines, true, true);
			}
	}
}
