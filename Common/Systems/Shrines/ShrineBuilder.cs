using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Content.Items.Lost;

namespace Wispbound.Common.Systems.Shrines;

/// <summary>A small sealed grotto: a mound with the plinth and its weapon, and two statues keeping watch.</summary>
internal static class ShrineBuilder
{
	public const int Width = 21, Height = 14;
	private const int HalfRoom = 7, RoomHeight = 9;

	/// <summary>The footprint for a shrine whose floor tile is at the given point.</summary>
	public static Rectangle Area(Point floor) => new(floor.X - Width / 2, floor.Y - RoomHeight - 2, Width, Height);

	public static void Build(Point floor, ShrineStyle style, int relic) {
		Rectangle area = Area(floor);
		Shell(area, floor, style);
		Furnish(floor, style, relic);
		ShrineDecor.Backdrop(floor, style);
		ShrineDecor.Dress(floor, style);
		WorldGen.RangeFrame(area.Left - 1, area.Top - 1, area.Right + 1, area.Bottom + 1);
		GenVars.structures.AddProtectedStructure(area, 4);
	}

	private static void Shell(Rectangle area, Point floor, ShrineStyle style) {
		for (int x = area.Left; x < area.Right; x++)
			for (int y = area.Top; y < area.Bottom; y++) {
				int dx = x - floor.X;
				// A ragged dome, so it reads as a hollow of the rock rather than a box.
				int ceiling = floor.Y - RoomHeight + dx * dx / 9 + (x * 7 % 3);
				bool hollow = Math.Abs(dx) <= HalfRoom && y >= ceiling && y < floor.Y;
				Tile tile = Main.tile[x, y];
				// The corners are left to the surrounding ground.
				bool corner = (x - area.Left < 2 || area.Right - 1 - x < 2) && (y - area.Top < 2 || area.Bottom - 1 - y < 2);
				if (corner)
					continue;
				tile.ClearEverything();
				if (hollow) {
					tile.WallType = style.Wall;
					continue;
				}
				bool surface = y == floor.Y && Math.Abs(dx) <= HalfRoom;
				Set(x, y, surface ? style.Floor : (x * 13 + y * 31) % 7 == 0 ? style.Accent : style.Block);
				tile.WallType = style.Wall;
			}
		// The mound under the plinth.
		for (int x = floor.X - 3; x <= floor.X + 3; x++)
			Set(x, floor.Y - 1, style.Floor);
	}

	private static void Set(int x, int y, ushort type) {
		Tile tile = Main.tile[x, y];
		tile.HasTile = true;
		tile.TileType = type;
	}

	private static void Furnish(Point floor, ShrineStyle style, int relic) {
		int statue = ContentSamples.ItemsByType[style.Statue].createTile;
		int look = ContentSamples.ItemsByType[style.Statue].placeStyle;
		foreach (int x in new[] { floor.X - 5, floor.X + 4 }) {
			for (int column = x; column < x + 2; column++) {
				for (int y = floor.Y - 4; y < floor.Y; y++)
					Main.tile[column, y].ClearTile();
				Set(column, floor.Y, style.Block);
			}
			WorldGen.PlaceTile(x, floor.Y - 1, statue, mute: true, style: look);
		}
		for (int x = floor.X - 1; x <= floor.X; x++)
			for (int y = floor.Y - 4; y < floor.Y - 1; y++)
				Main.tile[x, y].ClearTile();
		// The plinth stands on the mound.
		for (int x = floor.X - 1; x <= floor.X; x++)
			Set(x, floor.Y - 1, style.Block);
		WorldGen.PlaceObject(floor.X - 1, floor.Y - 2, ModContent.TileType<RelicPedestal>(), true, relic);
	}
}
