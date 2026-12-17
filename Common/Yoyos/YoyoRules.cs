using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Yoyos;

public static class YoyoRules
{
	public const int MaxCharges = 5, IdleLimit = 300;
	public const float BurstDamage = 1.5f;
	private const int SmallShot = 32, DamageCap = 80;

	// Other mods' yoyos are left as their authors made them.
	public static bool IsYoyo(Projectile projectile) => projectile.aiStyle == ProjAIStyleID.Yoyo && (projectile.ModProjectile == null || projectile.ModProjectile.Mod is Wispbound);

	// Telegraphed boss attacks live in a Boss namespace and are never swatted; big shots and rays are left alone too.
	// The server drops a shot with the sword rules (SwordDeflect.Read), so these must be at least as strict or the shot would live on there.
	public static bool Deflectable(Projectile shot) => shot.active && shot.hostile && !shot.friendly && shot.damage > 0 && shot.damage <= DamageCap
		&& shot.width <= SmallShot && shot.height <= SmallShot && shot.velocity.LengthSquared() > 1.5f && shot.ModProjectile?.GetType().Namespace?.Contains(".Boss") != true;
}
