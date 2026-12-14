using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A shaft of moonlight falling through roofs until it reaches the marked height. ai[0]: that height.
public class MoonRainProj : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.JestersArrow;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 90;
		Projectile.tileCollide = false;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		if (Projectile.Center.Y >= Projectile.ai[0]) Projectile.tileCollide = true;
		Lighting.AddLight(Projectile.Center, 0.3f, 0.4f, 0.7f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center, Projectile.velocity * 0.1f, new Color(200, 220, 255), 0.8f, 16, 0.92f).Emit();
	}

	public override Color? GetAlpha(Color lightColor) => new Color(200, 220, 255, 80);
}
