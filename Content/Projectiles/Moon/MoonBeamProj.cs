using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// The column of moonlight she arrives in: it falls from the sky, strikes the ground, opens wide and closes again.
public class MoonBeamProj : ModProjectile
{
	private const int Duration = 160, Fall = 30, Close = 40, Widest = 30;
	private static readonly Color Silver = new(190, 214, 255);

	public override string Texture => "Terraria/Images/Item_" + ItemID.FallenStar;

	// Drawn even with its foot far off screen, or the shaft would vanish while still in view.
	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 4000;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Duration;
	}

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	private int Age => Duration - Projectile.timeLeft;

	private float Width => Age < Fall ? 0.15f
		: MathHelper.SmoothStep(0.15f, 1f, (Age - Fall) / 14f) * MathHelper.SmoothStep(0f, 1f, Projectile.timeLeft / (float)Close);

	public override void AI() {
		if (Main.dedServ) return;
		int age = Age;
		if (age == 1) SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
		if (age == Fall) {
			SoundEngine.PlaySound(SoundID.Item4, Projectile.Center);
			for (int i = 0; i < 50; i++)
				new SparkParticle(Projectile.Center, new Vector2(Main.rand.NextFloat(-7f, 7f), -Main.rand.NextFloat(0f, 2.5f)),
					Silver, 1.1f, Main.rand.Next(24, 44), 0.92f).Emit();
		}
		for (float y = 0f; y < 320f; y += 80f)
			Lighting.AddLight(Projectile.Center - new Vector2(0f, y), 0.8f * Width, 0.9f * Width, 1.2f * Width);
		if (age < Fall) return;
		for (int i = 0; i < 3; i++)
			new SparkParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-Widest, Widest) * Width, -Main.rand.NextFloat(0f, 420f)),
				new Vector2(0f, Main.rand.NextFloat(-2f, -0.5f)), Silver, 0.8f, 28, 0.98f).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 foot = Projectile.Center - Main.screenPosition;
		// From above the top of the screen, so it never shows an end up there.
		float top = -200f, t = Math.Min(1f, Age / (float)Fall);
		float bottom = MathHelper.Lerp(top, foot.Y, t * t);
		if (bottom <= top) return false;
		int half = Math.Max(2, (int)(Widest * Width) / 2 * 2);
		Shaft(foot.X, top, bottom, half, Silver * 0.14f);
		Shaft(foot.X, top, bottom, half * 2 / 3, Silver * 0.18f);
		Shaft(foot.X, top, bottom, Math.Max(2, half / 4), Color.White * 0.55f * Math.Min(1f, Projectile.timeLeft / (float)Close));
		return false;
	}

	private static void Shaft(float x, float top, float bottom, int half, Color color) =>
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value,
			new Rectangle((int)x - half, (int)top, half * 2, (int)(bottom - top)), new Rectangle(0, 0, 1, 1), color with { A = 0 });
}
