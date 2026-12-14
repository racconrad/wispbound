using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The army's end, won or lost, told over the whole screen.
public class EterniaFinale : ModSystem
{
	private const int Ticks = 240, FlashTicks = 45;

	private static int time;
	private static bool was, won;
	private static Vector2 heart;

	public override void ClearWorld() {
		time = 0;
		was = false;
	}

	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		if (time > 0) Burst(Ticks - time--);
		bool ongoing = DD2Event.Ongoing;
		if (ongoing && !EterniaArena.Area.IsEmpty) heart = EterniaArena.Area.Center.ToVector2();
		// An event abandoned by leaving has neither outcome and gets no finale.
		if (was && !ongoing && (DD2Event.WonThisRun || DD2Event.LostThisRun)) {
			won = !DD2Event.LostThisRun;
			time = Ticks;
			VfxShake.At(heart, 12f, 0.12f, 3000f);
			SoundEngine.PlaySound(won ? SoundID.Item163 : SoundID.NPCDeath59);
		}
		was = ongoing;
	}

	private static Color Tint => won ? new Color(255, 220, 130) : new Color(255, 80, 60);

	private static void Burst(int age) {
		if (age % 20 != 0 || age > 120) return;
		for (int i = 0; i < 40; i++)
			new SparkParticle(heart, Main.rand.NextVector2Circular(16f, 16f), Tint, 1.6f, 70, 0.96f).Emit();
		VfxShake.Cue(heart);
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int at = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
		if (at >= 0) layers.Insert(at, new LegacyGameInterfaceLayer("Wispbound: Army Finale", Draw, InterfaceScaleType.UI));
	}

	private static bool Draw() {
		if (time <= 0) return true;
		int age = Ticks - time;
		Rectangle screen = new(0, 0, Main.screenWidth, Main.screenHeight);
		if (Effects.Filters && age < FlashTicks)
			Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, screen, Tint * (0.75f * (1f - age / (float)FlashTicks)));
		float fade = Math.Min(1f, Math.Min(age / 20f, time / 40f));
		int bar = (int)(Main.screenHeight * 0.1f * fade);
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, 0, screen.Width, bar), Color.Black * 0.85f);
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(0, screen.Height - bar, screen.Width, bar), Color.Black * 0.85f);
		// The title lands large and settles.
		float scale = 1.2f + Math.Max(0f, 1f - age / 25f);
		Utils.DrawBorderStringBig(Main.spriteBatch, EventHud.Text(won ? "Victory" : "Defeat"),
			new Vector2(screen.Width / 2f, screen.Height * 0.3f), Tint * fade, scale, 0.5f, 0.5f);
		return true;
	}
}
