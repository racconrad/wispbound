using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Common.Menu;

/// <summary>Wispbound's title screen: the game's logo over a starry night full of its moons and blue motes.</summary>
public class WispboundMenu : ModMenu
{
	private const int Stars = 220, Motes = 90;
	private static readonly Color Blue = new(90, 160, 255);
	// Place as a share of the screen, drawn size, which of the game's moons and which phase.
	private static readonly (float X, float Y, float Size, int Moon, int Phase)[] Moons = [
		(0.08f, 0.16f, 1.6f, 0, 0), (0.22f, 0.62f, 0.8f, 1, 2), (0.14f, 0.86f, 1.1f, 2, 6), (0.33f, 0.09f, 0.7f, 3, 1),
		(0.71f, 0.12f, 1.2f, 4, 3), (0.9f, 0.3f, 2f, 5, 0), (0.83f, 0.7f, 0.9f, 6, 5), (0.94f, 0.9f, 0.6f, 7, 7),
		(0.64f, 0.88f, 0.7f, 8, 2), (0.04f, 0.45f, 0.55f, 5, 4),
	];

	public override string DisplayName => "Wispbound";

	public override Asset<Texture2D> Logo => TextureAssets.Logo;

	public override bool PreDrawLogo(SpriteBatch spriteBatch, ref Vector2 logoDrawCenter, ref float logoRotation,
		ref float logoScale, ref Color drawColor) {
		float time = Main.GlobalTimeWrappedHourly;
		int width = Main.screenWidth, height = Main.screenHeight;
		Night(spriteBatch, width, height);
		for (int i = 0; i < Stars; i++) {
			float shine = 0.45f + 0.55f * MathF.Abs(MathF.Sin(time * (0.4f + Share(i, 3)) + i));
			int size = i % 17 == 0 ? 4 : 2;
			Dot(spriteBatch, Share(i, 1) * width, Share(i, 2) * height, size, Color.White * shine);
		}
		foreach (var (x, y, size, moon, phase) in Moons) {
			Texture2D texture = TextureAssets.Moon[moon % TextureAssets.Moon.Length].Value;
			var frame = new Rectangle(0, phase * texture.Width, texture.Width, texture.Width);
			Vector2 at = new(x * width, y * height + MathF.Sin(time * 0.5f + moon) * 6f);
			VfxArt.Flare(spriteBatch, at, Blue, 0f, new Vector2(frame.Width * size * 2.6f), 0.35f);
			spriteBatch.Draw(texture, at, frame, Color.White, 0f, frame.Size() / 2f, size, SpriteEffects.None, 0f);
		}
		for (int i = 0; i < Motes; i++) {
			float rise = (Share(i, 5) + time * (0.015f + 0.03f * Share(i, 6))) % 1f;
			Vector2 at = new(Share(i, 4) * width + MathF.Sin(time + i) * 18f, (1f - rise) * height);
			float fade = MathF.Sin(rise * MathHelper.Pi);
			VfxArt.Flare(spriteBatch, at, Blue, 0f, new Vector2(26f), 0.6f * fade);
			Dot(spriteBatch, at.X, at.Y, 2 + i % 2 * 2, new Color(190, 225, 255, 0) * fade);
		}
		drawColor = Color.White;
		return true;
	}

	// Bands of deepening blue, from the horizon up.
	private static void Night(SpriteBatch batch, int width, int height) {
		const int Bands = 40;
		Color top = new(4, 6, 24), horizon = new(20, 40, 96);
		for (int i = 0; i < Bands; i++)
			batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, height * i / Bands, width, height / Bands + 1),
				new Rectangle(0, 0, 1, 1), Color.Lerp(top, horizon, i / (float)(Bands - 1)));
	}

	private static void Dot(SpriteBatch batch, float x, float y, int size, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x / 2 * 2, (int)y / 2 * 2, size, size), new Rectangle(0, 0, 1, 1), color);

	// A fixed scatter in 0..1: the same sky every time without keeping a list.
	private static float Share(int index, int salt) => (index * 0.6180339887f * salt + salt * salt * 0.137f + index * index * 0.0113f) % 1f;
}
