using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Menu;

/// <summary>Wispbound's title screen: the game's logo over a starry night with a moon crossing it.</summary>
public class WispboundMenu : ModMenu
{
	private const int Stars = 130;
	private const float Crossing = 150f;

	public override string DisplayName => "Wispbound";

	public override Asset<Texture2D> Logo => TextureAssets.Logo;

	public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation,
		ref float logoScale, ref Color drawColor) {
		float time = Main.GlobalTimeWrappedHourly;
		int width = Main.screenWidth, height = Main.screenHeight;
		Night(spriteBatch, width, height);
		for (int i = 0; i < Stars; i++) {
			float shine = 0.2f + 0.8f * MathF.Pow(MathF.Abs(MathF.Sin(time * (0.4f + Share(i, 3)) + i)), 3f);
			int size = i % 17 == 0 ? 4 : 2;
			Dot(spriteBatch, Share(i, 1) * width, Share(i, 2) * height, size, Color.White * shine);
		}
		MenuMoon.Draw(spriteBatch, MoonPath(width, height, time), height * 0.13f, time);
		MenuFairies.Draw(spriteBatch, width, height, time);
		drawColor = Color.White;
		return true;
	}

	// A low arc from left to right, entering and leaving fully off screen.
	private static Vector2 MoonPath(int width, int height, float time) {
		float way = (0.78f + time / Crossing) % 1f, margin = height * 0.16f;
		return new Vector2(way * (width + margin * 2f) - margin, height * (0.34f - 0.14f * MathF.Sin(way * MathHelper.Pi)));
	}

	// Nearly black, with the faintest blue toward the horizon.
	private static void Night(SpriteBatch batch, int width, int height) {
		const int Bands = 40;
		Color top = new(1, 1, 6), horizon = new(8, 14, 46);
		for (int i = 0; i < Bands; i++) {
			float depth = i / (float)(Bands - 1);
			batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, height * i / Bands, width, height / Bands + 1),
				new Rectangle(0, 0, 1, 1), Color.Lerp(top, horizon, depth * depth));
		}
	}

	internal static void Dot(SpriteBatch batch, float x, float y, int size, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x / 2 * 2, (int)y / 2 * 2, size, size), new Rectangle(0, 0, 1, 1), color);

	// A fixed scatter in 0..1: the same sky every time without keeping a list.
	internal static float Share(int index, int salt) => (index * 0.6180339887f * salt + salt * salt * 0.137f + index * index * 0.0113f) % 1f;
}
