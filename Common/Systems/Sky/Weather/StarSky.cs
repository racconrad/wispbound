using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Systems.Sky.Weather;

// The starry night's sky: three ribbons of polar light and falling stars. All colors are additive (alpha 0).
internal static class StarSky
{
	private const int Column = 10, Steps = 9, Meteors = 3, MeteorEvery = 200, MeteorTicks = 50;
	private static readonly Color[] Ribbons = [new(60, 255, 170), new(70, 190, 255), new(190, 110, 255)];

	public static void Draw(SpriteBatch batch, float strength) {
		float time = (float)(Main.timeForVisualEffects / 60.0);
		for (int r = 0; r < Ribbons.Length; r++)
			Ribbon(batch, Ribbons[r], r, time, strength);
		for (int i = 0; i < Meteors; i++)
			Meteor(batch, i, strength);
	}

	// A curtain: each column hangs from a slowly waving line and fades upward, brightest at its foot.
	private static void Ribbon(SpriteBatch batch, Color color, int index, float time, float strength) {
		for (int x = 0; x < Main.screenWidth; x += Column) {
			float wave = MathF.Sin(x * 0.005f + time * 0.45f + index * 2.1f) * 55f + MathF.Sin(x * 0.015f - time * 0.8f + index) * 22f;
			float foot = Main.screenHeight * (0.2f + index * 0.09f) + wave;
			float fold = 0.55f + 0.45f * MathF.Sin(x * 0.03f + time * 1.3f + index * 4f);
			float tall = 90f + 70f * MathF.Sin(x * 0.008f + time * 0.3f + index);
			for (int s = 0; s < Steps; s++) {
				float fade = 1f - s / (float)Steps;
				Fill(batch, x, (int)(foot - tall * (s + 1) / Steps), Column, (int)(tall / Steps) + 1,
					new Color(color.R, color.G, color.B, 0) * (0.22f * strength * fold * fade * fade));
			}
		}
	}

	// Every meteor slot picks a new path each cycle from the cycle number, so there is nothing to keep.
	private static void Meteor(SpriteBatch batch, int slot, float strength) {
		long clock = (long)Main.timeForVisualEffects + slot * MeteorEvery / Meteors;
		long age = clock % MeteorEvery, cycle = clock / MeteorEvery * Meteors + slot;
		if (age >= MeteorTicks) return;
		var start = new Vector2(cycle * 0.618034f % 1f * Main.screenWidth, cycle * 0.414214f % 1f * Main.screenHeight * 0.35f);
		var way = new Vector2(cycle % 2 == 0 ? 9f : -9f, 4.5f);
		float life = MathF.Sin(age / (float)MeteorTicks * MathHelper.Pi);
		for (int t = 0; t < 14; t++) {
			Vector2 at = start + way * (age - t * 0.9f);
			int size = t < 2 ? 4 : 2;
			Fill(batch, (int)at.X, (int)at.Y, size, size, new Color(255, 240, 190, 0) * (life * strength * (1f - t / 14f)));
		}
	}

	private static void Fill(SpriteBatch batch, int x, int y, int width, int height, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(x, y, width, height), new Rectangle(0, 0, 1, 1), color);
}
