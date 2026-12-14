using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Systems.Shrines;

namespace Wispbound.Content.Items.Lost;

// New worlds get a shrine per relic. Worlds made before get bare plinths in the caverns, filling only empty air over
// natural ground, so nothing built is ever touched.
public class RelicPedestalWorld : ModSystem
{
	private bool placed;

	public override void ClearWorld() => placed = false;

	public override void SaveWorldData(TagCompound tag) {
		if (placed) tag["relicPedestals"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => placed = tag.GetBool("relicPedestals");

	public override void PostWorldGen() {
		placed = true;
		RelicShrines.Raise(Mod);
	}

	// Worlds made before them get them the first time they load.
	public override void PostUpdateWorld() {
		if (!placed && Main.netMode != NetmodeID.MultiplayerClient) Place();
	}

	private void Place() {
		placed = true;
		int type = ModContent.TileType<RelicPedestal>(), count = 0;
		int top = (int)Main.rockLayer, bottom = Main.UnderworldLayer - 100;
		for (int style = 0; style < RelicPedestal.Bare && bottom > top; style++)
			for (int attempt = 0; attempt < 20000; attempt++) {
				int x = WorldGen.genRand.Next(200, Main.maxTilesX - 200), y = WorldGen.genRand.Next(top, bottom);
				if (!Open(x, y) || !WorldGen.PlaceObject(x, y, type, true, style)) continue;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendTileSquare(-1, x, y, 2, 1);
				count++;
				break;
			}
		Mod.Logger.Info($"Structures, relic pedestals: {count}/{RelicPedestal.Bare}");
	}

	private static bool Open(int x, int y) {
		for (int i = x; i < x + 2; i++) {
			Tile floor = Main.tile[i, y + 1];
			if (!floor.HasTile || floor.Slope != SlopeType.Solid || floor.IsHalfBlock || floor.TileType is not (TileID.Stone
				or TileID.Dirt or TileID.Marble or TileID.Granite or TileID.Mud or TileID.IceBlock or TileID.SnowBlock)) return false;
		}
		for (int i = x - 2; i < x + 4; i++)
			for (int j = y - 4; j <= y; j++) {
				Tile tile = Main.tile[i, j];
				if (tile.HasTile && Main.tileSolid[tile.TileType] || tile.LiquidAmount > 0
					|| Main.wallHouse[tile.WallType] || Main.wallDungeon[tile.WallType]) return false;
			}
		return !Main.tile[x, y].HasTile && !Main.tile[x + 1, y].HasTile;
	}
}
