using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>The three smaller rooms of the top floor. Each gets its interior; the floor is the first tile below it.</summary>
internal static class AnnexRooms
{
	public static void TrapHall(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Panel(new Rectangle(room.X, floor - 6, room.Width, 6), brush.SlabWall);
		// Jaws: a toothed ceiling over bone ribs.
		brush.Teeth(room, 6, 10);
		for (int x = room.X + 5; x < room.Right - 4; x += 10)
			brush.Paint(new Rectangle(x, room.Y, 2, room.Height - 6), PaintID.WhitePaint);

		// A pit of spikes under cracked brick.
		int pit = room.X + 12;
		brush.Hollow(pit, floor, 8, 6);
		for (int x = pit; x < pit + 8; x++) {
			brush.Put(x, floor + 5, ItemID.Spike);
			brush.Solid(x, floor, brush.Cracked);
		}
		brush.Platform(room.X + 2, floor - 8, 8);
		AnnexLoot.Traps(room.X + 4, floor - 8);
	}

	// Runs after every worldgen pass: the game's own trap cleanup would strip these.
	public static void ArmTraps(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;

		// Darts from stubs in a corridor, set off by plates in front of them.
		for (int i = 0; i < 2; i++) {
			int plate = room.X + 30 + i * 10, side = i == 0 ? plate - 6 : plate + 6, row = floor - 2;
			brush.Put(plate, floor - 1, ItemID.GrayPressurePlate);
			brush.Fill(side, floor - 4, 1, 4, brush.Brick);
			brush.Hollow(side, floor - 4, 1, 2);
			Tile trap = Main.tile[side, row];
			trap.TileType = TileID.Traps;
			trap.TileFrameX = (short)(i == 0 ? 18 : 0);
			trap.TileFrameY = 0;
			brush.Wire(plate, floor - 1);
			for (int x = System.Math.Min(plate, side); x <= System.Math.Max(plate, side); x++)
				brush.Wire(x, floor);
			brush.Wire(side, row);
			brush.Wire(side, floor - 1);
		}

		// A boulder on a ledge, wired to a plate further on.
		int ledge = room.Right - 12, boulderPlate = room.Right - 5;
		brush.Fill(ledge, room.Y + 8, 4, 1, brush.Brick);
		brush.Boulder(ledge, room.Y + 6);
		brush.Put(boulderPlate, floor - 1, ItemID.GrayPressurePlate);
		for (int y = room.Y + 7; y <= floor - 1; y++)
			brush.Wire(boulderPlate, y);
		for (int x = ledge + 1; x <= boulderPlate; x++)
			brush.Wire(x, room.Y + 7);
	}

	public static void GreenhouseRoom(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom, middle = room.Center.X;
		brush.Paint(new Rectangle(room.X + 3, room.Y + 2, room.Width - 6, room.Height - 7), PaintID.TealPaint);
		brush.Vault(room, 12);

		// A dead giant tree grown through the dome, with its crown of leaves.
		brush.Fill(middle - 2, room.Y + 6, 4, room.Height - 6, TileID.LivingWood);
		for (int x = -11; x <= 11; x++)
			for (int y = -5; y <= 5; y++)
				if (x * x / 121f + y * y / 25f <= 1f)
					brush.Solid(middle + x, room.Y + 9 + y, TileID.LeafBlock);
		brush.Hollow(middle - 2, floor - 5, 4, 5);

		foreach (int shelf in new[] { floor - 7, floor - 13 }) {
			foreach (int left in new[] { room.X + 4, room.Right - 16 }) {
				for (int x = left; x < left + 12; x++) {
					brush.Solid(x, shelf, TileID.JungleGrass);
					brush.Put(x, shelf - 1, ItemID.DayBloomPlanterBox);
					for (int y = shelf + 1; y <= shelf + 1 + x * 7 % 3; y++)
						brush.Solid(x, y, TileID.Vines);
				}
			}
		}
		for (int x = room.X + 3; x < room.Right - 3; x++) {
			brush.Solid(x, floor, TileID.JungleGrass);
			WorldGen.PlaceTile(x, floor - 1, TileID.JunglePlants, mute: true, style: x * 5 % 8);
		}
		AnnexLoot.Greenhouse(middle - 1, floor);
	}

	public static void PunishmentRoom(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Panel(room, brush.TileWall);
		// A red window watching over the cages.
		brush.Window(room.Center.X - 2, room.Y + 2, 12, PaintID.RedPaint);
		// Cages hung at uneven heights: bars of chain under a lid of bone.
		for (int cage = room.X + 3, i = 0; cage < room.Right - 9; cage += 13, i++) {
			int lid = floor - 9 - i % 2 * 5;
			brush.Fill(cage, lid, 8, 1, TileID.BoneBlock);
			brush.Fill(cage, lid + 6, 8, 1, TileID.BoneBlock);
			for (int y = room.Y; y < lid; y++)
				brush.Put(cage + 3, y, ItemID.Chain);
			for (int x = cage + 1; x < cage + 8; x += 2)
				for (int y = lid + 1; y < lid + 6; y++)
					brush.Put(x, y, ItemID.Chain);
		}
		for (int x = room.X + 2; x < room.Right - 2; x++) {
			if ((x - room.X) % 13 is >= 9 and <= 11)
				brush.Put(x, room.Y, ItemID.Spike);
			if (WorldGen.genRand.NextBool(3))
				brush.Solid(x, floor - 1, TileID.Cobweb);
		}
		for (int x = room.X + 9; x < room.Right; x += 13)
			brush.Put(x, room.Y + 2, ItemID.ChainLantern);
		AnnexLoot.Punishment(room.Right - 5, floor);
	}
}
