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

	public static int Charge(int useTime) => Math.Clamp(useTime * 3 / 2, 30, 70);
}
