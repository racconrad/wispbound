using System;

namespace Wispbound.Common.Arsenal;

// Magazine, reload and charge follow the weapon's own speed: fast ones hold more and ready sooner.
internal static class ArsenalScale
{
	// Ticks of fire a magazine lasts, its fewest and most rounds, and the reload and rounds of an average weapon.
	public static (int Rounds, int Reload) Magazine(int useTime, int burst, int min, int max, int reload, int usual) {
		int time = Math.Max(1, useTime);
		int rounds = Math.Clamp((int)Math.Round(burst / (float)time, MidpointRounding.AwayFromZero), min, max);
		return (rounds, (int)(reload * Math.Clamp(time * usual / (float)burst, 0.7f, 1.4f)));
	}

	// The stretch of a reload, 50% to 65% of it, where a press finishes it at once.
	public static bool Sweet(int done, int time) => done * 100 >= time * 50 && done * 100 <= time * 65;

	// A press outside it adds a tenth of what was left; never back to the start, which would restart the reload.
	public static int Fumble(int done, int time) => Math.Max(1, done - (time - done) / 10);

	public static int Charge(int useTime) => Math.Clamp(useTime * 3 / 2, 30, 70);
}
