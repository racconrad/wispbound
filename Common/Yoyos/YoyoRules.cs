using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Yoyos;

public static class YoyoRules
{
	public const int MaxCharges = 5, IdleLimit = 300;
	public const float BurstDamage = 1.5f;
	private const int SmallShot = 32 * 32, DamageCap = 80;

	public static bool IsYoyo(Projectile projectile) => projectile.aiStyle == ProjAIStyleID.Yoyo;

	// Telegraphed boss attacks live in a Boss namespace and are never swatted; big shots and rays are left alone too.
	public static bool Deflectable(Projectile shot) => shot.active && shot.hostile && shot.damage > 0 && shot.damage <= DamageCap
		&& shot.width * shot.height <= SmallShot && shot.ModProjectile?.GetType().Namespace?.Contains(".Boss") != true;
}
