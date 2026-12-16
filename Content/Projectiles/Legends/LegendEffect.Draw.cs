using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Legends;

public partial class LegendEffect
{
	private Color Light => Mode switch {
		Kind.Scythe or Kind.Shadow => new Color(170, 90, 245),
		Kind.Pillar => new Color(255, 140, 40),
		_ => new Color(120, 220, 255),
	};

	private void Shed() {
		trail.Record(Projectile.Center);
		Lighting.AddLight(Projectile.Center, Light.ToVector3() * 0.7f);
		if (Mode == Kind.Pillar) {
			for (int i = 0; i < 5; i++)
				Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-18f, 18f), 0f), DustID.Torch,
					new Vector2(0f, -Main.rand.NextFloat(5f, 14f)), 40, default, 2.4f).noGravity = true;
			new SparkParticle(Projectile.Bottom, new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(6f, 14f)), Light, 1.3f, 20, 0.94f).Emit();
		}
		else if (Mode == Kind.Shadow)
			Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(24f, 24f), DustID.Shadowflame,
				-Projectile.velocity * 0.15f, 60, default, 1.6f).noGravity = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Mode == Kind.Pillar) {
			for (int i = 0; i < 5; i++)
				VfxTextures.Bloom(Main.spriteBatch, Projectile.Bottom - new Vector2(0f, i * 30f) - Main.screenPosition, Light,
					44f - i * 4f, 0.5f * Projectile.timeLeft / 36f);
			return false;
		}
		Texture2D texture = Sprite();
		Vector2 origin = texture.Size() / 2f;
		VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Light, Projectile.width + 16f, 0.55f);
		for (int i = System.Math.Min(trail.Count, 7) - 1; i >= 1; i--)
			Main.EntitySpriteDraw(texture, trail.Sample(i) - Main.screenPosition, null, Light with { A = 30 } * (0.55f * (1f - i / 7f)),
				Projectile.rotation, origin, 1f, SpriteEffects.None);
		Color body = Color.Lerp(Color.White, Light, Mode == Kind.Scythe ? 0.2f : 0.6f) with { A = 180 };
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, body, Projectile.rotation, origin, 1f, SpriteEffects.None);
		return false;
	}

	private Texture2D Sprite() {
		if (Mode == Kind.Sword) {
			Main.instance.LoadItem(ItemID.EnchantedSword);
			return TextureAssets.Item[ItemID.EnchantedSword].Value;
		}
		int type = Mode == Kind.Scythe ? ProjectileID.DemonScythe : ProjectileID.TerraBeam;
		Main.instance.LoadProjectile(type);
		return TextureAssets.Projectile[type].Value;
	}
}
