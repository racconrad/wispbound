using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs.Golem;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.GlobalProjectiles;

/// <summary>The Golem's beams and fireballs drag light behind them so their paths can be read.</summary>
public class GolemShotTrails : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) =>
		projectile.type is ProjectileID.EyeBeam or ProjectileID.Fireball;

	public override void PostAI(Projectile projectile) {
		if (!projectile.hostile || GolemPhases.Body == null) return;
		PixelTrail.Emit(projectile.Center, projectile.velocity,
			projectile.type == ProjectileID.EyeBeam ? DustID.GoldFlame : DustID.Torch, 3f, 1.1f);
	}
}
