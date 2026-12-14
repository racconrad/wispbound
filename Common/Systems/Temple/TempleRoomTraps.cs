using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Systems.Temple;

internal static partial class TempleTraps
{
	// Two plates beside every chest: darts and flame from the walls, spiked balls from the roof.
	private static void ArmRooms() {
		foreach ((RoomKind kind, Rectangle room) in StructureRooms.All) {
			if (kind is < RoomKind.SunShrine or > RoomKind.MoonKeyHoard)
				continue;
			int floor = room.Bottom - 1;
			foreach ((int plate, int wall, int style) in new[] {
				(room.Center.X - 4, room.X - 1, SuperDart), (room.Center.X + 3, room.Right, Flame) }) {
				Plate(plate, floor);
				Trigger(plate, floor, wall, floor - 1, style, wall < plate);
				if (Masonry(plate, room.Y - 1)) {
					Place(plate, room.Y - 1, SpikyBall, false);
					for (int y = room.Y - 1; y <= floor; y++)
						Wire(plate, y);
				}
			}
			// Two more boulders of spikes further out.
			foreach (int plate in new[] { room.Center.X - 9, room.Center.X + 8 })
				if (Masonry(plate, room.Y - 1)) {
					Plate(plate, floor);
					Place(plate, room.Y - 1, SpikyBall, false);
					for (int y = room.Y - 1; y <= floor; y++)
						Wire(plate, y);
				}
		}
	}

	private static void ArmSanctum() {
		foreach ((RoomKind kind, Rectangle area) in StructureRooms.All) {
			if (kind != RoomKind.Sanctum)
				continue;
			int floor = area.Bottom - 1, left = area.X + TempleSanctum.GateLength;
			// The left trap sits above the doorway and sweeps the side ledges.
			foreach (int plate in new[] { left + 20, area.Right - 21 }) {
				Plate(plate, floor);
				Trigger(plate, floor, left - 1, floor - 11, SuperDart, true);
				Trigger(plate, floor, area.Right, floor - 1, Flame, false);
			}
		}
	}

	// A trap only goes into brickwork, never into a doorway or whatever stands in it.
	private static bool Masonry(int x, int y) =>
		Main.tile[x, y].HasTile && Main.tile[x, y].TileType == Terraria.ID.TileID.LihzahrdBrick;

	// Wired along the floor to the wall and up to the trap.
	private static void Trigger(int plate, int floor, int x, int row, int style, bool facesRight) {
		if (!Masonry(x, row))
			return;
		Place(x, row, style, facesRight);
		for (int i = Math.Min(plate, x); i <= Math.Max(plate, x); i++)
			Wire(i, floor);
		for (int y = Math.Min(row, floor); y <= Math.Max(row, floor); y++)
			Wire(x, y);
	}
}
