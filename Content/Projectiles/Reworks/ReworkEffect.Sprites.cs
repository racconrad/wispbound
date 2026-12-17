using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Content.Projectiles.Reworks;

// Each blow is the game's own sprite at its real size, with copies a few ticks behind it for a trail.
public partial class ReworkEffect
{
	private const int Echoes = 3;

	public override bool PreDraw(ref Color lightColor) {
		switch (Kind) {
			case EffectKind.Nova:
				Burst(lightColor);
				break;
			case EffectKind.Seeker:
				Flying(lightColor);
				break;
			case EffectKind.Orbit:
				for (int i = 0; i < 4; i++)
					for (int echo = Echoes; echo >= 0; echo--) {
						float angle = Age * 0.09f + i * MathHelper.PiOver2 - echo * 0.16f;
						Piece(Look.Sprite, Projectile.Center + angle.ToRotationVector2() * Reach, Heading(angle + MathHelper.PiOver2),
							echo == 0 ? Color.White : Color.White * (0.45f - echo * 0.12f));
					}
				break;
			case EffectKind.Zone:
				Patch(lightColor);
				break;
		}
		return false;
	}

	// Snowflakes, peels and blades tumble; the rest point where they go.
	private bool Spins => Tone is EffectTone.Steel or EffectTone.Frost or EffectTone.Peel;

	private float Heading(float direction) => Spins ? Age * 0.5f : direction + MathHelper.PiOver2;

	// Twelve of the tone's pieces thrown out in a ring, each leaving its own echoes behind.
	private void Burst(Color light) {
		float spread = Math.Min(1f, Age / 16f);
		for (int i = 0; i < 12; i++) {
			float angle = i * MathHelper.TwoPi / 12f;
			for (int echo = Echoes; echo >= 0; echo--) {
				float at = spread - echo * 0.1f;
				if (at < 0f) continue;
				Piece(Look.Sprite, Projectile.Center + angle.ToRotationVector2() * (10f + 42f * at), Heading(angle),
					Color.Lerp(light, Color.White, 0.5f) * ((1f - at * at) * (echo == 0 ? 1f : 0.5f - echo * 0.12f)));
			}
		}
	}

	private void Flying(Color light) {
		for (int i = Math.Min(trail.Count, 6) - 1; i >= 1; i--)
			Piece(Look.Sprite, trail.Sample(i), Spins ? (Age - i) * 0.5f : Projectile.velocity.ToRotation() + MathHelper.PiOver2, Color.White * (0.5f * (1f - i / 6f)));
		Piece(Look.Sprite, Projectile.Center, Heading(Projectile.velocity.ToRotation()), Color.Lerp(light, Color.White, 0.6f));
	}

	// Arms clawing up out of the grave, or the tone's piece left turning on the floor.
	private void Patch(Color light) {
		float rise = Math.Min(1f, Math.Min(Age, Projectile.timeLeft) / 14f);
		for (int i = -1; i <= 1; i++) {
			Vector2 foot = Projectile.Bottom + new Vector2(i * 30f, 0f);
			if (Tone == EffectTone.Grave) {
				Main.instance.LoadItem(ItemID.ZombieArm);
				Texture2D arm = TextureAssets.Item[ItemID.ZombieArm].Value;
				float sway = MathF.Sin(Age * 0.18f + i * 2f);
				// The sprite lies diagonally, grip at the lower left.
				Main.EntitySpriteDraw(arm, foot - new Vector2(0f, rise * 16f + sway * 3f) - Main.screenPosition, null, light,
					-MathHelper.PiOver4 + sway * 0.2f, arm.Size() / 2f, 1f, SpriteEffects.None);
			}
			else Piece(Tone == EffectTone.Blood ? ProjectileID.Flamarang : Look.Sprite, foot - new Vector2(0f, rise * 10f), Age * 0.25f + i, Color.White);
		}
	}

	private static void Piece(int type, Vector2 at, float rotation, Color color) {
		Main.instance.LoadProjectile(type);
		Texture2D texture = TextureAssets.Projectile[type].Value;
		Rectangle frame = texture.Frame(1, Math.Max(1, Main.projFrames[type]));
		Main.EntitySpriteDraw(texture, at - Main.screenPosition, frame, color, rotation, frame.Size() / 2f, 1f, SpriteEffects.None);
	}
}
