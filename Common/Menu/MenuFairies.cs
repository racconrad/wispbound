using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Menu;

// A few fairies wandering at the sides, clear of the logo and the buttons.
internal static class MenuFairies
{
	private static readonly (string Name, float X, float Y)[] Fairies = [
		("Seelie/PrismFae", 0.14f, 0.38f), ("Seelie/FireflyFae", 0.22f, 0.72f), ("Unseelie/EmberFae", 0.84f, 0.66f),
	];
	private const int Frames = 4;

	public static void Draw(SpriteBatch batch, int width, int height, float time) {
		for (int i = 0; i < Fairies.Length; i++) {
			var (name, x, y) = Fairies[i];
			float turn = time * (0.5f + i * 0.13f) + i;
			var at = new Vector2(x * width + MathF.Sin(turn) * 70f, y * height + MathF.Cos(turn * 1.6f) * 38f);
			Texture2D sheet = ModContent.Request<Texture2D>("Wispbound/Content/NPCs/Fae/" + name, AssetRequestMode.ImmediateLoad).Value;
			var cut = new Rectangle(0, (int)(time * 8f + i) % Frames * (sheet.Height / Frames), sheet.Width, sheet.Height / Frames);
			batch.Draw(sheet, at, cut, Color.White, 0f, cut.Size() / 2f, 1f,
				MathF.Cos(turn) > 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
		}
	}
}
