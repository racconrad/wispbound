using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vanilla.Bosses;

namespace Wispbound.Content.Projectiles.VanillaBoss;

// The set piece: the world darkens, energy gathers the way this kind of attack does, then it lets go. Lesser
// cues say much less, so the set piece keeps meaning a screen-wide attack.
public partial class BossStage
{
	private const float Darkness = 0.5f;

	private Color Tint {
		get {
			int rgb = (int)Projectile.ai[1];
			return new Color(rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255);
		}
	}

	private Player Target(NPC npc) => Main.player[npc.HasValidTarget ? npc.target : Main.myPlayer];

	private Vector2 Aim(NPC npc) => (Target(npc).Center - npc.Center).SafeNormalize(Vector2.UnitY);

	private void Show(NPC npc) {
		float radius = Math.Max(npc.width, npc.height) * 0.5f;
		if (Cue == Cue.Gesture) Body(npc, radius);
		if (Cue != Cue.Full) return;
		if (Age == 0) SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.6f }, npc.Center);
		if (Age == Windup - 20) SoundEngine.PlaySound(SoundID.Item15 with { Pitch = 0.4f, Volume = 1.4f }, npc.Center);
		if (Age < Windup) Gather(npc, radius, Age / (float)Windup);
		else if (Age == Windup) Climax(npc, radius);
		Lighting.AddLight(npc.Center, Tint.ToVector3() * 1.1f);
	}

	// What the boss's own body gives away before a charge or a blow.
	private void Body(NPC npc, float radius) {
		if (Age >= Lead) return;
		if (Age == 0) SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.7f, Volume = 1.2f }, npc.Center);
		switch (Act) {
			case StageAct.Recoil:
				// Braced backwards: dust is shoved out behind.
				Grit(npc.Center - Aim(npc) * radius, -Aim(npc) * Main.rand.NextFloat(2f, 5f));
				break;
			case StageAct.Rise or StageAct.Shake:
				Grit(npc.Bottom + new Vector2(Main.rand.NextFloat(-radius, radius), 0f), new Vector2(0f, Main.rand.NextFloat(-1f, 3f)));
				break;
			case StageAct.Spin:
				Vector2 way = (Age * 0.45f).ToRotationVector2();
				Grit(npc.Center + way * radius, way.RotatedBy(MathHelper.PiOver2) * 4f);
				break;
			default:
				// A glint where it looks from, just before it moves.
				if (Age == Lead - 12) new GlowParticle(npc.Center + Aim(npc) * radius * 0.5f, Vector2.Zero, Tint, 1.2f, 12).Emit();
				break;
		}
	}

	private static void Grit(Vector2 at, Vector2 velocity) =>
		Dust.NewDustPerfect(at, DustID.Smoke, velocity, 80, default, 1.4f).noGravity = true;

	private void Gather(NPC npc, float radius, float t) {
		int many = 1 + (int)(t * 3f);
		switch (Act) {
			case StageAct.Rise:
				// Columns climbing out of the floor.
				for (int i = 0; i < many; i++) {
					Vector2 floor = BossPatternNPC.Ground(npc.Center + new Vector2(Main.rand.NextFloat(-radius - 140f, radius + 140f), 0f));
					new SparkParticle(floor, new Vector2(0f, -Main.rand.NextFloat(6f, 13f) * (0.4f + t)), Tint, 1.2f, 32, 0.97f).Emit();
				}
				break;
			case StageAct.Shake:
				// Rock shaken loose from above.
				Dust grit = Dust.NewDustPerfect(npc.Center + new Vector2(Main.rand.NextFloat(-radius * 3f, radius * 3f), -radius - 90f),
					DustID.Stone, new Vector2(0f, Main.rand.NextFloat(2f, 7f)), 60, default, 1f + t);
				grit.noGravity = false;
				if (Age % 10 == 0) VfxShake.At(npc.Center, 5f * t, 0.4f, 1200f);
				break;
			case StageAct.Spin:
				for (int arm = 0; arm < 3; arm++) {
					float angle = Age * 0.25f + arm * MathHelper.TwoPi / 3f;
					Vector2 at = npc.Center + angle.ToRotationVector2() * (radius + 110f * (1f - t));
					if (Age % 2 == 0) new RibbonParticle(at, (angle + MathHelper.PiOver2).ToRotationVector2() * 5f, Tint, 10f, 18).Emit();
				}
				break;
			case StageAct.Recoil:
				// Pulled in from the side it is about to fire at.
				Vector2 front = npc.Center + Aim(npc) * radius;
				for (int i = 0; i < many; i++) {
					Vector2 start = front + Aim(npc).RotatedByRandom(0.6f) * Main.rand.NextFloat(80f, 260f);
					new SparkParticle(start, (front - start) / 12f, i == 0 ? Color.White : Tint, 0.9f, 12, 1f).Emit();
				}
				break;
			default:
				// A circle closes on the player: this one is aimed at them.
				if (Age % 15 == 0) new RingParticle(Target(npc).Center, Tint, 210f - 130f * t, 24f, 15).Emit();
				break;
		}
	}

	private void Climax(NPC npc, float radius) {
		SoundEngine.PlaySound(Act is StageAct.Rise or StageAct.Shake ? SoundID.Roar with { Pitch = -0.2f } : SoundID.Item122 with { Volume = 1.2f }, npc.Center);
		VfxShake.At(npc.Center, Act == StageAct.Shake ? 14f : 8f, 0.5f, 2000f);
		switch (Act) {
			case StageAct.Rise:
				for (int i = 0; i < 50; i++)
					new SparkParticle(npc.Center + new Vector2(Main.rand.NextFloat(-radius - 120f, radius + 120f), radius),
						new Vector2(0f, -Main.rand.NextFloat(9f, 20f)), i % 4 == 0 ? Color.White : Tint, 1.3f, 30, 0.93f).Emit();
				break;
			case StageAct.Shake:
				// A flat shockwave along the floor.
				Vector2 floor = BossPatternNPC.Ground(npc.Center);
				new RingParticle(floor, Tint, 20f, radius + 460f, 30, 0f, new Vector2(1f, 0.25f)).Emit();
				for (int i = 0; i < 40; i++)
					Dust.NewDustPerfect(floor, DustID.Stone, new Vector2(Main.rand.NextFloat(-12f, 12f), -Main.rand.NextFloat(1f, 6f)), 60, default, 1.8f);
				break;
			case StageAct.Spin:
				for (int i = 0; i < 60; i++) {
					float angle = i % 3 * MathHelper.TwoPi / 3f + i / 3 * 0.22f;
					Vector2 way = angle.ToRotationVector2();
					new SparkParticle(npc.Center + way * radius * 0.5f, way.RotatedBy(0.9f) * (4f + i / 3 * 0.6f), Tint, 1.3f, 34, 0.95f).Emit();
				}
				break;
			case StageAct.Recoil:
				for (int i = 0; i < 40; i++)
					new SparkParticle(npc.Center + Aim(npc) * radius, Aim(npc).RotatedByRandom(0.5f) * Main.rand.NextFloat(6f, 20f), i % 4 == 0 ? Color.White : Tint, 1.3f, 26, 0.92f).Emit();
				break;
			default:
				new RingParticle(Target(npc).Center, Color.White, 20f, 90f, 16).Emit();
				new GlowParticle(npc.Center, Vector2.Zero, Tint, 2.4f, 16).Emit();
				break;
		}
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles,
		List<int> overPlayers, List<int> overWiresUI) => behindNPCs.Add(index);

	// Drawn behind the bosses, so they stand out against the dimmed world.
	public override bool PreDraw(ref Color lightColor) {
		if (Cue != Cue.Full) return false;
		float cinematic = ModContent.GetInstance<WispboundClientConfig>().BossAttackCinematics ? BossStageCamera.Presence(Projectile.Center) : 0f;
		float dim = cinematic * (Age < Windup ? Darkness * Math.Min(1f, Age / 30f) : Math.Max(0f, Darkness - (Age - Windup) / 60f));
		float flash = Age < Windup ? 0f : cinematic * Math.Max(0f, 1f - (Age - Windup) / 12f);
		Rectangle screen = new(-Main.screenWidth, -Main.screenHeight, Main.screenWidth * 3, Main.screenHeight * 3);
		Rectangle pixel = new(0, 0, 1, 1);
		if (dim > 0f) Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, screen, pixel, Color.Black * dim);
		if (flash > 0f) Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, screen, pixel, (Tint with { A = 0 }) * (0.4f * flash));
		return false;
	}
}
