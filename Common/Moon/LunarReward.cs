using System;

namespace Wispbound.Common.Moon;

// How many tributes a boss pays. No game types here, so it can be tested outside the game.
public static class LunarReward
{
	// The first kill pays well, every later one 40% less, never under a quarter of the first.
	private const int First = 40;

	public static int Normal(int kills) => Math.Max(First / 4, (int)Math.Round(First * Math.Pow(0.6, kills)));

	// The lunar version of a boss always pays half as much again as a first kill.
	public const int Lunar = First * 3 / 2;
}
