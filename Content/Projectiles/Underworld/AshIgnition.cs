using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Underworld;

public class AshIgnition : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) =>
		projectile.ModProjectile is TriMawFlame or BroodFlame || projectile.type is
			ProjectileID.FireArrow or ProjectileID.HellfireArrow or ProjectileID.Flamelash or ProjectileID.BallofFire
			or ProjectileID.ImpFireball or ProjectileID.Flames or ProjectileID.EyeFire or ProjectileID.CursedFlameFriendly
			or ProjectileID.CursedArrow or ProjectileID.CursedBullet or ProjectileID.CursedDartFlame
			or ProjectileID.MolotovFire or ProjectileID.MolotovFire2 or ProjectileID.MolotovFire3 or ProjectileID.Volcano
			or ProjectileID.ShadowFlameArrow or ProjectileID.ShadowFlame or ProjectileID.ShadowFlameKnife or ProjectileID.HelFire
			or ProjectileID.SpiritFlame or ProjectileID.InfernoFriendlyBolt or ProjectileID.InfernoFriendlyBlast
			or ProjectileID.DD2FlameBurstTowerT1Shot or ProjectileID.DD2FlameBurstTowerT2Shot or ProjectileID.DD2FlameBurstTowerT3Shot
			or ProjectileID.DD2BetsyFireball or ProjectileID.DD2BetsyFlameBreath or ProjectileID.FireWhip
			or ProjectileID.FireWhipProj or ProjectileID.Daybreak or ProjectileID.DaybreakExplosion;

	public override void PostAI(Projectile projectile) {
		if (projectile.friendly && !projectile.hostile) AshMote.IgniteTouching(projectile.Hitbox, projectile.owner);
	}
}
