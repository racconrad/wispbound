using Terraria.ID;

namespace Wispbound.Common.Flails;

// The spin of the game's nine maces: how long to each level and what a throw from it is worth.
internal static class FlailRules
{
	public const int Strong = 60, Full = 120;
	public const float SpinBonus = 0.5f, Secondary = 0.4f;

	private static readonly (float Reach, float Damage)[] Throws = { (0.3f, 0.7f), (1f, 1f), (1.1f, 1.4f) };

	public static int Level(int spin) => spin >= Full ? 3 : spin >= Strong ? 2 : 1;

	public static float Reach(int level) => Throws[level - 1].Reach;

	public static float Damage(int level) => Throws[level - 1].Damage;

	public static bool IsFlail(int projectile) => projectile is ProjectileID.Mace or ProjectileID.FlamingMace or ProjectileID.BallOHurt
		or ProjectileID.TheMeatball or ProjectileID.BlueMoon or ProjectileID.Sunfury or ProjectileID.TheDaoofPow
		or ProjectileID.FlowerPow or ProjectileID.DripplerFlail;
}
