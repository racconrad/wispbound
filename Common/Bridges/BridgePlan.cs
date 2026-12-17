using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.Items.Bridges;
using Wispbound.Content.Tiles.Bridges;

namespace Wispbound.Common.Bridges;

public enum BridgeFault { None, TooShort, TooLong, TooSteep, TooFar, Blocked, NoSupport }

public readonly record struct Plank(int X, int Y, byte Slope);

/// <summary>Where the planks of a bridge go and whether they may. Shared by the preview, the client and the server.</summary>
public static class BridgePlan
{
	public const int MaxLength = 60, ReachTiles = 30, SnapRange = 12;

	public static int TileOf(bool rope) => rope ? ModContent.TileType<RopeBridgeTile>() : ModContent.TileType<ObsidianBridgeTile>();
	public static int ItemOf(bool rope) => rope ? ModContent.ItemType<PortableRopeBridge>() : ModContent.ItemType<PortableObsidianBridge>();

	private static bool Solid(int x, int y) => WorldGen.InWorld(x, y, 5) && Main.tile[x, y].HasUnactuatedTile && Main.tileSolid[Main.tile[x, y].TileType];
	private static bool Free(int x, int y) => WorldGen.InWorld(x, y, 5) && (!Main.tile[x, y].HasTile || Main.tileCut[Main.tile[x, y].TileType]);
	private static bool Supported(Point p) => Solid(p.X, p.Y + 1) || Solid(p.X - 1, p.Y) || Solid(p.X + 1, p.Y);

	/// <summary>The free tile resting on the ground nearest the cursor; the player's foot row at that column when there is none.</summary>
	public static Point Snap(Point cursor, Player player) {
		if (Solid(cursor.X, cursor.Y)) {
			for (int k = 1; k <= SnapRange; k++)
				if (!Solid(cursor.X, cursor.Y - k)) return new(cursor.X, cursor.Y - k);
		}
		else {
			for (int k = 0; k <= SnapRange; k++)
				if (Solid(cursor.X, cursor.Y + k + 1)) return new(cursor.X, cursor.Y + k);
		}
		Point foot = new(cursor.X, (int)(player.Bottom.Y / 16f) - 1);
		return Free(foot.X, foot.Y) && Supported(foot) ? foot : cursor;
	}

	public static BridgeFault Anchor(Player player, Point a) {
		if (player.Center.DistanceSQ(a.ToWorldCoordinates()) > MathF.Pow(ReachTiles * 16f, 2)) return BridgeFault.TooFar;
		if (!Free(a.X, a.Y)) return BridgeFault.Blocked;
		return Supported(a) ? BridgeFault.None : BridgeFault.NoSupport;
	}

	public static BridgeFault Check(Player player, Point a, Point b, Plank[] path) {
		int dx = Math.Abs(b.X - a.X), dy = Math.Abs(b.Y - a.Y);
		if (dx < 1) return BridgeFault.TooShort;
		if (dx > MaxLength) return BridgeFault.TooLong;
		if (dy > dx) return BridgeFault.TooSteep;
		BridgeFault anchor = Anchor(player, a);
		if (anchor != BridgeFault.None) return anchor;
		foreach (Plank p in path)
			if (!Free(p.X, p.Y)) return BridgeFault.Blocked;
		return Supported(b) ? BridgeFault.None : BridgeFault.NoSupport;
	}

	/// <summary>The planks from a to b. The rope sags a parabola eighth of its length; no neighbouring planks differ by more than one tile so slopes can join them.</summary>
	public static Plank[] Path(Point a, Point b, bool rope) {
		int dx = Math.Clamp(b.X - a.X, -MaxLength, MaxLength), dir = dx < 0 ? -1 : 1, n = Math.Abs(dx) + 1;
		int endY = a.Y + Math.Clamp(b.Y - a.Y, -(n - 1), n - 1);
		float sag = rope ? (n - 1) / 8f : 0f;
		int[] y = new int[n];
		for (int i = 0; i < n; i++) {
			float t = n == 1 ? 0f : i / (float)(n - 1);
			int ideal = (int)MathF.Round(a.Y + (endY - a.Y) * t + sag * 4f * t * (1f - t));
			// Stay reachable from both ends and within one tile of the previous plank.
			int lo = Math.Max(a.Y - i, endY - (n - 1 - i)), hi = Math.Min(a.Y + i, endY + (n - 1 - i));
			if (i > 0) { lo = Math.Max(lo, y[i - 1] - 1); hi = Math.Min(hi, y[i - 1] + 1); }
			y[i] = Math.Clamp(ideal, lo, hi);
		}
		Plank[] path = new Plank[n];
		for (int i = 0; i < n; i++) {
			bool lowPrev = i > 0 && y[i - 1] > y[i], lowNext = i < n - 1 && y[i + 1] > y[i];
			bool lowLeft = dir > 0 ? lowPrev : lowNext, lowRight = dir > 0 ? lowNext : lowPrev;
			// Slope 1 falls to the right, slope 2 rises to the right: the raised plank leans toward its lower neighbour.
			path[i] = new(a.X + dir * i, y[i], (byte)(lowLeft == lowRight ? 0 : lowLeft ? 2 : 1));
		}
		return path;
	}
}
