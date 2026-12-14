using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Bosses;

// A line of the story written across the screen, letter by letter.
public class TaleNarration : ModSystem
{
	private const int Shown = 240, TicksPerLetter = 2;
	private const float Scale = 1.4f;
	private static string line = "";
	private static int age;

	public static void Say(string key) {
		line = Language.GetTextValue("Mods.Wispbound.Tale." + key);
		age = 0;
	}

	public override void OnWorldUnload() => line = "";

	public override void PostUpdateEverything() {
		if (line.Length == 0) return;
		if (++age >= Shown) line = "";
		else if (age % 6 == 0 && age / TicksPerLetter < line.Length) SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.35f, Pitch = 0.5f });
	}

	public override void PostDrawInterface(SpriteBatch spriteBatch) {
		if (line.Length == 0) return;
		int letters = Math.Min(line.Length, age / TicksPerLetter + 1);
		float alpha = Math.Min(1f, (Shown - age) / 40f);
		// Centred on the whole sentence so the text does not slide while it is written.
		float width = FontAssets.MouseText.Value.MeasureString(line).X * Scale;
		Vector2 at = new((Main.screenWidth - width) / 2f, Main.screenHeight * 0.22f);
		Utils.DrawBorderString(spriteBatch, line[..letters], at, new Color(245, 232, 200) * alpha, Scale);
	}
}
