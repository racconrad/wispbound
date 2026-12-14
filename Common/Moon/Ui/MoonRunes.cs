using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Moon.Ui;

// The blessing panel's carved runes and drifting sparks, drawn in 2x2 blocks like the sprites.
internal static class MoonRunes
{
	// Five columns by seven rows each.
	private static readonly string[] Glyphs = {
		"..#..|.###.|#.#.#|..#..|..#..|..#..|..#..",
		"#...#|##..#|#.#.#|#..##|#...#|#...#|#...#",
		"#....|##...|#.#..|#..#.|#.#..|##...|#....",
		"..#..|.#.#.|#...#|.#.#.|..#..|.#.#.|#...#",
		"#.#.#|.###.|..#..|..#..|..#..|.#.#.|#...#",
		"###..|#..#.|###..|#.#..|#..#.|#...#|#...#",
		"#...#|.#.#.|..#..|..#..|.#.#.|#...#|.....",
		"..#..|.##..|#.#..|..#..|..#.#|..##.|..#..",
	};

	public static void Glyph(SpriteBatch sb, int index, Vector2 center, Color color) {
		string[] rows = Glyphs[index % Glyphs.Length].Split('|');
		for (int y = 0; y < rows.Length; y++)
			for (int x = 0; x < rows[y].Length; x++)
				if (rows[y][x] == '#') Dot(sb, center + new Vector2(x * 2 - 5, y * 2 - 7), 2, color);
	}

	// Glyphs turning on a circle; lit counts how many of them shine, one after another.
	public static void Circle(SpriteBatch sb, Vector2 center, float radius, int count, float turn, Color dim, Color bright, float lit) {
		for (int i = 0; i < count; i++) {
			float breathe = 0.5f + 0.5f * MathF.Sin(Main.GameUpdateCount * 0.05f + i * 0.8f);
			Color color = i < lit * count ? bright : Color.Lerp(dim * 0.6f, dim, breathe);
			Glyph(sb, i, center + (turn + i * MathHelper.TwoPi / count).ToRotationVector2() * radius, color);
		}
	}

	// Bright motes running from one point to another; strength thins them out.
	public static void Stream(SpriteBatch sb, Vector2 from, Vector2 to, Color color, int motes, float speed) {
		Vector2 side = (to - from).SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2);
		for (int i = 0; i < motes; i++) {
			float t = (Main.GameUpdateCount * speed + i / (float)motes) % 1f;
			Vector2 at = Vector2.Lerp(from, to, t) + side * MathF.Sin(t * 9f + i) * 5f;
			float fade = MathF.Sin(t * MathHelper.Pi);
			Dot(sb, at, 4, (color with { A = 0 }) * fade);
			Dot(sb, at, 2, (Color.White with { A = 0 }) * fade);
		}
	}

	// A shower of sparks leaving the center, t running 0 to 1.
	public static void Burst(SpriteBatch sb, Vector2 center, Color color, float t) {
		for (int i = 0; i < 28; i++) {
			float reach = 20f + (i * 37 % 110);
			Vector2 at = center + (i * 2.4f).ToRotationVector2() * reach * MathF.Sqrt(t);
			Dot(sb, at, i % 3 == 0 ? 4 : 2, (color with { A = 0 }) * (1f - t));
		}
	}

	// Ash falling from the circle when the moon refuses.
	public static void Ashes(SpriteBatch sb, Vector2 center, float radius, float t) {
		for (int i = 0; i < 22; i++) {
			Vector2 at = center + (i * 1.7f).ToRotationVector2() * radius * (0.5f + i % 4 * 0.15f);
			at.Y += t * t * (40f + i * 5 % 50);
			Dot(sb, at, i % 3 == 0 ? 4 : 2, Color.Lerp(new Color(255, 120, 90), new Color(70, 60, 80), t) * (1f - t));
		}
	}

	private static void Dot(SpriteBatch sb, Vector2 at, int size, Color color) =>
		sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X - size / 2, (int)at.Y - size / 2, size, size), color);
}
