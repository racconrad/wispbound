using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// Crystals gather into a crown over her while her court bounces in.
	public static void QueenSlime(IntroStage s) {
		for (int i = 0; i < 15; i++) {
			Vector2 crown = new((i - 7) * 24f, -150f - (i % 4 == 3 ? 52f : 0f) - (i == 7 ? 22f : 0f));
			Vector2 from = IntroStage.Around(i * 2.4f, 520f);
			float p = s.P(i * 2, 55 + i * 2);
			s.Proj(ProjectileID.QueenSlimeGelAttack, s.Boss + Vector2.Lerp(from, crown, p), (1f - p) * 8f);
		}
		int[] court = { NPCID.QueenSlimeMinionBlue, NPCID.QueenSlimeMinionPink, NPCID.QueenSlimeMinionPurple };
		for (int i = 0; i < 6; i++) {
			float x = (i - 2.5f) * 130f, hop = MathF.Abs(MathF.Sin(s.T * 0.1f + i)) * 70f;
			s.Npc(court[i % 3], s.Boss + new Vector2(x * (2f - s.P(20, 70)), 110f - hop), 0f, s.P(20, 35), s.T / 8);
		}
	}

	// Its probes take up a ring one by one, light up around its lure, and break formation.
	public static void Destroyer(IntroStage s) {
		Color red = new(255, 40, 30);
		s.Glow(s.Boss, 130f, red, s.P(55, 80));
		s.Item(ItemID.MechanicalWorm, s.Boss, 0f, s.P(5, 25));
		for (int i = 0; i < 12; i++) {
			float angle = i * MathHelper.TwoPi / 12f - s.T * 0.03f;
			Vector2 at = s.Boss + IntroStage.Around(angle, 230f + s.P(80, 120) * 220f);
			if (s.T > 35 + i * 3) {
				s.Beam(at, s.Boss, 8f, red, 0.6f * (1f - s.P(78, 92)));
				s.Glow(at, 44f, red);
			}
			s.Npc(NPCID.Probe, at, angle + MathHelper.Pi, s.P(i * 3, i * 3 + 8));
		}
	}

	// Its own lasers close into a ring from every side, and then it fires.
	public static void Retinazer(IntroStage s) {
		float close = s.P(8, 70), size = MathHelper.Lerp(320f, 70f, close);
		Color red = new(255, 40, 40);
		for (int i = 0; i < 8; i++) {
			float angle = i * MathHelper.PiOver4 + (1f - close) * 4f;
			Vector2 at = s.Boss + IntroStage.Around(angle, size);
			float shown = s.P(i * 4, i * 4 + 10) * (1f - s.P(72, 82));
			s.Glow(at, 26f, red, shown);
			s.Proj(ProjectileID.DeathLaser, at, angle + MathHelper.PiOver2, shown);
		}
		if (s.T < 74) return;
		Vector2 aim = (s.Player - s.Boss).SafeNormalize(Vector2.UnitY);
		s.Beam(s.Boss, s.Boss + aim * 1600f, 70f * (1f - s.P(80, 105)), red);
		for (int i = 0; i < 12; i++)
			s.Proj(ProjectileID.DeathLaser, s.Boss + aim * ((s.T - 74) * 40f - i * 70f), aim.ToRotation() - MathHelper.PiOver2,
				(s.T - 74) * 40f > i * 70f ? 1f - s.P(95, 110) : 0f);
	}

	// Cursed fire spirals into its mouth, then pours back out at you.
	public static void Spazmatism(IntroStage s) {
		s.Glow(s.Boss, 190f, new Color(130, 230, 70), s.P(30, 70) * (1f - s.P(95, 115)));
		for (int i = 0; i < 24; i++) {
			float angle = i * 0.55f + s.T * 0.13f;
			float radius = (90f + i * 11f) * (1f - s.P(20, 70));
			s.Proj(ProjectileID.CursedFlameHostile, s.Boss + IntroStage.Around(angle, radius), angle, radius > 20f ? 1f : 0f, s.T / 4);
		}
		Vector2 aim = (s.Player - s.Boss).SafeNormalize(Vector2.UnitY);
		for (int i = 0; i < 36; i++) {
			float along = (s.T - 72 - i) * 14f;
			if (along <= 0f || along > 460f) continue;
			s.Proj(ProjectileID.CursedFlameHostile, s.Boss + aim.RotatedBy((IntroStage.Seed(i) - 0.5f) * 0.7f) * along, along * 0.05f, 1f - along / 500f, s.T / 4);
		}
	}

	// Its four arms fly in from the corners and lock together.
	public static void SkeletronPrime(IntroStage s) {
		int[] arms = { NPCID.PrimeCannon, NPCID.PrimeSaw, NPCID.PrimeVice, NPCID.PrimeLaser };
		for (int i = 0; i < 4; i++) {
			Vector2 corner = new(i % 2 == 0 ? -760f : 760f, i < 2 ? -420f : 420f);
			Vector2 spot = new(i % 2 == 0 ? -170f : 170f, i < 2 ? -70f : 120f);
			float p = s.P(8 + i * 12, 40 + i * 12);
			Vector2 at = s.Boss + Vector2.Lerp(corner, spot, p);
			s.Chain("Arm_Bone_2", s.Boss, at, p >= 1f ? 1f : 0f);
			s.Npc(arms[i], at, arms[i] == NPCID.PrimeSaw ? s.T * 0.6f : (1f - p) * 6f);
			if (p >= 1f && s.T < 52 + i * 12) s.Glow(at, 90f, new Color(160, 220, 255));
		}
	}
}
