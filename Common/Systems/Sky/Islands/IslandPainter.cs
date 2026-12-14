using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Sky.Islands;

// Writes an island plan into the world. Tiles that already hold something else are left alone.
internal static class IslandPainter
{
	/// <summary><paramref name="chest"/> receives each chest's top left cell and style.</summary>
	public static void Paint(IslandPlan plan, int left, int top, Action<int, int, int> chest, bool crimson = false) {
		int platform = ContentSamples.ItemsByType[ItemID.SkywarePlatform].placeStyle;
		for (int x = 0; x < plan.Width; x++)
			for (int y = 0; y < plan.Height; y++) {
				Tile tile = Main.tile[left + x, top + y];
				if (tile.HasTile) continue;
				if (plan.Walls[x, y] != Backing.None) tile.WallType = Wall(plan.Walls[x, y], crimson);
				if (plan.Water[x, y]) {
					tile.LiquidType = LiquidID.Water;
					tile.LiquidAmount = byte.MaxValue;
				}
				Block block = plan.Blocks[x, y];
				if (block == Block.None) continue;
				Set(tile, Tile_(block, crimson),
					block is Block.Plant or Block.EvilPlant ? (short)(plan.Random.Next(6) * 18) : (short)0,
					block == Block.Platform ? (short)(platform * 18) : (short)0);
			}
		foreach (Piece piece in plan.Pieces) {
			if (piece.Kind == Furnishing.Chest) {
				chest(left + piece.X, top + piece.Y, piece.Style);
				continue;
			}
			for (int dx = 0; dx < piece.Size.W; dx++)
				for (int dy = 0; dy < piece.Size.H; dy++) {
					(int fx, int fy) = piece.Frame(dx, dy);
					Set(Main.tile[left + piece.X + dx, top + piece.Y + dy], Tile_(piece.Kind), (short)fx, (short)fy);
				}
		}
		WorldGen.RangeFrame(left, top, left + plan.Width, top + plan.Height);
	}

	private static void Set(Tile tile, ushort type, short frameX, short frameY) {
		tile.HasTile = true;
		tile.TileType = type;
		tile.Slope = SlopeType.Solid;
		tile.IsHalfBlock = false;
		tile.TileFrameX = frameX;
		tile.TileFrameY = frameY;
	}

	private static ushort Tile_(Block block, bool crimson) => block switch {
		Block.EvilStone => crimson ? TileID.Crimstone : TileID.Ebonstone,
		Block.EvilGrass => crimson ? TileID.CrimsonGrass : TileID.CorruptGrass,
		Block.EvilBrick => crimson ? TileID.CrimtaneBrick : TileID.DemoniteBrick,
		Block.EvilPlant => crimson ? TileID.CrimsonPlants : TileID.CorruptPlants,
		Block.Bone => TileID.BoneBlock,
		Block.Flesh => TileID.FleshBlock,
		Block.Lesion => TileID.LesionBlock,
		Block.DeadWood => TileID.Ebonwood,
		Block.Web => TileID.Cobweb,
		Block.Thorn => crimson ? TileID.CrimsonThorns : TileID.CorruptThorns,
		Block.Cloud => TileID.Cloud,
		Block.Rain => TileID.RainCloud,
		Block.Snow => TileID.SnowCloud,
		Block.Sunplate => TileID.Sunplate,
		Block.Gold => TileID.GoldBrick,
		Block.Marble => TileID.MarbleBlock,
		Block.Dirt => TileID.Dirt,
		Block.Grass => TileID.Grass,
		Block.Stone => TileID.Stone,
		Block.Slab => TileID.StoneSlab,
		Block.Glass => TileID.Glass,
		Block.Crystal => TileID.CrystalBlock,
		Block.Wood => TileID.LivingWood,
		Block.Leaf => TileID.LeafBlock,
		Block.Hay => TileID.HayBlock,
		Block.Shingle => TileID.BlueDynastyShingles,
		Block.Platform => TileID.Platforms,
		Block.Column => TileID.MarbleColumn,
		Block.Vine => TileID.Vines,
		_ => TileID.Plants,
	};

	private static ushort Tile_(Furnishing kind) => kind switch {
		Furnishing.Lantern => TileID.HangingLanterns,
		Furnishing.Banner => TileID.Banners,
		Furnishing.Statue => TileID.Statues,
		Furnishing.Lamp => TileID.Lamps,
		Furnishing.Chandelier => TileID.Chandeliers,
		Furnishing.Candle => TileID.Candles,
		Furnishing.Table => TileID.Tables,
		Furnishing.Chair => TileID.Chairs,
		Furnishing.Bookcase => TileID.Bookcases,
		_ => TileID.GrandfatherClocks,
	};

	private static ushort Wall(Backing wall, bool crimson) => wall switch {
		Backing.EvilBrick => crimson ? WallID.CrimstoneBrick : WallID.EbonstoneBrick,
		Backing.Flesh => WallID.Flesh,
		Backing.Cavern => crimson ? WallID.CrimsonUnsafe1 : WallID.CorruptionUnsafe1,
		Backing.Disc => WallID.DiscWall,
		Backing.Glass => WallID.Glass,
		Backing.Cloud => WallID.Cloud,
		Backing.Leaf => WallID.LivingLeaf,
		Backing.Marble => WallID.MarbleBlock,
		_ => WallID.LivingWoodUnsafe,
	};
}
