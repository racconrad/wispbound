using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Systems.Dungeon;

/// <summary>The two boss rooms: kept open in the middle, dressed at the edges.</summary>
internal static class AnnexHalls
{
	public static void LibraryRoom(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		for (int x = room.X + 6; x < room.Right - 6; x += 12)
			brush.Window(x, room.Y + 3, room.Height - 8, PaintID.PurplePaint);
		brush.Vault(room, 8);
		// Shelves that climb like stairs from both ends to a floating desk.
		for (int i = 0; i < 4; i++) {
			int y = floor - 6 - i * 5;
			foreach (int left in new[] { room.X + 2 + i * 7, room.Right - 14 - i * 7 }) {
				brush.Platform(left, y, 12);
				brush.Bookcase(left + 2, y);
				for (int x = left + 7; x < left + 11; x++)
					brush.Put(x, y - 1, ItemID.Book);
			}
		}
		brush.Platform(room.Center.X - 6, floor - 26, 12);
		brush.Table(room.Center.X - 4, floor - 26);
		brush.Chair(room.Center.X, floor - 26);
		for (int x = room.X + 4; x < room.Right - 4; x += 4)
			brush.Bookcase(x, floor);
		brush.Chandelier(room.Center.X, room.Y);
		AnnexLoot.Library(room.Center.X + 2, floor - 26);
	}

	public static void GreatChamber(AnnexBrush brush, Rectangle room) {
		int floor = room.Bottom;
		brush.Panel(new Rectangle(room.X, floor - 8, room.Width, 8), brush.SlabWall);
		foreach (int x in new[] { room.X + 34, room.X + 52, room.Right - 57, room.Right - 39 })
			brush.Window(x, room.Y + 10, 44, PaintID.BluePaint);
		Skull(brush, room.Center.X, room.Y + 30);
		brush.Vault(room, 16);
		for (int x = room.X + 40; x < room.Right - 40; x += 16) {
			brush.Vase(x, floor);
			brush.Lamp(x + 6, floor);
		}
		// Side ledges to climb on while the boss owns the middle.
		for (int i = 1; i <= 3; i++) {
			int y = floor - i * 14;
			brush.Platform(room.X + 1, y, 22);
			brush.Platform(room.Right - 23, y, 22);
			brush.Candelabra(room.X + 6, y);
			brush.Candelabra(room.Right - 8, y);
		}
		for (int i = 1; i <= 2; i++)
			brush.Platform(room.Center.X - 14, floor - i * 18, 28);
		AnnexLoot.Chamber(room.X + 3, floor);
		AnnexLoot.Chamber(room.Right - 5, floor);
	}

	// A skull the height of the hall, laid in bone wall with hollow sockets.
	private static void Skull(AnnexBrush brush, int centerX, int centerY) {
		for (int x = -18; x <= 18; x++) {
			for (int y = -20; y <= 26; y++) {
				bool dome = x * x / 324f + y * y / 400f <= 1f;
				bool jaw = y > 8 && y <= 26 && System.Math.Abs(x) <= 11 && !(y > 19 && x % 4 == 0);
				if (!dome && !jaw) continue;
				int ex = System.Math.Abs(x) - 8, ey = y + 1;
				bool eye = ex * ex + ey * ey <= 26, nose = y is > 6 and < 13 && System.Math.Abs(x) <= (y - 6) / 2;
				brush.Paint(new Rectangle(centerX + x, centerY + y, 1, 1), eye || nose ? PaintID.DeepRedPaint : PaintID.WhitePaint);
			}
		}
	}
}
