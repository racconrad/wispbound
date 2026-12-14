using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Moon.Ui;

// A small moon that waxes with a weapon's tide, painted in the game's 2x2 art pixels.
internal static class MoonDial
{
	private const int Pixel = 2;
	private static readonly Color Night = new(34, 32, 62), Rim = new(12, 10, 28);

	public static void Draw(SpriteBatch sb, Vector2 center, int radius, float fill, Color tint) {
		bool full = fill >= 1f;
		float beat = 0.5f + 0.5f * MathF.Sin(Main.GameUpdateCount * 0.12f);
		Color rim = full ? Color.Lerp(tint, Color.White, beat) : Rim;
		int x0 = (int)center.X - Pixel / 2, y0 = (int)center.Y - Pixel / 2;
		for (int y = -radius - 1; y <= radius + 1; y++) {
			for (int x = -radius - 1; x <= radius + 1; x++) {
				float far = MathF.Sqrt(x * x + y * y);
				if (far > radius + 1.4f) continue;
				Color color = rim;
				if (far <= radius + 0.4f) {
					// Waxing: the light comes in from the right behind a curved edge.
					float half = MathF.Sqrt(MathF.Max(0f, (radius + 0.4f) * (radius + 0.4f) - y * y));
					bool lit = fill > 0f && x >= half * (1f - 2f * fill);
					color = !lit ? Night : full ? Color.Lerp(tint, Color.White, 0.35f + 0.35f * beat) : tint;
				}
				sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle(x0 + x * Pixel, y0 + y * Pixel, Pixel, Pixel), color);
			}
		}
	}
}
