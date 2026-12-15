using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Town.Routines;

/// <summary>Picks what to do next, by the hour, the weather and the person's tastes.</summary>
internal static class TownPlan
{
	public static bool TryPick(NPC npc, out int activity, out Spot spot, out TownWalker walker) {
		Point cell = TownWalker.CellOf(npc);
		bool housed = !npc.homeless;
		Point home = housed ? new(npc.homeTileX, npc.homeTileY - 1) : cell;
		int reachX = housed ? 30 : 20, reachY = housed ? 20 : 10;
		(int[] likes, _, bool owl) = Activities.Of(npc.type);
		bool night = !Main.dayTime, away = housed && (Math.Abs(cell.X - home.X) > reachX || Math.Abs(cell.Y - home.Y) > 3);
		// Night or rain calls them back first, up or down the stairs.
		if (away && (night || Main.raining) && TownSpots.Stands(home.X, home.Y)) {
			activity = Activities.GoHome;
			spot = new(home.X, home.Y, home.X * 16f + 8f, npc.direction);
			walker = TownWalker.To(npc, spot);
			if (walker != null) return true;
		}
		var bag = new List<int>();
		for (int i = 0; i < Activities.GoHome; i++) {
			Activity option = Activities.All[i];
			if (option.When == (night ? Hours.Day : Hours.Night)) continue;
			if (option.Where is Place.Sky or Place.Water && Main.raining) continue;
			if (i == Activities.Sleep && (owl || !housed)) continue;
			int weight = Array.IndexOf(likes, i) >= 0 ? 6 : option.Where == Place.Here ? 1 : 2;
			if (i == Activities.Sleep) weight = 14;
			for (int n = 0; n < weight; n++) bag.Add(i);
		}
		for (int attempt = 0; attempt < 5 && bag.Count > 0; attempt++) {
			activity = bag[Main.rand.Next(bag.Count)];
			int chosen = activity;
			bag.RemoveAll(i => i == chosen);
			Activity option = Activities.All[activity];
			walker = null;
			if (option.Where == Place.Here) {
				spot = new(cell.X, cell.Y, npc.Center.X, npc.direction);
				return true;
			}
			if (!TownSpots.TryFind(option, home, reachX, reachY, out spot) || Taken(npc, spot)) continue;
			walker = TownWalker.To(npc, spot);
			if (walker != null) return true;
		}
		(activity, spot, walker) = (-1, default, null);
		return false;
	}

	// One bed, one sleeper; and nobody stands inside anybody else.
	private static bool Taken(NPC npc, Spot spot) {
		Vector2 at = new(spot.X * 16f + 8f, (spot.Y + 1) * 16f);
		foreach (NPC other in Main.ActiveNPCs)
			if (other.whoAmI != npc.whoAmI && other.townNPC && (other.Bottom.WithinRange(at, 24f)
				|| other.TryGetGlobalNPC(out TownRoutine routine) && routine.Holds(at)))
				return true;
		return false;
	}
}
