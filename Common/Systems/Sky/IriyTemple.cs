using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Sky;

// A temple of vanilla sky-island blocks, still standing with a few parts missing, raised in a clear patch of sky when Hardmode starts. One of four plans
// (IriyTempleLayouts) is picked per world; every cell comes from hashed noise, so a plan can be previewed without the game.
public static class IriyTemple
{
	public const int Width = 56, Height = 44;
	private enum Kind : byte { Empty, Sun, Cloud, Rain, Glass, Crystal }

	public static bool TryBuild() {
		for (int attempt = 0; attempt < 600; attempt++) {
			int ox = WorldGen.genRand.Next((int)(Main.maxTilesX * 0.12), (int)(Main.maxTilesX * 0.88) - Width);
			int oy = WorldGen.genRand.Next(70, Math.Max(72, (int)(Main.worldSurface * 0.3)));
			// Wide margin so it never touches another island or structure.
			if (!Clear(new Rectangle(ox - 30, oy - 20, Width + 60, Height + 40))) continue;
			Build(ox, oy, IriyTempleLayouts.All[WorldGen.genRand.Next(IriyTempleLayouts.All.Length)]);
			IriySystem.TempleBounds = new Rectangle(ox, oy, Width, Height);
			return true;
		}
		return false;
	}

	internal static bool Clear(Rectangle area) {
		if (!WorldGen.InWorld(area.Left, area.Top, 20) || !WorldGen.InWorld(area.Right, area.Bottom, 20)) return false;
		for (int x = area.Left; x < area.Right; x += 2)
			for (int y = area.Top; y < area.Bottom; y += 2)
				if (Main.tile[x, y].HasTile || Main.tile[x, y].LiquidAmount > 0 || Main.wallDungeon[Main.tile[x, y].WallType]) return false;
		return true;
	}

	private static double Noise(int x, int y, int s) {
		uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)s * 2147483647u;
		h = (h ^ (h >> 13)) * 1274126177u;
		h ^= h >> 16;
		return (h & 0xFFFF) / 65536.0;
	}

	private static bool InOuter(Ring r, int x, int y) => Math.Pow(x - r.Cx, 2) + Math.Pow(y - r.Cy, 2) <= r.R * r.R;
	private static bool InInner(Ring r, int x, int y) => Math.Pow(x - r.Ix, 2) + Math.Pow(y - r.Iy, 2) <= r.Ir * r.Ir;
	private static bool Hollow(TemplePlan plan, int x, int y) {
		foreach (Ring r in plan.Rings)
			if (InOuter(r, x, y) && InInner(r, x, y)) return true;
		return false;
	}

	private static void Layout(TemplePlan plan, Kind[,] g, bool[,] wall) {
		var owner = new Ring[Width, Height];
		for (int x = 0; x < Width; x++) {
			for (int y = 0; y < Height; y++) {
				Ring body = null;
				foreach (Ring r in plan.Rings)
					if (InOuter(r, x, y) && !InInner(r, x, y)) { body = r; break; }
				if (body == null) {
					if (Hollow(plan, x, y)) wall[x, y] = Noise(x, y, 9) < 0.96;
					continue;
				}
				double angle = Math.Atan2(y - body.Cy, x - body.Cx);
				bool gap = false;
				foreach (var (from, to) in body.Breaks) gap |= angle >= from && angle <= to;
				if (gap) continue;
				double surface = Math.Min(body.R - Math.Sqrt(Math.Pow(x - body.Cx, 2) + Math.Pow(y - body.Cy, 2)),
					Math.Sqrt(Math.Pow(x - body.Ix, 2) + Math.Pow(y - body.Iy, 2)) - body.Ir);
				// Only the outer skin is chipped: the body stands whole and the wedge breaks are the missing parts.
				if (Noise(x, y, 1) < 0.02 + 0.3 * Math.Max(0.0, 1.0 - surface / 1.2)) continue;
				g[x, y] = Kind.Sun;
				owner[x, y] = body;
			}
		}
		bool Has(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height && g[x, y] != Kind.Empty;
		for (int x = 0; x < Width; x++)
			for (int y = 0; y < Height; y++)
				if (Has(x, y) && !(Has(x - 1, y) || Has(x + 1, y) || Has(x, y - 1) || Has(x, y + 1))) g[x, y] = Kind.Empty;

		foreach (var (ix, iy, r) in plan.Islets)
			for (int dx = -r; dx <= r; dx++)
				for (int dy = 0; dy < 2; dy++)
					if (Math.Abs(dx) + dy * 2 <= r + 1 && Noise(ix + dx, iy + dy, 2) > 0.15) g[ix + dx, iy + dy] = dy == 0 ? Kind.Sun : Kind.Cloud;

		for (int i = 0; i < plan.Floors.Length; i++) {
			FloorPlan f = plan.Floors[i];
			for (int x = f.X0; x < f.X1; x++) {
				if (Noise(x, f.Row, 3 + i) <= f.Threshold * 0.3 || (f.Bounded && !Hollow(plan, x, f.Row))) continue;
				g[x, f.Row] = Kind.Sun;
				if (!f.Under) continue;
				if (Noise(x, f.Row, 4) < 0.55) g[x, f.Row + 1] = Kind.Cloud;
				if (Noise(x, f.Row, 5) < 0.25) g[x, f.Row + 2] = Kind.Rain;
			}
		}

		foreach (var (px, baseY, top) in plan.Pillars) {
			for (int y = baseY - top; y < baseY; y++)
				if (Noise(px, y, 8) > 0.03 || y > baseY - 3) g[px, y] = Kind.Sun;
			g[px, baseY - top] = Kind.Crystal;
		}

		for (int x = 0; x < Width; x++) {
			for (int y = 0; y < Height - 5; y++) {
				if (g[x, y] != Kind.Sun || g[x, y + 1] != Kind.Empty || !Hollow(plan, x, y + 1) || Noise(x, y, 10) >= 0.14) continue;
				int length = (int)(Noise(x, y, 11) * 4) + 1;
				for (int k = 1; k <= length && g[x, y + k] == Kind.Empty; k++) g[x, y + k] = Kind.Crystal;
			}
		}

		for (int x = 0; x < Width; x++) {
			for (int y = 0; y < Height; y++) {
				Ring r = owner[x, y];
				if (g[x, y] != Kind.Sun || r == null) continue;
				if (Math.Abs(Math.Sqrt(Math.Pow(x - r.Cx, 2) + Math.Pow(y - r.Cy, 2)) - r.R * 0.72) < 0.6) g[x, y] = Kind.Glass;
				else if ((x + y) % 5 == 0 && Math.Sqrt(Math.Pow(x - r.Ix, 2) + Math.Pow(y - r.Iy, 2)) < r.Ir + 2.5) g[x, y] = Kind.Crystal;
			}
		}

		for (int x = 0; x < Width; x++)
			for (int y = 1; y < Height - 1; y++)
				if (g[x, y] == Kind.Empty && g[x, y + 1] == Kind.Sun && Noise(x, y, 12) < 0.07 && Array.Exists(plan.Floors, f => f.Row == y + 1))
					g[x, y] = Noise(x, y, 13) < 0.4 ? Kind.Glass : Kind.Sun;

		foreach (var (bx, by, rx, ry) in plan.Banks)
			for (int dx = -rx; dx <= rx; dx++)
				for (int dy = -ry; dy <= ry; dy++) {
					int x = bx + dx, y = by + dy;
					if (Math.Pow(dx / (double)rx, 2) + Math.Pow(dy / (double)ry, 2) <= 1 && Noise(x, y, 14) > 0.2 && g[x, y] == Kind.Empty)
						g[x, y] = dy == ry && Noise(x, y, 15) < 0.35 ? Kind.Rain : Kind.Cloud;
				}

		foreach (var (cx, cy) in plan.Chests) {
			for (int x = cx - 1; x < cx + 3; x++) {
				for (int y = cy - 2; y < cy + 2; y++) g[x, y] = Kind.Empty;
				g[x, cy + 2] = Kind.Sun;
			}
		}
	}

	private static void Build(int ox, int oy, TemplePlan plan) {
		var grid = new Kind[Width, Height];
		var wall = new bool[Width, Height];
		Layout(plan, grid, wall);
		for (int x = 0; x < Width; x++) {
			for (int y = 0; y < Height; y++) {
				Tile tile = Main.tile[ox + x, oy + y];
				if (wall[x, y]) tile.WallType = WallID.Glass;
				ushort type = grid[x, y] switch {
					Kind.Sun => TileID.Sunplate,
					Kind.Cloud => TileID.Cloud,
					Kind.Rain => TileID.RainCloud,
					Kind.Glass => TileID.Glass,
					Kind.Crystal => TileID.CrystalBlock,
					_ => (ushort)0,
				};
				if (grid[x, y] == Kind.Empty) continue;
				tile.HasTile = true; tile.TileType = type; tile.Slope = SlopeType.Solid; tile.IsHalfBlock = false;
			}
		}
		WorldGen.RangeFrame(ox, oy, ox + Width, oy + Height);
		// One chest always holds the raiju staff, the others by chance.
		int staffChest = WorldGen.genRand.Next(plan.Chests.Length);
		for (int i = 0; i < plan.Chests.Length; i++)
			IriyTempleLoot.Place(ox + plan.Chests[i].X, oy + plan.Chests[i].Y + 1, i,
				i == staffChest || WorldGen.genRand.NextBool(4));
		if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, ox, oy, Width, Height);
	}
}
