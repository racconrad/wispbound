using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Desert;

public class HeatShimmerWave : ModProjectile, IMarkSource
{
	private const int MaxLifetime = 22;

	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = 36;
		Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = 2;
		Projectile.timeLeft = MaxLifetime;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 14;
	}

	public override void AI() {
		Projectile.velocity *= 0.94f;
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (Main.dedServ)
			return;

		Lighting.AddLight(Projectile.Center, 0.45f, 0.36f, 0.14f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Texture2D texture = TextureAssets.Projectile[Type].Value;
		float fade = MathHelper.Clamp(Projectile.timeLeft / 8f, 0f, 1f);
		Color color = new Color(255, 232, 165, 210) * (0.85f * fade);
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color,
			Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None);
		return false;
	}
}
