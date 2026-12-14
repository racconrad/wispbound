using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hallow;

public class QuillArrow : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.arrow = true;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 300;
	}

	public override void AI() {
		Projectile.velocity.Y += 0.08f;
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.35f, 0.25f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		Player owner = Main.player[Projectile.owner];
		Vector2 towardOwner = (owner.Center - target.Center).SafeNormalize(Vector2.Zero) * 32f;
		FallenFeather.Drop(Projectile, target.Center + towardOwner, FallenFeather.StyleRanged, Projectile.damage, Projectile.knockBack);
	}
}
