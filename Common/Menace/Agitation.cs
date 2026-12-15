using System;

namespace Wispbound.Common.Menace;

// How worked up the world is around one player, 0 to 100, and what that does. Free of game types so it can be tested.
internal static class Agitation
{
	public const float Max = 100f, Kill = 0.8f, Chest = 4f, Break = 12f;
	// Lost each second: slowly in the wild, quickly at home.
	public const float Cooling = 0.15f, Resting = 1f;

	public static float Add(float value, float amount) => Math.Clamp(value + amount, 0f, Max);

	// A death takes a third, so it never piles up on somebody who is already losing.
	public static float Death(float value) => value * 2f / 3f;

	public static float Life(float value, bool master) => value / Max * (master ? 0.40f : 0.25f);

	public static float Damage(float value, bool master) => value / Max * (master ? 0.25f : 0.15f);

	public static float Spawns(float value, bool master) => value / Max * (master ? 0.50f : 0.30f);
}
