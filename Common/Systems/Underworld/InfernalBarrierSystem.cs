using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Common.Systems.Underworld;

// The seal is a plain veil of light hung from a thread: strands of uneven length and glow, a thread that flickers
// and breaks here and there. While the keeper fights, the wound the coin opened stays cracked in it.
public partial class InfernalBarrierSystem : ModSystem
{
	private const float Spacing = 18f, FightReach = 210f;
	private static readonly Color Gold = new(255, 214, 110), Pale = new(225, 245, 255), Violet = new(170, 110, 255);

	private static float strainX, strainPower, woundX, woundGoal, woundReach;
	private static int woundHold;

	// The coin rite calls this every tick while its cracks strain the seal.
	public static void Strain(float worldX, float power) {
		strainX = worldX;
		strainPower = power;
	}

	// The rite hands over how far the crack has grown (pixels); once she is awake the crack stays on its own.
	public static void Wound(float worldX, float reach) {
		woundX = worldX;
		woundGoal = reach;
		woundHold = 3;
	}

	public override void PostUpdateEverything() {
		strainPower *= 0.94f;
		Track();
		int keeper = NPC.FindFirstNPC(ModContent.NPCType<ThresholdGuardian>());
		if (woundHold > 0) woundHold--;
		else if (keeper >= 0 && InfernalSeal.Holds) {
			// A player who joins mid-fight never saw the rite: the crack opens under the keeper.
			if (woundReach < 1f) woundX = Main.npc[keeper].Center.X;
			woundGoal = FightReach;
		}
		else woundGoal = 0f;
		woundReach += (woundGoal - woundReach) * 0.12f;
		if (woundReach < 0.5f) woundReach = 0f;
	}

	public override void PostDrawTiles() {
		if (Main.gameMenu) return;
		float y = Main.UnderworldLayer * 16f - Main.screenPosition.Y;
		if (y < -260f || y > Main.screenHeight + 60f) return;
		bool holds = InfernalSeal.Holds;
		if (!holds && !Breaking) return;
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
			DepthStencilState.None, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		if (holds) DrawVeil(Main.spriteBatch, y);
		else DrawShatter(Main.spriteBatch, y);
		Main.spriteBatch.End();
	}

	private static float Thread(float screenX, float y, float time) =>
		y + MathF.Sin((screenX + Main.screenPosition.X) * 0.012f + time) * 4f;

	private static float Hash(int n) {
		uint v = unchecked((uint)n * 2654435761u);
		v = (v ^ (v >> 15)) * 2246822519u;
		return ((v ^ (v >> 13)) & 0xFFFF) / 65535f;
	}

	// 0 far from the wound, up to 0.85 at its centre: the veil is thin where it is cracked.
	private static float Thin(float worldX) {
		float radius = woundReach * 0.55f;
		float d = MathF.Abs(worldX - woundX);
		return radius > 1f && d < radius ? (1f - d / radius) * 0.85f : 0f;
	}

	private static void DrawVeil(SpriteBatch batch, float y, float fade = 1f) {
		float time = (float)Main.GameUpdateCount * 0.025f;
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		float strain = strainPower * MathF.Max(0f, 1f - MathF.Abs(strainX - Main.screenPosition.X - Main.screenWidth * 0.5f) / 1400f);
		int first = (int)MathF.Floor(Main.screenPosition.X / Spacing) - 1;
		for (int cell = first; cell * Spacing - Main.screenPosition.X < Main.screenWidth + Spacing; cell++) {
			float h = Hash(cell);
			if (h < 0.4f) continue;
			float world = cell * Spacing + Hash(cell + 7) * Spacing;
			float x = world - Main.screenPosition.X;
			int bands = 3 + (int)(Hash(cell + 31) * 8f);
			float width = 2f + Hash(cell + 53) * 3f;
			float glow = (0.1f + 0.14f * Hash(cell + 11) + 0.08f * MathF.Sin(time * 2f + cell) + strain * 0.12f) * (1f - Thin(world)) * fade;
			Color tint = Color.Lerp(Gold, Pale, Hash(cell + 3));
			float top = Thread(x, y, time);
			for (int band = 0; band < bands; band++) {
				float k = band / (float)bands;
				float a = glow * (1f - k) * (1f - k);
				batch.Draw(pixel, new Rectangle((int)x, (int)(top + band * 14f), (int)width, 14), new Rectangle(0, 0, 1, 1), new Color(tint.R, tint.G, tint.B, 0) * a * 4f);
			}
		}
		// The thread: stretches of uneven brightness, a few missing.
		for (float x = -(Main.screenPosition.X % 14f) - 14f; x < Main.screenWidth + 14f; x += 14f) {
			int seed = (int)((x + Main.screenPosition.X) / 14f);
			float h = Hash(seed * 5);
			float thin = Thin(x + Main.screenPosition.X);
			if (h < 0.1f || thin > 0.6f) continue;
			VfxArt.Line(batch, new Vector2(x, Thread(x, y, time)), new Vector2(x + 14f, Thread(x + 14f, y, time)), Gold, 2f + h * 2f, (0.35f + 0.5f * h) * (1f - thin) * fade);
		}
		Motes(batch, y, time, fade);
		if (woundReach > 0f) DrawWound(batch, y, time, fade);
	}

	// A few round motes of light rise from the thread and fade.
	private static void Motes(SpriteBatch batch, float y, float time, float fade) {
		float step = 110f;
		for (float x = -(Main.screenPosition.X % step); x < Main.screenWidth; x += step) {
			int seed = (int)((x + Main.screenPosition.X) / step);
			if (Hash(seed) < 0.4f) continue;
			float life = (time * 0.5f + Hash(seed + 1)) % 1f;
			Vector2 at = new(x + MathF.Sin(seed + time) * 14f, Thread(x, y, time) + 16f - life * 90f);
			VfxTextures.Bloom(batch, at, Pale, 3f + Hash(seed + 2) * 3f, MathF.Sin(life * MathF.PI) * 0.6f * fade);
		}
	}

	// The crack the coin opened: branches from one point, white with a violet glow, flickering faintly.
	private static void DrawWound(SpriteBatch batch, float y, float time, float fade) {
		Vector2 center = new(woundX - Main.screenPosition.X, Thread(woundX - Main.screenPosition.X, y, time) + 26f);
		const int Branches = 9, Steps = 7;
		float flicker = 0.8f + 0.2f * MathF.Sin(time * 14f);
		VfxTextures.Bloom(batch, center, Violet, 24f + woundReach * 0.3f, 0.35f * fade);
		int count = woundReach > 100f ? Branches + 5 : Branches;
		for (int crack = 0; crack < count; crack++) {
			float heading = crack * MathHelper.TwoPi / Branches + crack * 0.31f;
			float limit = (crack < Branches ? 1f : 1.2f) * woundReach / Steps;
			Vector2 from = center;
			for (int step = 0; step < Steps; step++) {
				float len = Math.Clamp(limit * Steps - step * limit, 0f, limit);
				if (len < 2f) break;
				Vector2 to = from + (heading + MathF.Sin(crack * 7.3f + step * 4.1f) * 0.7f).ToRotationVector2() * len;
				VfxArt.Line(batch, from, to, Violet, 9f - step, 0.25f * flicker * fade);
				VfxArt.Line(batch, from, to, Pale, 2f, 0.9f * flicker * fade);
				from = to;
			}
		}
	}
}
