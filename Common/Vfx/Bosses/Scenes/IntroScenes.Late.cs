using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Systems.Structures;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// Her vines grow in from every edge to the bulb, and she blooms.
	public static void Plantera(IntroStage s) {
		for (int v = 0; v < 7; v++) {
			Vector2 root = IntroStage.Around(v * MathHelper.TwoPi / 7f + 0.3f, 640f), last = root;
			float grown = s.P(v * 4, 50 + v * 4);
			Vector2 side = root.SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2);
			for (int k = 1; k <= 18 && k / 18f <= grown; k++) {
				Vector2 next = root * (1f - k / 20f) + side * MathF.Sin(k * 0.7f + v) * 30f;
				s.Chain("Chain26", s.Boss + last, s.Boss + next);
				last = next;
			}
			s.Npc(NPCID.PlanterasHook, s.Boss + last, (-root).ToRotation() + MathHelper.PiOver2, grown > 0f ? 1f : 0f, s.T / 10);
		}
		float bloom = s.P(74, 108);
		if (bloom <= 0f) return;
		s.Glow(s.Boss, 220f, new Color(240, 100, 170), 1f - bloom);
		for (int i = 0; i < 18; i++)
			s.Npc(NPCID.Spore, s.Boss + IntroStage.Around(i * MathHelper.TwoPi / 18f, 40f + bloom * 280f), bloom * 4f + i, 1f - bloom);
		for (int i = 0; i < 6; i++)
			s.Proj(ProjectileID.ThornBall, s.Boss + IntroStage.Around(i * MathHelper.Pi / 3f + 0.5f, 60f + bloom * 380f), bloom * 9f, 1f - bloom);
	}

	// Temple bricks stack into two towers and its fists crash together between them.
	public static void Golem(IntroStage s) {
		if (StructureRooms.At(s.Actor.Center) == RoomKind.Sanctum) {
			GolemRises(s);
			return;
		}
		float floor = s.Boss.Y + s.Actor.height * 0.5f;
		for (int side = -1; side <= 1; side += 2) {
			for (int row = 0; row < 9; row++)
				for (int col = 0; col < 3; col++) {
					float p = s.P(row * 5 + col, row * 5 + col + 18);
					Vector2 spot = new(s.Boss.X + side * (230f + col * 16f), floor - 8f - row * 16f);
					s.Block(TileID.LihzahrdBrick, Vector2.Lerp(spot - new Vector2(0f, 500f), spot, p * p), p > 0f ? 1f : 0f);
				}
			float punch = s.P(62, 74);
			s.Npc(side < 0 ? NPCID.GolemFistLeft : NPCID.GolemFistRight,
				new Vector2(s.Boss.X + side * MathHelper.Lerp(520f, 60f, punch * punch), s.Boss.Y), 0f, s.P(45, 55));
			s.Glow(s.Boss + new Vector2(side * 18f, -s.Actor.height * 0.5f), 40f, new Color(255, 150, 20), s.P(78, 90));
		}
	}

	// Two of his sharknados spin up around him, spitting sharks, and bubbles climb.
	public static void DukeFishron(IntroStage s) {
		float rise = s.P(0, 60);
		for (int side = -1; side <= 1; side += 2)
			for (int i = 0; i < 16 && i / 16f < rise; i++)
				s.Proj(ProjectileID.Sharknado, s.Boss + new Vector2(side * 400f + MathF.Sin(s.T * 0.1f + i * 0.5f) * (6f + i * 2f), 300f - i * 36f),
					0f, 1f, s.T / 4 + i);
		for (int i = 0; i < 16; i++) {
			float height = i * 26f, angle = s.T * 0.17f + i * 0.75f;
			Vector2 at = new(s.Boss.X + MathF.Cos(angle) * (60f + i * 15f), s.Boss.Y + 220f - height);
			s.Npc(NPCID.Sharkron, at, MathF.Sin(angle) > 0f ? 0f : MathHelper.Pi, s.P(20 + i * 3, 35 + i * 3), s.T / 5);
		}
		for (int i = 0; i < 18; i++)
			s.Npc(NPCID.DetonatingBubble, new Vector2(IntroStage.Seed(i) * Main.screenWidth, Main.screenHeight - (s.T * (2f + IntroStage.Seed(i + 7) * 4f)) % 600f), 0f, 0.8f);
	}

	// Her prismatic streaks fan out into two wings and a halo.
	public static void Empress(IntroStage s) {
		for (int i = 0; i < 9; i++) {
			float p = s.P(10 + i * 5, 40 + i * 5);
			Color hue = Main.hslToRgb(i / 9f, 1f, 0.68f);
			for (int side = -1; side <= 1; side += 2) {
				float angle = -MathHelper.PiOver2 + side * (0.35f + i * 0.23f) * p, reach = (360f - i * 18f) * p;
				for (int k = 1; k <= 5 && p > 0f; k++)
					s.Proj(ProjectileID.HallowBossRainbowStreak, s.Boss + IntroStage.Around(angle, 50f + reach * k / 5f), angle, p, 0, hue);
				s.Glow(s.Boss + IntroStage.Around(angle, 50f + reach), 40f, hue, p);
			}
		}
		for (int i = 0; i < 12; i++) {
			float angle = i * MathHelper.Pi / 6f + s.T * 0.05f;
			s.Proj(ProjectileID.HallowBossRainbowStreak, s.Boss + IntroStage.Around(angle, 200f), angle + MathHelper.Pi, s.P(50, 70), 0, Main.hslToRgb(i / 12f, 1f, 0.7f));
		}
	}

	// His ritual circle turns into being, his followers take their places and the orb gathers.
	public static void Cultist(IntroStage s) {
		Color blue = new(130, 150, 255);
		float draw = s.P(25, 75);
		s.Glow(s.Boss, 260f, blue, 0.5f * draw);
		s.Proj(ProjectileID.CultistRitual, s.Boss, s.T * 0.025f, draw);
		for (int i = 0; i < 6; i++) {
			Vector2 here = s.Boss + IntroStage.Around(i * MathHelper.Pi / 3f - MathHelper.PiOver2 + s.T * 0.006f, 204f);
			s.Npc(i % 2 == 0 ? NPCID.CultistDevote : NPCID.CultistArcherBlue, here, 0f, s.P(i * 6, i * 6 + 12), 0, here.X > s.Boss.X);
		}
		float orb = s.P(60, 90);
		if (orb <= 0f) return;
		Vector2 top = s.Boss + new Vector2(0f, -190f);
		s.Proj(ProjectileID.CultistBossLightningOrb, top, 0f, orb, s.T / 5);
		for (int i = 0; i < 3 && s.T > 76; i++) s.Bolt(top, s.Boss + IntroStage.Around(i * 2.1f + 0.5f, 204f), i, blue, 1f - s.P(100, 115));
	}

	// Only the eyes of his hands: two slits open in the dark, find you, and blink.
	public static void MoonLord(IntroStage s) {
		Color teal = new(90, 240, 210);
		float blink = 1f - s.P(86, 91) + s.P(91, 98);
		for (int side = -1; side <= 1; side += 2) {
			int start = side < 0 ? 8 : 26;
			float open = s.P(start, start + 32);
			Vector2 eye = s.Boss + new Vector2(side * 260f, -20f);
			s.Glow(eye, 190f, teal, open * blink);
			// the eyeball is widened from a slit by cutting it, never by stretching it
			int width = (int)(27f * open * blink) * 2;
			if (width < 2) continue;
			s.Art("Extra_17", eye, 0f, 1f, new Rectangle((54 - width) / 2, 0, width, 92));
			Vector2 gaze = (s.Player - eye).SafeNormalize(Vector2.UnitY) * new Vector2(9f, 20f) * s.P(58, 70);
			if (width > 36) s.Art("Extra_19", eye + gaze, 0f, s.P(start + 22, start + 32));
		}
	}
}
