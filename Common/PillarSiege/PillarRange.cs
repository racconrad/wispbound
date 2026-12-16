using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Cutscenes;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.PillarSiege;

/// <summary>A barrier around the ground where deaths wear a pillar's shield down. It shatters with the shield.</summary>
// A system and not the pillar's own drawing: the pillar is usually off screen when its border is in view.
public class PillarRange : ModSystem
{
	private const float Step = 8f;
	private static readonly bool[] stood = new bool[4];

	public override void OnWorldUnload() => Array.Clear(stood);

	private static int Shield(int pillar) => pillar switch {
		0 => NPC.ShieldStrengthTowerSolar,
		1 => NPC.ShieldStrengthTowerVortex,
		2 => NPC.ShieldStrengthTowerNebula,
		_ => NPC.ShieldStrengthTowerStardust,
	};

	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		for (int i = 0; i < Pillars.All.Length; i++) {
			int index = NPC.FindFirstNPC(Pillars.All[i].Npc);
			bool up = WispboundWorldConfig.Now.PillarSiege && index >= 0 && Shield(i) > 0;
			if (stood[i] && !up && index >= 0) Shatter(Main.npc[index].Center, Pillars.All[i].Color);
			stood[i] = up;
			if (up) Sparks(Main.npc[index].Center, Pillars.All[i].Color);
		}
	}

	// The stretch of the circle that can be on screen, as a first angle and how many steps follow.
	private static bool Arc(Vector2 center, out float from, out int steps) {
		Vector2 middle = Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) / 2f;
		float reach = new Vector2(Main.screenWidth, Main.screenHeight).Length() / 2f + 60f;
		float half = reach / PillarRules.Reach;
		from = (middle - center).ToRotation() - half;
		steps = (int)(2f * half * PillarRules.Reach / Step);
		return Math.Abs(middle.Distance(center) - PillarRules.Reach) < reach;
	}

	private static Vector2 Point(Vector2 center, float angle) => center + angle.ToRotationVector2() * PillarRules.Reach;

	private static void Sparks(Vector2 center, Color color) {
		if (!Arc(center, out float from, out int steps)) return;
		for (int i = 0; i < 3; i++) {
			float angle = from + Main.rand.Next(steps) * Step / PillarRules.Reach;
			new SparkParticle(Point(center, angle), new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -Main.rand.NextFloat(1f, 4f)), color, 0.9f, 30, 0.97f).Emit();
		}
	}

	private static void Shatter(Vector2 center, Color color) {
		SoundEngine.PlaySound(SoundID.Shatter with { Pitch = -0.4f, Volume = 1.4f }, Main.LocalPlayer.Center);
		SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.6f }, Main.LocalPlayer.Center);
		VfxShake.At(Main.LocalPlayer.Center, 8f, 0.2f, 2000f);
		// Seen by whoever stands at the pillar too, far from the border.
		new RingParticle(center, color, 60f, 700f, 40).Emit();
		if (!Arc(center, out float from, out int steps)) return;
		for (int i = 0; i < steps; i += 2) {
			float angle = from + i * Step / PillarRules.Reach;
			Vector2 way = angle.ToRotationVector2();
			new ShardParticle(Point(center, angle), way * Main.rand.NextFloat(-6f, 6f) + Main.rand.NextVector2Circular(3f, 3f),
				i % 6 == 0 ? Color.White : color, Main.rand.NextFloat(0.8f, 1.6f), 70, 0.96f, 0.2f).Emit();
		}
	}

	public override void PostDrawTiles() {
		if (!Array.Exists(stood, up => up)) return;
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		for (int i = 0; i < Pillars.All.Length; i++) {
			int index = NPC.FindFirstNPC(Pillars.All[i].Npc);
			if (stood[i] && index >= 0) Wall(batch, Main.npc[index].Center, Pillars.All[i].Color);
		}
		batch.End();
	}

	private static void Wall(SpriteBatch batch, Vector2 center, Color color) {
		if (!Arc(center, out float from, out int steps)) return;
		Player player = Main.LocalPlayer;
		float strength = !player.dead && player.Center.DistanceSQ(center) <= PillarRules.Reach * PillarRules.Reach ? 1f : 0.5f;
		for (int i = 0; i <= steps; i++) {
			float angle = from + i * Step / PillarRules.Reach;
			Vector2 at = Point(center, angle) - Main.screenPosition;
			// A wave running along the wall.
			float wave = 0.75f + 0.25f * MathF.Sin(angle * PillarRules.Reach / 40f - Main.GameUpdateCount * 0.12f);
			Slab(batch, at, angle, 40f, color with { A = 0 } * (0.18f * strength * wave));
			Slab(batch, at, angle, 14f, color with { A = 0 } * (0.6f * strength * wave));
			Slab(batch, at, angle, 2f, Color.White with { A = 0 } * (0.8f * strength));
		}
	}

	private static void Slab(SpriteBatch batch, Vector2 at, float angle, float thickness, Color color) =>
		batch.Draw(TextureAssets.MagicPixel.Value, at.Floor(), new Rectangle(0, 0, 1, 1), color, angle, new Vector2(0.5f),
			new Vector2(thickness, Step), SpriteEffects.None, 0f);
}
