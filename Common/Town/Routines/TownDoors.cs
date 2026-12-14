using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Town.Routines;

/// <summary>Shuts the doors townsfolk opened. A door with somebody in it cannot close, so it is tried again.</summary>
public class TownDoors : ModSystem
{
	private const int Tries = 40;
	private static readonly Dictionary<Point, int> waiting = new();

	internal static void Shut(Point door) {
		if (!TryShut(door)) waiting[door] = Tries;
	}

	private static bool TryShut(Point door) {
		if (!WorldGen.CloseDoor(door.X, door.Y, false)) return false;
		NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 1, door.X, door.Y);
		return true;
	}

	public override void PostUpdateWorld() {
		if (waiting.Count == 0 || Main.GameUpdateCount % 30 != 0) return;
		foreach (Point door in new List<Point>(waiting.Keys))
			if (TryShut(door) || --waiting[door] <= 0)
				waiting.Remove(door);
	}

	public override void ClearWorld() => waiting.Clear();
}
