using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Wispbound.Content.Tiles.Bridges;

// A platform laid by a portable bridge. The sheet is the game's own platform row, one style wide.
public abstract class BridgeTile : ModTile
{
	protected abstract bool Burns { get; }
	protected abstract int Drop { get; }
	protected abstract Color Map { get; }

	public override void SetStaticDefaults() {
		Main.tileFrameImportant[Type] = true;
		Main.tileSolidTop[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileTable[Type] = true;
		// Lava eats the rope bridge; obsidian shrugs it off.
		Main.tileLavaDeath[Type] = Burns;
		TileID.Sets.Platforms[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
		TileObjectData.newTile.CoordinateHeights = [16];
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 27;
		TileObjectData.newTile.StyleWrapLimit = 27;
		TileObjectData.newTile.UsesCustomCanPlace = false;
		TileObjectData.newTile.LavaDeath = Burns;
		TileObjectData.addTile(Type);
		AddMapEntry(Map);
		AdjTiles = [TileID.Platforms];
	}

	// Half the time breaking a segment gives back one of what it was made of.
	public override IEnumerable<Item> GetItemDrops(int i, int j) {
		if (WorldGen.genRand.NextBool(2)) yield return new Item(Drop);
	}
}

public class RopeBridgeTile : BridgeTile
{
	protected override bool Burns => true;
	protected override int Drop => ItemID.Rope;
	protected override Color Map => new(150, 110, 60);
	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		DustType = DustID.WoodFurniture;
	}
}

public class ObsidianBridgeTile : BridgeTile
{
	protected override bool Burns => false;
	protected override int Drop => ItemID.Obsidian;
	protected override Color Map => new(60, 40, 90);
	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		DustType = DustID.Obsidian;
	}
}
