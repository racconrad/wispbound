using System;

namespace Wispbound.Content.Projectiles.VanillaBoss.Tricks;

internal static class TrickMath
{
	// How far from the centre a spiralling shot is after `age` of `life` ticks.
	public static float Spiral(int age, int life, float start) => start * (1f - Math.Clamp(age / (float)life, 0f, 1f));

	// Share of the launch speed left: it stops at `turn` and then comes back.
	public static float Return(int age, int turn) => Math.Max(-1.3f, 1f - age / (float)turn);

	// What the watching eye counts as moving: walking or rising. Falling cannot be helped.
	public static bool Caught(float velocityX, float velocityY) => Math.Abs(velocityX) > 1f || velocityY < -1f;
}
