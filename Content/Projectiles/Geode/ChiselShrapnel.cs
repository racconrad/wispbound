using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Geode;

public class ChiselShrapnel : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.timeLeft = 23;
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = 12;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.1f;
		Projectile.rotation = Projectile.velocity.ToRotation();
	}
}
