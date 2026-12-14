using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hallow;

public class PlumeSlash : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;
	private bool dropped;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 24;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 22;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 12;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Projectile.velocity *= 0.94f;
		Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.25f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (!dropped) {
			dropped = true;
			FallenFeather.Drop(Projectile, target.Center, FallenFeather.StyleMelee, Projectile.damage, Projectile.knockBack);
		}
	}

	public override void OnKill(int timeLeft) {
		if (!dropped)
			FallenFeather.Drop(Projectile, Projectile.Center, FallenFeather.StyleMelee, Projectile.damage, Projectile.knockBack);
	}
}
