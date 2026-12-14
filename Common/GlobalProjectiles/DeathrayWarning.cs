using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Rays;

namespace Wispbound.Common.GlobalProjectiles;

// Moon Lord's death ray appears already burning and then sweeps: this marks where the sweep is headed.
public sealed class DeathrayWarning : GlobalProjectile
{
	// vanilla ends the ray by this count, and turns it by ai[0] every tick
	private const float Lifetime = 180f;
	private const int Step = 20;

	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) => entity.type == ProjectileID.PhantasmalDeathray;

	public override bool PreDraw(Projectile ray, ref Color lightColor) {
		Vector2 from = ray.Center - Main.screenPosition, now = ray.velocity.SafeNormalize(Vector2.UnitY);
		for (int i = 1; i <= 3; i++) {
			float ticks = Math.Min(i * Step, Lifetime - ray.localAI[0]);
			if (ticks <= (i - 1) * Step) break;
			RayWarning.Draw(Main.spriteBatch, from, from + now.RotatedBy(ray.ai[0] * ticks) * 2400f,
				new Color(90, 240, 210), 36f, 1f - i * 0.22f);
		}
		return true;
	}
}
