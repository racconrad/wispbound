using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Gems;
using Wispbound.Content.Items.Materials.Gems;

namespace Wispbound.Content.Tiles.Cave;

// Prismatic gem-veined ore generated in the cavern layer; drops ElementalGemOre and occasionally any of the 7 gems.
public class ElementalGemVeinTile : ModTile
{
	public override void SetStaticDefaults() {
		TileID.Sets.Ore[Type] = true;
		Main.tileSpelunker[Type] = true;
		Main.tileOreFinderPriority[Type] = 430;
		Main.tileShine2[Type] = true;
		Main.tileShine[Type] = 975;
		Main.tileMergeDirt[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;
		Main.tileLighted[Type] = true;

		AddMapEntry(new Color(145, 200, 245), CreateMapEntryName());
		DustType = DustID.MagicMirror;
		HitSound = SoundID.Tink;
		MineResist = 1.5f;
		MinPick = 45;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
		r = 0.14f;
		g = 0.18f;
		b = 0.26f;
	}

	public override IEnumerable<Item> GetItemDrops(int i, int j) {
		yield return new Item(ModContent.ItemType<ElementalGemOre>());
		if (Main.rand.NextBool(5))
			yield return new Item(GemTraits.ItemOf(Main.rand.Next(GemTraits.Count)));
	}
}

public class ElementalGemWorldGen : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		int shiniesIndex = tasks.FindIndex(pass => pass.Name.Equals("Shinies"));
		if (shiniesIndex != -1)
			tasks.Insert(shiniesIndex + 1, new PassLegacy("Wispbound: Elemental Gem Ore", GenerateOre));
	}

	private static void GenerateOre(GenerationProgress progress, GameConfiguration configuration) {
		progress.Message = "Seeding elemental gem veins";
		int tileType = ModContent.TileType<ElementalGemVeinTile>();
		int veins = (int)(Main.maxTilesX * Main.maxTilesY * 6E-05);
		for (int k = 0; k < veins; k++) {
			int x = WorldGen.genRand.Next(40, Main.maxTilesX - 40);
			int y = WorldGen.genRand.Next((int)GenVars.rockLayerLow, Main.maxTilesY - 220);
			Tile t = Framing.GetTileSafely(x, y);
			if (t.HasTile && (t.TileType == TileID.Stone || t.TileType == TileID.Granite || t.TileType == TileID.Marble))
				WorldGen.TileRunner(x, y, WorldGen.genRand.Next(4, 7), WorldGen.genRand.Next(3, 6), tileType);
		}
	}
}
