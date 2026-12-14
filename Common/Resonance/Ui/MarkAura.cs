using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Resonance.Ui
{
	// One distinct motion per mark, sized to the target, so the element reads without an icon.
	internal static class MarkAura
	{
		// Only Static draws anything here, arcs of lightning across the body; the other marks are particles (MarkParticles).
		public static void Draw(SpriteBatch sb, Mark mark, Vector2 c, Vector2 half, float t, int ticks) {
			if (mark != Mark.Static) return;
			float alpha = Math.Min(1f, ticks / 36f);
			for (int i = 0; i < 2; i++) {
				int seed = (int)(t * 6f) + i * 17;
				ResonanceVisualSystem.PixelBolt(sb, c + new Vector2(Noise(seed) * half.X, Noise(seed + 1) * half.Y),
					c + new Vector2(Noise(seed + 2) * half.X, Noise(seed + 3) * half.Y), seed, Resonance.ColorFor(mark), alpha);
			}
		}

		private static float Noise(int n) => MathF.Sin(n * 127.1f) * 43758.55f % 1f;

		public static void Spark(SpriteBatch sb, Vector2 pos, Color color, Vector2 scale) {
			Texture2D spark = ResonanceDraw.LoadExtra(98);
			if (spark != null) sb.Draw(spark, pos, null, color, 0f, spark.Size() * 0.5f, scale, SpriteEffects.None, 0f);
		}

		public static void Ring(SpriteBatch sb, Vector2 pos, float radius, Color color) {
			Texture2D ring = ResonanceDraw.LoadExtra(174);
			if (ring != null) sb.Draw(ring, pos, null, color, 0f, ring.Size() * 0.5f, radius * 2f / ring.Width, SpriteEffects.None, 0f);
		}

		public static void Crystal(SpriteBatch sb, Vector2 pos, Color color) {
			for (int k = -3; k <= 3; k++)
				Block(sb, pos + new Vector2(0f, k * 3f), (4 - Math.Abs(k)) * 3, 3, color);
			Block(sb, pos + new Vector2(-2f, -3f), 3, 6, Color.White * (color.A / 255f));
		}

        public static void Bolt(SpriteBatch sb, Vector2 from, Vector2 to, int seed, Color glow, float alpha) =>
            RayVfx.Draw(sb, from, to, new Color(glow.R, glow.G, glow.B), 8f, alpha, RayStyle.Electric, seed);

		private static void Line(SpriteBatch sb, Vector2 a, Vector2 b, float width, Color color) {
			Vector2 d = b - a;
			sb.Draw(TextureAssets.MagicPixel.Value, a, new Rectangle(0, 0, 1, 1), color, d.ToRotation(), new Vector2(0f, 0.5f),
				new Vector2(d.Length(), width), SpriteEffects.None, 0f);
		}

		private static void Block(SpriteBatch sb, Vector2 center, int w, int h, Color color) =>
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)center.X - w / 2, (int)center.Y - h / 2, w, h),
				new Rectangle(0, 0, 1, 1), color);
	}
}
