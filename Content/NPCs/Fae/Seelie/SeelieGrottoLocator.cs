using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Fae.Seelie;

// Locates fae grottoes without a compile-time link to section A's folders.
public static class SeelieGrottoLocator
{
	private static PropertyInfo _centersProp;
	private static bool _checkedSystem;

	public static bool TryFindNearestGrotto(Point tilePos, int maxTiles, out Point nearest) {
		nearest = Point.Zero;
		long bestSq = (long)maxTiles * maxTiles;
		bool found = false;

		if (TryGetSystemCenters(out IReadOnlyList<Point> centers)) {
			for (int i = 0; i < centers.Count; i++) {
				Point c = centers[i];
				long dx = c.X - tilePos.X;
				long dy = c.Y - tilePos.Y;
				long dSq = dx * dx + dy * dy;
				if (dSq <= bestSq) {
					bestSq = dSq;
					nearest = c;
					found = true;
				}
			}
			if (found)
				return true;
		}

		if (ModContent.TryFind("Wispbound", "FaeChestTile", out ModTile chestTile)) {
			int tileType = chestTile.Type;
			for (int i = 0; i < Main.maxChests; i++) {
				Chest chest = Main.chest[i];
				if (chest == null || !WorldGen.InWorld(chest.x, chest.y))
					continue;
				Tile t = Main.tile[chest.x, chest.y];
				if (!t.HasTile || t.TileType != tileType)
					continue;
				long dx = chest.x - tilePos.X;
				long dy = chest.y - tilePos.Y;
				long dSq = dx * dx + dy * dy;
				if (dSq <= bestSq) {
					bestSq = dSq;
					nearest = new Point(chest.x, chest.y);
					found = true;
				}
			}
		}

		return found;
	}

	private static bool TryGetSystemCenters(out IReadOnlyList<Point> centers) {
		centers = null;
		if (!_checkedSystem) {
			_checkedSystem = true;
			if (ModContent.TryFind("Wispbound", "FaeGrottoSystem", out ModSystem sys))
				_centersProp = sys.GetType().GetProperty("GrottoCenters", BindingFlags.Public | BindingFlags.Static);
		}
		if (_centersProp?.GetValue(null) is IReadOnlyList<Point> list && list.Count > 0) {
			centers = list;
			return true;
		}
		return false;
	}
}
