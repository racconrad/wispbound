using System;

namespace Wispbound.Common.Systems.Mire;

// The swamp's profile in tiles, relative to its centre: a round dome with a ragged rim, a rolling bed of mud and a water line
// that leaves pools and islands. Pure arithmetic so it can be checked without a world.
public static class MireShape
{
	public const int MinRadius = 50;

	public static int Radius(int worldWidth) => worldWidth < 5200 ? 60 : worldWidth < 7400 ? 75 : 90;

	// The biggest radius up to wanted that fits the free width and height around the centre; 0 when even the smallest does not.
	public static int Fit(int wanted, int width, int height) {
		int fits = Math.Min(wanted, (int)(Math.Min(width, height) / 2.3f));
		return fits >= MinRadius ? fits : 0;
	}

	public static int WaterLine(int r) => r / 3;

	// How far the rim can reach from the centre, lining included.
	public static int Reach(int r) => (int)(r * 1.07f) + 4;

	// Rows of rich mahogany ledges, ten tiles apart.
	public static int[] PlatformRows(int r) => [WaterLine(r) - 10, WaterLine(r) - 20, WaterLine(r) - 30];

	// Smooth bumps in -1..1 from two seeded waves.
	public static float Noise(int x, float a, float b) => MathF.Sin(x * 0.09f + a) * 0.6f + MathF.Sin(x * 0.23f + b) * 0.4f;

	// The rim at the direction of (dx, dy): the radius with roots and outcrops, within 7% of it.
	public static float Rim(int r, int dx, int dy, float a, float b) {
		float angle = MathF.Atan2(dy, dx);
		return r * (1f + 0.07f * (MathF.Sin(angle * 5f + a) * 0.6f + MathF.Sin(angle * 12f + b) * 0.4f));
	}

	public static bool Inside(int r, int dx, int dy, float a, float b, int pad = 0) {
		float rim = Rim(r, dx, dy, a, b) + pad;
		return dx * dx + dy * dy <= rim * rim;
	}

	// The first mud row. Below the water line it is a pool, above it an island.
	public static int Bed(int r, float noise) => WaterLine(r) + 1 + (int)Math.Round(5f * noise);
}
