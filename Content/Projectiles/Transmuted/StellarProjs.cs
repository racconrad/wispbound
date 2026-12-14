using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// A star thrown from the blade: it slows down and goes off as a small nova.
public class NovaStarProj : BurstingProj
{
	internal static readonly Color Gold = new(255, 215, 90), Cream = new(255, 245, 200);

	protected override int Blast => 90;
	protected override Color Glow => Gold;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.DamageType = DamageClass.Melee;
		Projectile.timeLeft = 40;
	}

	protected override void Fly() {
		Projectile.velocity *= 0.965f;
		if (Main.rand.NextBool(3))
			new TwinkleParticle(Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), Cream, 6f, 18).Emit();
	}

	protected override void Exploded() {
		for (int i = 0; i < 5; i++) {
			Vector2 way = (i * MathHelper.TwoPi / 5f).ToRotationVector2();
			new TwinkleParticle(Projectile.Center + way * 14f, i % 2 == 0 ? Gold : Cream, 12f, 24, way * 5f).Emit();
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitY);
		for (int i = 3; i >= 1; i--)
			MoonPixels.Disc(Main.spriteBatch, Projectile.Center + back * i * 9f, 6f - i * 1.4f, Gold, i > 1);
		float turn = Main.GameUpdateCount * 0.25f;
		MoonPixels.Star(Main.spriteBatch, Projectile.Center, 16f, Gold, turn);
		MoonPixels.Star(Main.spriteBatch, Projectile.Center, 9f, Cream, turn + 0.8f);
		return false;
	}
}
