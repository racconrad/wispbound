using System;

namespace Wispbound.Common.Systems.Mire;

// The swamp's profile in tiles, relative to its centre: a flat ellipse of ceiling, a rolling bed of mud and a water line
// that leaves pools and islands. Pure arithmetic so it can be checked without a world.
public static class MireShape
{
	public const int Rx = 100, Ry = 30, WaterLine = 6;
	public static readonly int[] PlatformRows = [-18, -9];

	public static float Hull(int dx) => MathF.Sqrt(Math.Max(0f, 1f - dx * dx / (float)(Rx * Rx)));

	// Smooth bumps in -1..1 from two seeded waves.
	public static float Noise(int x, float a, float b) => MathF.Sin(x * 0.09f + a) * 0.6f + MathF.Sin(x * 0.23f + b) * 0.4f;

	public static bool Carves(int dx) => Math.Abs(dx) <= 94;

	public static int Ceiling(int dx, float noise) => -(int)(Ry * Hull(dx) * (0.92f + 0.08f * noise));

	// The first mud row. Below the water line it is a pool, above it an island.
	public static int Bed(float noise) => WaterLine + 1 + (int)Math.Round(5f * noise);

	public static int Bottom(int dx) => (int)(Ry * 0.5f * Hull(dx)) + 12;
}
