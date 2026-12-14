using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Tile placement in the colour of this world's dungeon. Coordinates are world tiles.</summary>
internal sealed class AnnexBrush
{
	public readonly ushort Brick, Cracked, Wall, SlabWall, TileWall;
	private readonly int platform, bookcase, table, chair, chandelier, candelabra, vase, lamp;

	private AnnexBrush(ushort brick, ushort cracked, ushort wall, ushort slabWall, ushort tileWall, int[] furniture) {
		Brick = brick;
		Cracked = cracked;
		Wall = wall;
		SlabWall = slabWall;
		TileWall = tileWall;
		(platform, bookcase, table, chair) = (furniture[0], furniture[1], furniture[2], furniture[3]);
		(chandelier, candelabra, vase, lamp) = (furniture[4], furniture[5], furniture[6], furniture[7]);
	}

	public static AnnexBrush ForThisWorld() {
		int blue = 0, green = 0, pink = 0;
		for (int x = 10; x < Main.maxTilesX - 10; x += 3) {
			for (int y = 10; y < Main.maxTilesY - 210; y += 3) {
				Tile tile = Main.tile[x, y];
				if (!tile.HasTile) continue;
				if (tile.TileType == TileID.BlueDungeonBrick) blue++;
				else if (tile.TileType == TileID.GreenDungeonBrick) green++;
				else if (tile.TileType == TileID.PinkDungeonBrick) pink++;
			}
		}
		if (green > blue && green >= pink)
			return new(TileID.GreenDungeonBrick, TileID.CrackedGreenDungeonBrick,
				WallID.GreenDungeonUnsafe, WallID.GreenDungeonSlabUnsafe, WallID.GreenDungeonTileUnsafe,
				[ItemID.GreenBrickPlatform, ItemID.GreenDungeonBookcase, ItemID.GreenDungeonTable, ItemID.GreenDungeonChair,
					ItemID.GreenDungeonChandelier, ItemID.GreenDungeonCandelabra, ItemID.GreenDungeonVase, ItemID.GreenDungeonLamp]);
		if (pink > blue)
			return new(TileID.PinkDungeonBrick, TileID.CrackedPinkDungeonBrick,
				WallID.PinkDungeonUnsafe, WallID.PinkDungeonSlabUnsafe, WallID.PinkDungeonTileUnsafe,
				[ItemID.PinkBrickPlatform, ItemID.PinkDungeonBookcase, ItemID.PinkDungeonTable, ItemID.PinkDungeonChair,
					ItemID.PinkDungeonChandelier, ItemID.PinkDungeonCandelabra, ItemID.PinkDungeonVase, ItemID.PinkDungeonLamp]);
		return new(TileID.BlueDungeonBrick, TileID.CrackedBlueDungeonBrick,
			WallID.BlueDungeonUnsafe, WallID.BlueDungeonSlabUnsafe, WallID.BlueDungeonTileUnsafe,
			[ItemID.BlueBrickPlatform, ItemID.BlueDungeonBookcase, ItemID.BlueDungeonTable, ItemID.BlueDungeonChair,
				ItemID.BlueDungeonChandelier, ItemID.BlueDungeonCandelabra, ItemID.BlueDungeonVase, ItemID.BlueDungeonLamp]);
	}

	public void Solid(int x, int y, ushort type) {
		Tile tile = Main.tile[x, y];
		tile.ClearTile();
		tile.LiquidAmount = 0;
		tile.HasTile = true;
		tile.TileType = type;
	}

	public void Shell(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.ClearEverything();
		tile.WallType = Wall;
		Solid(x, y, Brick);
	}

	public void Air(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.ClearTile();
		tile.LiquidAmount = 0;
	}

	public void Fill(int x, int y, int width, int height, ushort type) {
		for (int i = x; i < x + width; i++)
			for (int j = y; j < y + height; j++)
				Solid(i, j, type);
	}

	public void Hollow(int x, int y, int width, int height) {
		for (int i = x; i < x + width; i++)
			for (int j = y; j < y + height; j++)
				Air(i, j);
	}

	public void Platform(int x, int y, int width) {
		for (int i = x; i < x + width; i++)
			Put(i, y, platform);
	}

	public void Panel(Rectangle area, ushort wall) {
		for (int x = area.X; x < area.Right; x++) {
			for (int y = area.Y; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				tile.WallType = wall;
			}
		}
	}

	/// <summary>Turns a flat ceiling into a vault: the sides hang lower than the middle.</summary>
	public void Vault(Rectangle room, int depth) {
		for (int x = room.X; x < room.Right; x++) {
			float side = (x - room.Center.X) / (room.Width / 2f);
			Fill(x, room.Y, 1, (int)(depth * side * side), Brick);
		}
	}

	public void Teeth(Rectangle room, int depth, int spacing) {
		for (int x = room.X; x < room.Right; x++)
			Fill(x, room.Y, 1, System.Math.Max(0, depth - System.Math.Abs(x % spacing - spacing / 2)), Brick);
	}

	public void Water(Rectangle area) {
		for (int x = area.X; x < area.Right; x++) {
			for (int y = area.Y; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				tile.LiquidType = LiquidID.Water;
				tile.LiquidAmount = byte.MaxValue;
			}
		}
	}

	/// <summary>Colours a patch of wall. It stays dungeon wall, so the biome never changes underfoot.</summary>
	public void Paint(Rectangle area, byte paint) {
		for (int x = area.X; x < area.Right; x++)
			for (int y = area.Y; y < area.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (!Main.wallDungeon[tile.WallType])
					tile.WallType = TileWall;
				WorldGen.paintWall(x, y, paint);
			}
	}

	/// <summary>A tall pointed window painted on the wall.</summary>
	public void Window(int left, int top, int height, byte paint) {
		for (int y = 0; y < height; y++) {
			int inset = System.Math.Max(0, 2 - y);
			Paint(new Rectangle(left + inset, top + y, 5 - inset * 2, 1), paint);
		}
	}

	/// <summary>Places whatever an item places, so furniture styles never have to be guessed.</summary>
	public void Put(int x, int y, int item) {
		Item sample = Terraria.ID.ContentSamples.ItemsByType[item];
		WorldGen.PlaceTile(x, y, sample.createTile, mute: true, forced: false, style: sample.placeStyle);
	}

	public void Bookcase(int x, int floor) => Put(x, floor - 1, bookcase);
	public void Table(int x, int floor) => Put(x, floor - 1, table);
	public void Chair(int x, int floor) => Put(x, floor - 1, chair);
	public void Candelabra(int x, int floor) => Put(x, floor - 1, candelabra);
	public void Chandelier(int x, int ceiling) => Put(x, ceiling, chandelier);
	public void Vase(int x, int floor) => Put(x, floor - 1, vase);
	public void Lamp(int x, int floor) => Put(x, floor - 1, lamp);

	// Placing it through PlaceTile fails here, so its four frames are written directly.
	public void Boulder(int left, int top) {
		for (int x = 0; x < 2; x++) {
			for (int y = 0; y < 2; y++) {
				Solid(left + x, top + y, TileID.Boulder);
				Tile tile = Main.tile[left + x, top + y];
				tile.TileFrameX = (short)(x * 18);
				tile.TileFrameY = (short)(y * 18);
			}
		}
	}

	public void Wire(int x, int y) {
		Tile tile = Main.tile[x, y];
		tile.RedWire = true;
	}
}
