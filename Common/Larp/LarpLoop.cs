using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.States;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Wispbound.Common.Larp;

// While the larping world is made, a day that never closes: the sun moves on a little, is pulled back, and again.
public class LarpLoop : ModSystem
{
	private const float Cycle = 4f, Forward = 3.2f, From = 0.3f, To = 0.55f, Beat = 0.45f;
	private const int Shown = 5;

	private static readonly string[] Verse = {
		"くるくるくるくる", "くりかえす", "くりかえす", "くりかえす", "くりかえす",
		"ふらふらふらふら", "ふらくたる", "ふらくたる", "ふらくたる", "ふらくたる",
	};

	public override void Load() => On_UIWorldLoad.DrawSelf += Draw;

	private static void Draw(On_UIWorldLoad.orig_DrawSelf orig, UIWorldLoad screen, SpriteBatch batch) {
		if (WorldGen.generatingWorld && LarpRules.IsSeed(Main.ActiveWorldFileData.SeedText)) {
			float time = Environment.TickCount64 % 3_600_000 / 1000f;
			Day(batch, time);
			Words(batch, time);
		}
		orig(screen, batch);
	}

	// How far through the sky the sun is: slowly on, quickly back.
	private static float Sun(float time) {
		float at = time % Cycle;
		float share = at < Forward ? at / Forward : 1f - MathHelper.SmoothStep(0f, 1f, (at - Forward) / (Cycle - Forward));
		return MathHelper.Lerp(From, To, share);
	}

	private static void Day(SpriteBatch batch, float time) {
		float sun = Sun(time), warm = (sun - From) / (To - From);
		Color top = Color.Lerp(new Color(40, 60, 140), new Color(80, 140, 225), warm);
		Color horizon = Color.Lerp(new Color(255, 140, 90), new Color(170, 215, 255), warm);
		const int Bands = 40;
		for (int i = 0; i < Bands; i++)
			batch.Draw(TextureAssets.MagicPixel.Value,
				new Rectangle(0, Main.screenHeight * i / Bands, Main.screenWidth, Main.screenHeight / Bands + 1),
				new Rectangle(0, 0, 1, 1), Color.Lerp(top, horizon, i / (float)(Bands - 1)));
		Texture2D texture = TextureAssets.Sun.Value;
		// Where it has just been stays for a moment, so the pull backwards shows.
		for (int i = 6; i >= 0; i--) {
			float then = Sun(time - i * 0.07f);
			Vector2 at = new(Main.screenWidth * then, Main.screenHeight * (0.34f - 0.24f * MathF.Sin(then * MathHelper.Pi)));
			batch.Draw(texture, at, null, Color.White * (i == 0 ? 1f : 0.14f), time * 0.2f, texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}
	}

	// The newest line at the bottom; the spinning ones turn and the dizzy ones sway.
	private static void Words(SpriteBatch batch, float time) {
		int now = (int)(time / Beat);
		var font = FontAssets.MouseText.Value;
		for (int age = Shown - 1; age >= 0; age--) {
			string line = Verse[((now - age) % Verse.Length + Verse.Length) % Verse.Length];
			Vector2 origin = font.MeasureString(line) / 2f;
			Vector2 at = new(Main.screenWidth / 2f, Main.screenHeight * 0.82f - age * 30f);
			float turn = 0f;
			if (line.StartsWith('く')) turn = MathF.Sin(time * 5f + age) * 0.12f;
			else at.X += MathF.Sin(time * 3f + age * 0.8f) * 24f;
			ChatManager.DrawColorCodedStringWithShadow(batch, font, line, at, Color.White * (1f - age / (float)Shown),
				turn, origin, Vector2.One);
		}
	}
}
