using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Underworld;

public class AshEruption : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 80;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = 12;
	}

	public override bool? CanDamage() => Projectile.timeLeft > 8 ? null : false;

	public override bool? Colliding(Rectangle hitbox, Rectangle target) => hitbox.Intersects(target)
		&& Collision.CanHitLine(Projectile.Center, 1, 1, target.Center.ToVector2(), 1, 1);

	// The sprite is smaller than the blast hitbox, so the default top-left alignment would miss the ash.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity,
			0f, texture.Size() / 2f, Projectile.scale, SpriteEffects.None);
		return false;
	}

	public override void AI() {
		Projectile.alpha = (12 - Projectile.timeLeft) * 20;
		if (Main.netMode == NetmodeID.Server) return;
		Lighting.AddLight(Projectile.Center, 0.9f, 0.4f, 0.1f);
		for (int i = 0; i < 3; i++) {
			Vector2 velocity = new(Main.rand.NextFloat(-3f, 3f), Main.rand.NextFloat(-5f, -1f));
			VfxArt.SpawnDust(Projectile.Center, velocity, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
		}
	}
}
