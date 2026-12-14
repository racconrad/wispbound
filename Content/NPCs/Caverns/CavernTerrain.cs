using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Biomes;

namespace Wispbound.Content.NPCs.Caverns;

internal static class CavernTerrain
{
	internal static bool InZone(Player player) => player.ZoneRockLayerHeight
		&& !player.InModBiome<GeodeBiome>() && !player.InModBiome<HollowDeepBiome>() && !player.InModBiome<StormBiome>();

	internal static bool FindCeiling(Vector2 from, out Vector2 drop) {
		Point tile = from.ToTileCoordinates();
		for (int dy = 1; dy <= 25 && WorldGen.InWorld(tile.X, tile.Y - dy); dy++) {
			int y = tile.Y - dy;
			Tile ceiling = Main.tile[tile.X, y];
			if (!ceiling.HasUnactuatedTile || !Main.tileSolid[ceiling.TileType] || Main.tileSolidTop[ceiling.TileType])
				continue;

			drop = new Vector2(tile.X * 16 + 8, (y + 1) * 16 + 8);
			return !Collision.SolidCollision(drop - new Vector2(6), 12, 12);
		}
		drop = default;
		return false;
	}
}
