using System;
using Terraria.GameContent.Events;

namespace Wispbound.Common.VanillaEvents.Eternia;

// Every number that grows with the army's level (1 to 3, the last one).
internal static class EterniaLevel
{
	internal static int Tier => Math.Clamp(DD2Event.OngoingDifficulty, 1, 3);

	private static T ByTier<T>(T one, T two, T three) => Tier switch { 1 => one, 2 => two, _ => three };

	internal static int StarDamage => ByTier(45, 120, 280);
	internal static int ShieldPercent => ByTier(10, 18, 28);
	internal static int ShieldTicks => ByTier(60 * 20, 60 * 25, 60 * 30);
	internal static int SweepDamage => ByTier(30, 90, 200);
	internal static float SweepShove => ByTier(10f, 13f, 16f);
	internal static int LaserPercent => ByTier(15, 20, 25);
	internal static int MendPercent => ByTier(6, 12, 20);
	internal static int StasisTicks => ByTier(180, 270, 360);
	internal static float StasisSlow => ByTier(0.35f, 0.5f, 0.65f);
	internal static int PurgeBossDamage => 100 * Tier;
	internal static int FuryTicks => ByTier(360, 480, 600);
	internal static float FuryBonus => ByTier(0.3f, 0.45f, 0.6f);
	internal static int AegisTicks => ByTier(180, 270, 360);

	// Per upgrade taken.
	internal static int DamagePercent => ByTier(5, 8, 10);
	internal static int Pierce => ByTier(3, 5, 7);
	internal static int FlameTicks => ByTier(60, 120, 180);
	internal static int IchorTicks => ByTier(60, 90, 120);
}
