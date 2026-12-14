using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Resonance;
using Wispbound.Common.Resonance.Ui;

namespace Wispbound.Content.Projectiles
{
	public partial class FormStrike
	{
		public override bool PreDraw(ref Color lightColor) {
			SpriteBatch sb = Main.spriteBatch;
			Vector2 c = Projectile.Center - Main.screenPosition;
			Color color = Common.Resonance.Resonance.ColorFor(Mark);
			Color glow = color with { A = 0 };
			switch (Mark) {
				case Mark.Haunt:
					DrawEcho(sb, c, glow);
					break;
				case Mark.Spore:
					if (Projectile.timeLeft > 8) {
						float swell = 1f - Projectile.timeLeft / 60f;
						MarkAura.Spark(sb, c, glow, new Vector2(0.3f + swell * 0.5f));
						for (int i = 0; i < 5; i++)
							MarkAura.Spark(sb, c + (i * MathHelper.TwoPi / 5f + swell * 4f).ToRotationVector2() * (5f + swell * 9f),
								glow, new Vector2(0.22f));
					}
					else Burst(sb, c, 56f, glow);
					break;
				case Mark.Shard:
					if (Projectile.ai[2] == 0f)
						for (int i = -1; i <= 1; i++)
							MarkAura.Crystal(sb, c + new Vector2(i * 9f, Math.Abs(i) * 5f), color);
					else {
						float p = 1f - Projectile.timeLeft / 8f;
						for (int i = 0; i < 6; i++)
							MarkAura.Crystal(sb, c + (i * MathHelper.TwoPi / 6f).ToRotationVector2() * (10f + p * 40f), color * (1f - p));
						Burst(sb, c, 36f, glow);
					}
					break;
				case Mark.Static:
					MarkAura.Bolt(sb, c + Projectile.velocity, c, Projectile.identity + Projectile.timeLeft, glow, 1f);
					MarkAura.Spark(sb, c, glow, new Vector2(0.7f));
					break;
				case Mark.Void:
					if (Projectile.timeLeft > 10) {
						float p = (34 - Projectile.timeLeft) / 24f;
						MarkAura.Ring(sb, c, 150f * (1f - p) + 12f, glow);
						MarkAura.Spark(sb, c, glow, new Vector2(0.4f + p * 1.4f));
					}
					else Burst(sb, c, 80f, glow);
					break;
			}
			return false;
		}

		private void Burst(SpriteBatch sb, Vector2 c, float radius, Color glow) {
			float p = 1f - Projectile.timeLeft / 10f;
			MarkAura.Ring(sb, c, radius * (0.4f + 0.8f * p), glow * (1f - p * 0.7f));
			MarkAura.Spark(sb, c, glow * (1f - p), new Vector2(radius / 36f));
		}

		// A translucent copy of whatever the owner is holding repeats the blow from behind.
		private void DrawEcho(SpriteBatch sb, Vector2 c, Color glow) {
			int type = Main.player[Projectile.owner].HeldItem.type;
			if (type <= 0) return;
			Main.instance.LoadItem(type);
			Texture2D texture = TextureAssets.Item[type].Value;
			int dir = Math.Sign(Projectile.velocity.X);
			for (int i = 3; i >= 0; i--) {
				float rotation = dir * Math.Max(0, Age - HauntDelay - i * 2) * 0.28f;
				float fade = (1f - i * 0.23f) * Math.Min(1f, Age / (float)HauntDelay);
				sb.Draw(texture, c - Projectile.velocity * i * (Age > HauntDelay ? 1.5f : 0f), null, glow * fade, rotation,
					texture.Size() * 0.5f, 1f, dir < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
			}
		}
	}
}
