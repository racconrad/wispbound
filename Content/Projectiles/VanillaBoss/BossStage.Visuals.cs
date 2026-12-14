using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// The drama: the world darkens around the boss, energy gathers, then a flash and a quake mark the moment.
public partial class BossStage
{
	private const float Darkness = 0.5f;

	private Color Tint {
		get {
			int rgb = (int)Projectile.ai[1];
			return new Color(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255);
		}
	}

	private void Show(NPC npc) {
		float radius = Math.Max(npc.width, npc.height) * 0.5f;
		if (Age == 0) SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.6f }, npc.Center);
		if (Age < Windup) Gather(npc, radius, Age / (float)Windup);
		else if (Age == Windup) Climax(npc, radius);
		Lighting.AddLight(npc.Center, Tint.ToVector3() * 1.1f);
	}

	private void Gather(NPC npc, float radius, float t) {
		for (int i = 0; i < 1 + (int)(t * 4f); i++) {
			Vector2 from = npc.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * (radius + Main.rand.NextFloat(80f, 220f));
			new SparkParticle(from, (npc.Center - from) / 16f, Tint, 1f, 16, 1f).Emit();
		}
		if (Age % (t < 0.6f ? 22 : 11) == 0) new RingParticle(npc.Center, Tint, radius + 170f, radius * 0.5f, 20).Emit();
		if (Age == Windup - 20) SoundEngine.PlaySound(SoundID.Item15 with { Pitch = 0.4f, Volume = 1.4f }, npc.Center);
		switch (Act) {
			case StageAct.Rise:
				Vector2 floor = BossPatternNPC.Ground(npc.Center + new Vector2(Main.rand.NextFloat(-radius - 90f, radius + 90f), 0f));
				new SparkParticle(floor, new Vector2(0f, -Main.rand.NextFloat(5f, 11f) * (0.4f + t)), Tint, 1.2f, 32, 0.97f).Emit();
				break;
			case StageAct.Shake:
				Dust grit = Dust.NewDustPerfect(npc.Center + new Vector2(Main.rand.NextFloat(-radius * 2f, radius * 2f), -radius - 60f),
					DustID.Stone, new Vector2(0f, Main.rand.NextFloat(2f, 6f)), 60, default, 1f + t);
				grit.noGravity = false;
				if (Age % 12 == 0) VfxShake.At(npc.Center, 4f * t, 0.4f, 1200f);
				break;
			case StageAct.Spin:
				for (int arm = 0; arm < 3; arm++) {
					float angle = Age * 0.25f + arm * MathHelper.TwoPi / 3f;
					Vector2 at = npc.Center + angle.ToRotationVector2() * (radius + 90f * (1f - t));
					if (Age % 2 == 0) new RibbonParticle(at, (angle + MathHelper.PiOver2).ToRotationVector2() * 5f, Tint, 10f, 18).Emit();
				}
				break;
			case StageAct.Recoil:
				Vector2 aim = (Main.player[npc.target].Center - npc.Center).SafeNormalize(Vector2.UnitY);
				Vector2 start = npc.Center + aim.RotatedByRandom(0.5f) * Main.rand.NextFloat(radius + 100f, radius + 320f);
				new SparkParticle(start, (npc.Center - start) / 12f, Color.White, 0.9f, 12, 1f).Emit();
				break;
			default:
				// A circle closes on the player: this one is aimed at them.
				if (Age % 15 == 0) new RingParticle(Main.player[npc.target].Center, Tint, 190f - 120f * t, 24f, 15).Emit();
				break;
		}
	}

	private void Climax(NPC npc, float radius) {
		SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f }, npc.Center);
		SoundEngine.PlaySound(SoundID.Item122 with { Volume = 1.2f }, npc.Center);
		VfxShake.At(npc.Center, 12f, 0.5f, 2000f);
		new RingParticle(npc.Center, Color.White, radius * 0.5f, radius + 300f, 24).Emit();
		new RingParticle(npc.Center, Tint, radius * 0.3f, radius + 480f, 36).Emit();
		new RoundGlowParticle(npc.Center, Vector2.Zero, Color.White, 4f, 14).Emit();
		for (int i = 0; i < 70; i++) {
			Vector2 dir = (i * MathHelper.TwoPi / 70f).ToRotationVector2();
			new SparkParticle(npc.Center + dir * radius * 0.6f, dir * Main.rand.NextFloat(6f, 18f), i % 4 == 0 ? Color.White : Tint, 1.4f, 34, 0.93f).Emit();
		}
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles,
		List<int> overPlayers, List<int> overWiresUI) => behindNPCs.Add(index);

	// Drawn behind the bosses, so they stand out against the dimmed world.
	public override bool PreDraw(ref Color lightColor) {
		float cinematic = ModContent.GetInstance<WispboundClientConfig>().BossAttackCinematics ? BossStageCamera.Presence(Projectile.Center) : 0f;
		float dim = cinematic * (Age < Windup ? Darkness * Math.Min(1f, Age / 30f) : Math.Max(0f, Darkness - (Age - Windup) / 60f));
		float flash = Age < Windup ? 0f : cinematic * Math.Max(0f, 1f - (Age - Windup) / 12f);
		Rectangle screen = new(-Main.screenWidth, -Main.screenHeight, Main.screenWidth * 3, Main.screenHeight * 3);
		Rectangle pixel = new(0, 0, 1, 1);
		if (dim > 0f) Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, screen, pixel, Color.Black * dim);
		if (flash > 0f) Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, screen, pixel, (Tint with { A = 0 }) * (0.5f * flash));
		if (Age < Windup) {
			float t = Age / (float)Windup;
			VfxTextures.Bloom(Main.spriteBatch, Projectile.Center - Main.screenPosition, Tint, 80f + 150f * t, 0.15f + 0.5f * t);
		}
		return false;
	}
}
