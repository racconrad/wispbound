using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Bosses;

// The interface side of an entrance: how the screen is framed and how the name arrives.
internal static class BossIntroScreen
{
	private static readonly Color Black = Color.Black * 0.92f;

	public static void Frame(in IntroProfile look, int t, int duration) {
		float held = Math.Min(Math.Clamp(t / 20f, 0f, 1f), Math.Clamp((duration - t) / 25f, 0f, 1f));
		held *= held * (3f - 2f * held);
		int w = Main.screenWidth, h = Main.screenHeight;
		switch (look.Frame) {
			case IntroFrame.Cinema:
				Bars((int)(h * 0.085f * held));
				break;
			case IntroFrame.Eyelid:
				// Shuts completely, then opens on the boss.
				Bars((int)(h * (t < 20 ? t / 40f : t < 45 ? MathHelper.Lerp(0.5f, 0.09f, (t - 20) / 25f) : 0.09f * held)));
				break;
			case IntroFrame.Curtains:
				int side = (int)(w * (t < 20 ? t / 20f * 0.34f : t < 55 ? MathHelper.Lerp(0.34f, 0.07f, (t - 20) / 35f) : 0.07f * held));
				Fill(new Rectangle(0, 0, side, h), Black);
				Fill(new Rectangle(w - side, 0, side, h), Black);
				Fill(new Rectangle(side, 0, 4, h), look.Color * held);
				Fill(new Rectangle(w - side - 4, 0, 4, h), look.Color * held);
				break;
			case IntroFrame.Slant:
				Slanted(new Vector2(w * 0.5f, 0f), new Vector2(w * 1.4f, h * 0.26f * held), Black);
				Slanted(new Vector2(w * 0.5f, h), new Vector2(w * 1.4f, h * 0.26f * held), Black);
				Slanted(new Vector2(w * 0.5f, h * 0.13f * held), new Vector2(w * 1.4f, 5f), look.Color * held);
				Slanted(new Vector2(w * 0.5f, h - h * 0.13f * held), new Vector2(w * 1.4f, 5f), look.Color * held);
				break;
			case IntroFrame.Flash:
				float flash = t < 8 ? t / 8f : Math.Max(0f, 1f - (t - 8) / 35f);
				Fill(new Rectangle(0, 0, w, h), Color.Lerp(look.Color, Color.White, 0.4f) * (0.75f * flash));
				int span = (int)(w * held);
				Fill(new Rectangle((w - span) / 2, (int)(h * 0.69f), span, 3), look.Color * held);
				Fill(new Rectangle((w - span) / 2, (int)(h * 0.84f), span, 3), look.Color * held);
				break;
			default:
				Fill(new Rectangle(0, 0, w, h), Color.Black * (0.55f * held));
				Fill(new Rectangle(0, 0, w, h), look.Color * (0.1f * held));
				break;
		}
	}

	public static void Title(in IntroProfile look, string name, string epithet, int t, int duration) {
		float alpha = Math.Clamp((t - 30) / 15f, 0f, 1f) * Math.Clamp((duration - 10 - t) / 25f, 0f, 1f);
		if (alpha <= 0f) return;
		float arrive = Math.Clamp((t - 30) / 22f, 0f, 1f);
		float ease = 1f - MathF.Pow(1f - arrive, 3f);
		Vector2 at = new(Main.screenWidth * 0.5f, Main.screenHeight * 0.745f);
		Vector2 nameAt = at, epithetAt = at + new Vector2(0f, 46f);
		float scale = 1f;
		string shown = name;
		switch (look.Title) {
			case IntroTitle.Rise:
				nameAt.Y += 50f * (1f - ease);
				break;
			case IntroTitle.Typed:
				shown = name[..Math.Clamp((t - 30) / 3 + 1, 0, name.Length)];
				break;
			case IntroTitle.Slam:
				scale = MathHelper.Lerp(2.6f, 1f, Math.Clamp((t - 30) / 10f, 0f, 1f));
				break;
			case IntroTitle.Tremble:
				float force = Math.Max(0f, 10f - (t - 30) * 0.18f);
				nameAt += new Vector2(MathF.Sin(t * 2.7f), MathF.Cos(t * 3.9f)) * force;
				break;
			case IntroTitle.Clash:
				// Name from the left, epithet from the right, meeting in the middle.
				nameAt.X -= (1f - ease) * Main.screenWidth * 0.5f;
				epithetAt.X += (1f - ease) * Main.screenWidth * 0.5f;
				break;
			default:
				scale = 1f + 0.08f * MathF.Sin((t - 30) * 0.16f);
				break;
		}
		Color color = Color.Lerp(look.Color, Color.White, 0.35f) * alpha;
		Utils.DrawBorderStringBig(Main.spriteBatch, shown, nameAt, color, 0.95f * scale, 0.5f, 0.5f);
		float second = alpha * Math.Clamp((t - 52) / 18f, 0f, 1f);
		if (second > 0f && epithet.Length > 0)
			Utils.DrawBorderString(Main.spriteBatch, epithet, epithetAt, Color.White * second, 1.15f, 0.5f, 0.5f);
	}

	private static void Bars(int height) {
		Fill(new Rectangle(0, 0, Main.screenWidth, height), Black);
		Fill(new Rectangle(0, Main.screenHeight - height, Main.screenWidth, height), Black);
	}

	private static void Fill(Rectangle area, Color color) =>
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, area, new Rectangle(0, 0, 1, 1), color);

	private static void Slanted(Vector2 center, Vector2 size, Color color) =>
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, center, new Rectangle(0, 0, 1, 1), color, -0.07f, new Vector2(0.5f), size,
			Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0f);
}
