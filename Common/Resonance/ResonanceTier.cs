using System;

namespace Wispbound.Common.Resonance;

// How strong a weapon's resonance is, from its rarity. Free of game types so it can be tested.
internal static class ResonanceTier
{
	// Nothing, gear included, makes reactions come faster than this.
	public const int FastestCooldown = 90;

	// Blue to orange, light red to light purple, lime and beyond; white and gray have none.
	public static int Of(int rarity) => rarity switch {
		-11 or -12 or -13 => 1, // quest, expert and master
		< 1 => 0,
		<= 3 => 1,
		<= 6 => 2,
		_ => 3
	};

	public static float Damage(int tier) => tier switch { 1 => 0.25f, 2 => 0.40f, 3 => 0.60f, _ => 0f };

	public static int Cooldown(int tier) => tier switch { 1 => 180, 2 => 135, _ => FastestCooldown };

	public static float Effects(int tier) => tier switch { 1 => 0.25f, 2 => 0.50f, _ => 0.75f };

	// Area and particle size shrink with the square root, so the covered area follows the share of effects.
	public static float Reach(int tier) => MathF.Sqrt(Effects(tier));
}
