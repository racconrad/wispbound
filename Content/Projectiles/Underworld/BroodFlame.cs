using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Underworld;

public class BroodFlame : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

	public override void SetDefaults() {
		Projectile.width = 14;
		Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.timeLeft = 36;
		Projectile.penetrate = 1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.light = 0.35f;
	}

	public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);
}
