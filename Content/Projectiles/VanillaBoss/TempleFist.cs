using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.VanillaBoss;

/// <summary>A stone fist the Golem throws from its shoulder onto a marked spot. ai[0], ai[1] are that spot.</summary>
public class TempleFist : ModProjectile
{
	public const float Gravity = 0.3f;

	public override string Texture => "Terraria/Images/NPC_" + NPCID.GolemFistLeft;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 32;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 240;
	}

	private static readonly Color Ember = new(255, 150, 40);

	public override bool PreDraw(ref Color lightColor) {
		Texture2D fist = TextureAssets.Projectile[Type].Value;
		for (int i = 4; i > 0; i--)
			Main.spriteBatch.Draw(fist, Projectile.Center - Projectile.velocity * i * 1.6f - Main.screenPosition, null,
				new Color(Ember.R, Ember.G, Ember.B, 0) * (0.5f / i), Projectile.rotation, fist.Size() / 2f, 1f, SpriteEffects.None, 0f);
		DangerGlow.Halo(Projectile.Center, Ember, 76f);
		lightColor = Color.White;
		return true;
	}

	public override void AI() {
		Projectile.velocity.Y += Gravity;
		// The sprite points left.
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.Pi;
		PixelTrail.Emit(Projectile.Center, Projectile.velocity, DustID.GoldFlame, 10f, 1.6f);
		if (Projectile.velocity.Y > 0f && Projectile.Bottom.Y >= Projectile.ai[1])
			Projectile.Kill();
	}

	public override void OnKill(int timeLeft) {
		SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Projectile.Center);
		for (int i = 0; i < 16; i++)
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.t_Golden);
	}
}
