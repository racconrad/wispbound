using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Ocean;

public partial class TideFlood
{
	private static readonly Color Deep = new(23, 94, 175);
	private static readonly Color Water = new(49, 164, 236);
	private static readonly Color Foam = new(158, 255, 248);

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 8;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	private void Spray() {
		if (Main.rand.NextBool(2))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), -10f),
				new Vector2(Projectile.velocity.X * 0.1f, -Main.rand.NextFloat(1f, 3f)), Main.rand.NextBool() ? Foam : Water, 22, 0.18f);
	}

	private void Splash(Vector2 at, int drops, float speed) {
		if (Main.dedServ) return;
		new RingParticle(at, Water, 6f, 36f, 14, aspect: new Vector2(1.5f, 0.4f)).Emit();
		FlakeParticle.Spray(Flake.Grain, at, Water, drops, speed, 0.25f);
		FlakeParticle.Spray(Flake.Grain, at, Foam, drops / 2, speed, 0.2f);
	}

	// The body of the wave: discs that shrink towards the tail, with foam riding on top.
	public override bool PreDraw(ref Color lightColor) {
		Vector2 half = Projectile.Size * 0.5f;
		for (int i = Projectile.oldPos.Length - 1; i >= 0; i--) {
			if (Projectile.oldPos[i] == Vector2.Zero) continue;
			float left = 1f - i / (float)Projectile.oldPos.Length;
			Vector2 at = Projectile.oldPos[i] + half + Vector2.UnitY * MathF.Sin(Main.GameUpdateCount * 0.35f - i) * 3f;
			PixelShapes.Disc(Main.spriteBatch, at, 5f + 9f * left, Deep * (0.5f * left), checker: true);
			PixelShapes.Disc(Main.spriteBatch, at, 3f + 6f * left, Water * (0.65f * left));
			PixelShapes.Line(Main.spriteBatch, at - new Vector2(4f, 4f + 8f * left), at + new Vector2(4f, -4f - 8f * left),
				Foam * left);
		}
		return true;
	}

	public override void OnKill(int timeLeft) => Splash(Projectile.Center, 16, 4.5f);
}
