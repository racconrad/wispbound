using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>Places every room beside a natural dungeon passage and opens it onto that passage.</summary>
internal sealed class DungeonRooms
{
	private const int Shell = 3, Attempts = 6000;

	internal readonly record struct Plan(RoomKind Kind, int Width, int Height, Action<AnnexBrush, Rectangle> Dress, bool Secret,
		Action Placed = null);

	// The big secret rooms go first, while there is still space for them.
	private static readonly Plan[] Plans = [
		new(RoomKind.Arena, 160, 60, AnnexHalls.GreatChamber, true),
		new(RoomKind.Library, 66, 34, AnnexHalls.LibraryRoom, true),
		new(RoomKind.Traps, 64, 26, AnnexRooms.TrapHall, false),
		new(RoomKind.Greenhouse, 50, 26, AnnexRooms.GreenhouseRoom, false),
		new(RoomKind.Punishment, 48, 26, AnnexRooms.PunishmentRoom, false),
		new(RoomKind.Crypt, 58, 34, AnnexExtraRooms.Crypt, false),
		new(RoomKind.Laboratory, 58, 34, AnnexExtraRooms.Laboratory, false),
		new(RoomKind.Cistern, 58, 34, AnnexExtraRooms.Cistern, false),
		new(RoomKind.Armory, 58, 34, AnnexExtraRooms.Armory, false),
		new(RoomKind.Chapel, 58, 34, AnnexExtraRooms.Chapel, false),
		new(RoomKind.Treasury, 58, 34, AnnexExtraRooms.Treasury, false),
	];

	private readonly AnnexBrush brush;
	private readonly Mod mod;
	private readonly List<Rectangle> taken = [], tunnels = [];

	public DungeonRooms(AnnexBrush brush, Mod mod) {
		this.brush = brush;
		this.mod = mod;
	}

	public void Place(IEnumerable<Plan> extra) {
		List<Point> passages = Passages();
		if (passages.Count == 0)
			return;
		foreach (Plan plan in Enumerable.Concat(Plans, extra)) {
			if (!Find(plan, passages, out Rectangle room, out Point passage)) {
				mod.Logger.Warn($"No space beside the dungeon for the {plan.Kind} room.");
				continue;
			}
			Build(plan, room, passage);
		}
	}

	// Open dungeon floor a player can stand on.
	private static List<Point> Passages() {
		var list = new List<Point>();
		for (int x = 50; x < Main.maxTilesX - 50; x += 3) {
			for (int y = (int)Main.worldSurface + 20; y < Main.UnderworldLayer - 30; y += 2) {
				Tile tile = Main.tile[x, y];
				if (!tile.HasTile && Main.wallDungeon[tile.WallType] && WorldGen.SolidTile(x, y + 1)
					&& !WorldGen.SolidTile(x, y - 3))
					list.Add(new Point(x, y));
			}
		}
		return list;
	}

	private bool Find(Plan plan, List<Point> passages, out Rectangle room, out Point passage) {
		room = Rectangle.Empty;
		passage = Point.Zero;
		// Loosen how much open passage a room may swallow only when nothing tighter fits.
		foreach (float open in new[] { 0.04f, 0.15f, 0.35f }) {
			long best = -1;
			int found = 0;
			for (int i = 0; i < Attempts && found < (plan.Secret ? 12 : 1); i++) {
				Point anchor = passages[WorldGen.genRand.Next(passages.Count)];
				int side = WorldGen.genRand.NextBool() ? 1 : -1;
				int gap = plan.Secret ? WorldGen.genRand.Next(24, 70) : WorldGen.genRand.Next(6, 20);
				var spot = new Rectangle(side > 0 ? anchor.X + gap : anchor.X - gap - plan.Width + 1,
					anchor.Y + 1 - plan.Height, plan.Width, plan.Height);
				if (!Free(spot, open) || !Leads(anchor))
					continue;
				found++;
				// Secret rooms take the spot farthest from everything already placed.
				long distance = Nearest(spot);
				if (distance <= best)
					continue;
				best = distance;
				room = spot;
				passage = anchor;
			}
			if (found > 0)
				return true;
		}
		return false;
	}

	// A pocket of a few tiles is no way in: the passage must belong to the walkable dungeon.
	private static bool Leads(Point from) {
		var seen = new HashSet<Point> { from };
		var queue = new Queue<Point>();
		queue.Enqueue(from);
		while (queue.Count > 0 && seen.Count < 600) {
			Point here = queue.Dequeue();
			foreach (Point to in new Point[] { new(here.X + 1, here.Y), new(here.X - 1, here.Y), new(here.X, here.Y + 1), new(here.X, here.Y - 1) }) {
				if (!WorldGen.InWorld(to.X, to.Y, 10) || !Main.wallDungeon[Main.tile[to.X, to.Y].WallType]
					|| WorldGen.SolidTile(to.X, to.Y) && Main.tile[to.X, to.Y].TileType != Terraria.ID.TileID.ClosedDoor || !seen.Add(to))
					continue;
				queue.Enqueue(to);
			}
		}
		return seen.Count >= 600;
	}

	private long Nearest(Rectangle spot) {
		long nearest = long.MaxValue;
		foreach (Rectangle other in taken) {
			long dx = spot.Center.X - other.Center.X, dy = spot.Center.Y - other.Center.Y;
			nearest = Math.Min(nearest, dx * dx + dy * dy);
		}
		return nearest == long.MaxValue ? 0 : nearest;
	}

	private bool Free(Rectangle room, float openAllowed) {
		Rectangle outer = room;
		outer.Inflate(Shell, Shell);
		if (outer.X < 50 || outer.Right > Main.maxTilesX - 50 || outer.Y < Main.worldSurface + 10
			|| outer.Bottom > Main.UnderworldLayer - 20)
			return false;
		foreach (Rectangle other in taken) {
			Rectangle apart = other;
			apart.Inflate(Shell + 4, Shell + 4);
			if (apart.Intersects(outer))
				return false;
		}
		// A later room must not wall up an earlier tunnel.
		foreach (Rectangle tunnel in tunnels)
			if (tunnel.Intersects(outer))
				return false;
		if (!GenVars.structures.CanPlace(outer, 0) && !OnlyDungeon(outer))
			return false;
		int open = 0, limit = (int)(outer.Width * outer.Height * openAllowed);
		for (int x = outer.X; x < outer.Right; x++) {
			for (int y = outer.Y; y < outer.Bottom; y++) {
				Tile tile = Main.tile[x, y];
				if (Protected(tile) || !tile.HasTile && Main.wallDungeon[tile.WallType] && ++open > limit)
					return false;
			}
		}
		return true;
	}

	// The structure map also refuses plain dungeon brick, which the rooms are meant to join.
	private static bool OnlyDungeon(Rectangle area) {
		for (int x = area.X; x < area.Right; x += 3)
			for (int y = area.Y; y < area.Bottom; y += 3)
				if (Main.tile[x, y].HasTile && Main.tileDungeon[Main.tile[x, y].TileType])
					return true;
		return false;
	}

	/// <summary>True for anything a room or its passage must never replace.</summary>
	internal static bool Protected(Tile tile) => Main.wallHouse[tile.WallType]
		|| tile.WallType == Terraria.ID.WallID.LihzahrdBrickUnsafe
		|| tile.HasTile && (Main.tileContainer[tile.TileType] || Main.tileSolidTop[tile.TileType]
			|| tile.TileType is Terraria.ID.TileID.LihzahrdBrick or Terraria.ID.TileID.DemonAltar or Terraria.ID.TileID.Beds
				or Terraria.ID.TileID.Chairs or Terraria.ID.TileID.ClosedDoor or Terraria.ID.TileID.OpenDoor);

	private void Build(Plan plan, Rectangle room, Point passage) {
		for (int x = room.X - Shell; x < room.Right + Shell; x++)
			for (int y = room.Y - Shell; y < room.Bottom + Shell; y++)
				brush.Shell(x, y);
		brush.Hollow(room.X, room.Y, room.Width, room.Height);
		plan.Dress(brush, room);
		tunnels.Add(DungeonPassage.Open(brush, room, passage, plan.Secret));

		Rectangle outer = room;
		outer.Inflate(Shell, Shell);
		WorldGen.RangeFrame(outer.X - 2, outer.Y - 2, outer.Right + 2, outer.Bottom + 2);
		GenVars.structures.AddProtectedStructure(outer, 2);
		taken.Add(room);
		StructureRooms.Add(plan.Kind, room);
		plan.Placed?.Invoke();
	}
}
