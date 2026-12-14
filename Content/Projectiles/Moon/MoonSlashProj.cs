using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Moon.Ui;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A flying crescent: the vanilla waxing moon turned into its flight, with fading copies behind it.
public class MoonSlashProj : ModProjectile
{
	private const int Crescent = 5, Ghosts = 4;
	private static readonly Color Silver = new(200, 220, 255);

	public override string Texture => "Terraria/Images/Item_" + ItemID.FallenStar;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 32;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = 3;
		Projectile.timeLeft = 45;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.8f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center + Main.rand.NextVector2Circular(12f, 20f), Projectile.velocity * 0.15f, Silver, 0.8f, 18, 0.92f).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		for (int i = Ghosts; i >= 0; i--)
			MoonArt.Turned(Main.spriteBatch, Crescent, Projectile.Center - Projectile.velocity * i * 1.2f - Main.screenPosition,
				Silver * (i == 0 ? 1f : 0.45f * (1f - i / (Ghosts + 1f))), Projectile.rotation);
		return false;
	}
}
