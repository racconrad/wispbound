using System;

namespace Wispbound.Common.Minions;

internal static class OrderRules
{
	// An order is worth this many of the minion's own hits, however many shots carry it, so it grows with progression
	// and no kind gets more than another.
	public const float Budget = 3f;
	public const int Wait = 600, FrogHeal = 5;

	public static int ShotDamage(int minionDamage, int count) => Math.Max(1, (int)(minionDamage * Budget / count));

	// Share of all summon damage that came from orders.
	public static int Share(long orders, long total) => total <= 0 ? 0 : (int)Math.Round(100.0 * orders / total);
}
