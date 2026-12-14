using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Mushroom;

public partial class RingSporeArrow
{
	private static readonly Color Glow = new(112, 200, 255);
	private static readonly Color Cap = new(56, 104, 232);
	private bool born;

	private void Shed() {
		if (Main.dedServ) return;
		if (!born) {
			born = true;
			FlakeParticle.Spray(Flake.Grain, Projectile.Center, Glow, IsEcho ? 4 : 8, 2f, -0.04f);
		}
		// Spores float upwards from the arrow's path.
		if (Main.rand.NextBool(2))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + Main.rand.NextVector2Circular(5f, 5f),
				new Vector2(0f, -0.5f), Main.rand.NextBool() ? Glow : Cap, 30, -0.02f);
	}

	private void Burst() {
		if (Main.dedServ) return;
		new RingParticle(Projectile.Center, Cap, 4f, 30f, 16).Emit();
		FlakeParticle.Spray(Flake.Snow, Projectile.Center, Glow, 10, 2.5f, -0.02f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitX);
		for (int i = 0; i < 5; i++)
			PixelShapes.Line(Main.spriteBatch, Projectile.Center + back * (i * 8f), Projectile.Center + back * (i * 8f + 6f),
				Glow * (0.65f * (1f - i / 5f)));
		return true;
	}
}
