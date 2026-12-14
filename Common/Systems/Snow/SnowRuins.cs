using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Snow;

/// <summary>Small broken temples under the ice, each with a chest.</summary>
public class SnowRuins : ModSystem
{
	public override void PostWorldGen() {
		if (!WorldFeatures.BiomeStructures)
			return;
		int wanted = WorldScale.Roll((2, 3), (3, 5), (5, 7)), made = 0;
		int top = (int)Main.worldSurface + 30, bottom = Main.UnderworldLayer - 60;
		for (int attempt = 0; attempt < 200000 && made < wanted; attempt++) {
			int x = WorldGen.genRand.Next(100, Main.maxTilesX - 100), y = WorldGen.genRand.Next(top, bottom);
			Tile tile = Main.tile[x, y];
			if (!tile.HasTile || tile.TileType is not (TileID.SnowBlock or TileID.IceBlock))
				continue;
			var area = new Rectangle(x, y, WorldGen.genRand.Next(18, 28), WorldGen.genRand.Next(11, 15));
			if (!StructureBuilder.Free(area, TileID.SnowBlock, TileID.IceBlock))
				continue;
			Build(area);
			made++;
		}
		Mod.Logger.Info($"Structures, snow ruins: {made}/{wanted}");
	}

	private static void Build(Rectangle area) {
		int floor = area.Bottom - 2;
		for (int x = area.X; x < area.Right; x++) {
			for (int y = area.Y; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				tile.ClearEverything();
				// The back wall survives in patches only.
				if ((x * 7 + y * 13) % 11 > 2)
					tile.WallType = WallID.IceBrick;
				// Floor, what is left of the roof, and fallen blocks.
				bool brick = y >= floor || y < area.Y + 2 && WorldGen.genRand.NextBool(2, 3)
					|| y == floor - 1 && WorldGen.genRand.NextBool(7);
				if (brick)
					WorldGen.PlaceTile(x, y, TileID.IceBrick, mute: true, forced: true);
			}
		}
		// Pillars, some of them snapped short.
		for (int x = area.X + 1; x < area.Right - 1; x += 6) {
			int height = WorldGen.genRand.NextBool(3) ? WorldGen.genRand.Next(2, 5) : floor - area.Y - 1;
			for (int y = floor - height; y < floor; y++)
				WorldGen.PlaceTile(x, y, TileID.MarbleColumn, mute: true, forced: true);
		}
		int chest = area.Center.X - 1;
		StructureChest.Place(chest, floor, StructureChest.Frozen, [
			(ItemID.FrostburnArrow, 30, 60), (ItemID.IceTorch, 15, 30), (ItemID.HealingPotion, 3, 6), (ItemID.GoldCoin, 1, 3)],
			[ItemID.IceBoomerang, ItemID.IceBlade, ItemID.IceSkates, ItemID.SnowballCannon, ItemID.BlizzardinaBottle, ItemID.FlurryBoots]);
		WorldGen.RangeFrame(area.X - 1, area.Y - 1, area.Right + 1, area.Bottom + 1);
		GenVars.structures.AddProtectedStructure(area, 4);
		StructureRooms.Add(RoomKind.SnowRuin, area);
	}
}
