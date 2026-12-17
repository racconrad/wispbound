using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Larp;

// The joke seed: legendary difficulty and four pedestals at spawn, one per class.
public partial class LarpWorld : ModSystem
{
	private const int Half = 15, Height = 14;
	private static readonly int[] Columns = { -12, -7, 6, 11 };

	public static bool On { get; private set; }

	public override void ClearWorld() => On = false;

	// The game settles its own seed flags before this, so what is set here stays.
	public override void PreWorldGen() {
		On = LarpRules.IsSeed(Main.ActiveWorldFileData.SeedText);
		if (!On) return;
		Main.GameMode = GameModeID.Master;
		Main.getGoodWorld = WorldGen.getGoodWorldGen = true;
	}

	public override void SaveWorldData(TagCompound tag) {
		if (On) tag["larp"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => On = tag.GetBool("larp");

	public override void NetSend(BinaryWriter writer) => writer.Write(On);

	public override void NetReceive(BinaryReader reader) => On = reader.ReadBoolean();

	// The clickable space of a pedestal: its two stone rows and the weapon floating above.
	internal static Rectangle Pillar(LarpClass pick) =>
		new((Main.spawnTileX + Columns[(int)pick - 1]) * 16, (Main.spawnTileY - 6) * 16, 32, 6 * 16);

	// A clean stone floor with the pedestals on it.
	public override void PostWorldGen() {
		if (!On) return;
		int floor = Main.spawnTileY;
		for (int x = Main.spawnTileX - Half; x <= Main.spawnTileX + Half; x++) {
			for (int y = floor - Height; y <= floor; y++) {
				if (!WorldGen.InWorld(x, y, 10)) continue;
				Tile tile = Main.tile[x, y];
				if (tile.HasTile && TileID.Sets.BasicChest[tile.TileType]) continue;
				tile.ClearEverything();
				if (y == floor) Stone(tile, TileID.GrayBrick);
			}
		}
		foreach (int column in Columns)
			for (int dx = 0; dx < 2; dx++)
				for (int dy = 1; dy <= 2; dy++)
					if (WorldGen.InWorld(Main.spawnTileX + column + dx, floor - dy, 10))
						Stone(Main.tile[Main.spawnTileX + column + dx, floor - dy], TileID.MarbleBlock);
		WorldGen.RangeFrame(Main.spawnTileX - Half - 1, floor - Height - 1, Main.spawnTileX + Half + 1, floor + 1);
	}

	private static void Stone(Tile tile, ushort type) {
		tile.HasTile = true;
		tile.TileType = type;
	}
}
