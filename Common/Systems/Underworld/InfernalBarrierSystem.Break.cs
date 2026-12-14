using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Underworld;

// When the seal stops holding, the veil does not just vanish: it flares, breaks into golden shards and they fall.
public partial class InfernalBarrierSystem
{
	private const int BreakTicks = 150;
	private static bool known, wasHolding;
	private static int breakAge = -1;
	private static float breakX;

	private static bool Breaking => breakAge >= 0;

	private static void Track() {
		if (Main.gameMenu) {
			known = false;
			breakAge = -1;
			return;
		}
		bool holds = InfernalSeal.Holds;
		if (known && wasHolding && !holds) StartBreak();
		wasHolding = holds;
		known = true;
		if (Breaking && ++breakAge > BreakTicks) breakAge = -1;
	}

	private static void StartBreak() {
		breakAge = 0;
		breakX = Main.LocalPlayer.Center.X;
		float y = Main.UnderworldLayer * 16f;
		SoundEngine.PlaySound(SoundID.Shatter with { Pitch = -0.3f }, new Vector2(breakX, y));
		VfxShake.At(new Vector2(breakX, y), 9f, 0.8f, 2400f);
		for (int i = 0; i < 60; i++) {
			Vector2 at = new(Main.screenPosition.X + Main.rand.NextFloat(Main.screenWidth), y + Main.rand.NextFloat(-10f, 30f));
			new RoundGlowParticle(at, new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(0.5f, 3.5f)),
				Main.rand.NextBool(3) ? Pale : Gold, 0.8f, 50, 0.97f, 0.05f).Emit(2400f);
		}
	}

	private static void DrawShatter(SpriteBatch batch, float y) {
		float t = breakAge / (float)BreakTicks;
		if (breakAge < 14) DrawVeil(batch, y, 1f + (14 - breakAge) / 14f * 0.6f);
		else DrawVeil(batch, y, Math.Max(0f, 1f - (breakAge - 14) / 30f));
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		float wave = breakAge * 26f;
		// One shard per stretch of thread: it drops, tumbles and fades, the ones nearest the player first.
		for (float x = -(Main.screenPosition.X % 48f) - 48f; x < Main.screenWidth + 48f; x += 48f) {
			int seed = (int)((x + Main.screenPosition.X) / 48f);
			float delay = MathF.Abs(x + Main.screenPosition.X - breakX) / 26f;
			float age = breakAge - delay;
			if (age < 0f) {
				VfxArt.Line(batch, new Vector2(x, Thread(x, y, 0f)), new Vector2(x + 48f, Thread(x + 48f, y, 0f)), Gold, 3f, 0.8f);
				continue;
			}
			float hash = MathF.Abs(MathF.Sin(seed * 12.9898f)) ;
			float life = Math.Min(1f, age / 90f);
			Vector2 at = new(x + 24f + hash * 30f * age / 40f - 15f, y + age * (1f + hash) * 0.9f + 0.045f * age * age);
			float angle = seed + age * (0.05f + hash * 0.1f);
			Color c = Color.Lerp(Pale, Gold, hash) * (1f - life);
			batch.Draw(pixel, at, new Rectangle(0, 0, 1, 1), new Color(c.R, c.G, c.B, 0) * (c.A / 255f), angle, new Vector2(0.5f), new Vector2(26f + hash * 14f, 4f), SpriteEffects.None, 0f);
			VfxTextures.Bloom(batch, at, Gold, 10f, 0.4f * (1f - life));
		}
		VfxArt.SoftRing(batch, new Vector2(breakX - Main.screenPosition.X, y), Pale, wave, 8f, MathF.Max(0f, 1f - t * 2.2f), 0f, new Vector2(1f, 0.12f));
	}
}
