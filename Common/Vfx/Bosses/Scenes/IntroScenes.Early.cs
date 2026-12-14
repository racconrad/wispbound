using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Bosses;

// Each scene alludes to its boss without ever showing it: its servants, weapons, matter and signs.
internal static partial class IntroScenes
{
	// His crown drops onto him and his subjects rain down around.
	public static void KingSlime(IntroStage s) {
		float drop = s.P(5, 55), settle = Math.Max(0f, 1f - (s.T - 55) / 40f);
		float bounce = s.T > 55 ? MathF.Abs(MathF.Sin((s.T - 55) * 0.22f)) * 46f * settle : 0f;
		for (int i = 0; i < 14; i++) {
			float p = s.P(20 + i * 5, 55 + i * 5);
			if (p <= 0f) continue;
			Vector2 at = s.Boss + new Vector2((i - 6.5f) * 74f + (i < 7 ? -60f : 60f), MathHelper.Lerp(-520f, 60f, p * p));
			s.Npc(NPCID.BlueSlime, at, 0f, 1f, p >= 1f ? s.T / 10 : 0, false, new Color(40, 110, 255, 170));
		}
		s.Art("Extra_39", s.Boss + new Vector2(0f, MathHelper.Lerp(-560f, -s.Actor.height * 0.6f - 24f, drop * drop) - bounce), (1f - drop) * 7f);
	}

	// Its servants open one by one around an empty centre, stare into it, and rush in.
	public static void EyeOfCthulhu(IntroStage s) {
		for (int i = 0; i < 12; i++) {
			Vector2 out_ = IntroStage.Around(i * MathHelper.TwoPi / 12f, 250f);
			s.Npc(NPCID.ServantofCthulhu, s.Boss + out_ * (1f - s.P(85, 118)), (-out_).ToRotation() - MathHelper.PiOver2, s.P(i * 5, i * 5 + 8), s.T / 8);
		}
		s.Ring(s.Boss, 150f - 60f * s.P(40, 75), 4f, new Color(200, 30, 40), s.P(40, 60));
	}

	// Its bait trembles in the open while its brood snakes past, and the ground throws up what it sheds.
	public static void EaterOfWorlds(IntroStage s) {
		s.Glow(s.Boss, 120f, new Color(170, 105, 220), s.P(5, 30));
		s.Item(ItemID.WormFood, s.Boss, MathF.Sin(s.T * 0.8f) * 0.35f * s.P(20, 58), s.P(5, 25));
		for (int i = 0; i < 18; i++) {
			float u = s.T * 11f - i * 46f - 620f;
			Vector2 at = s.Boss + new Vector2(u, MathF.Sin(u * 0.011f) * 150f + 70f);
			float angle = MathF.Atan2(MathF.Cos(u * 0.011f) * 150f * 0.011f, 1f);
			s.Glow(at, 46f, new Color(170, 105, 220), 0.7f);
			if (i % 2 == 0) s.Npc(NPCID.EaterofSouls, at, angle - MathHelper.PiOver2, 1f, s.T / 6 + i);
			else s.Npc(NPCID.VileSpit, at, s.T * 0.2f + i);
		}
		float burst = s.P(58, 100);
		for (int i = 0; i < 16 && burst is > 0f and < 1f; i++)
			s.Item(i % 2 == 0 ? ItemID.ShadowScale : ItemID.RottenChunk, s.Boss + IntroStage.Around(i * MathHelper.Pi / 8f, 40f + burst * 330f),
				burst * 7f + i, 1f - burst);
	}

	// Its creepers close in around nothing, circling the flesh it leaves behind.
	public static void Brain(IntroStage s) {
		s.Glow(s.Boss, 170f, new Color(220, 60, 90), s.P(45, 75));
		for (int i = 0; i < 14; i++) {
			float angle = i * MathHelper.TwoPi / 14f + s.T * 0.045f;
			s.Npc(NPCID.Creeper, s.Boss + IntroStage.Around(angle, MathHelper.Lerp(440f, 130f, s.P(0, 75))));
		}
		for (int i = 0; i < 6; i++)
			s.Item(ItemID.TissueSample, s.Boss + IntroStage.Around(i * MathHelper.Pi / 3f - s.T * 0.07f, 55f), s.T * 0.05f + i, s.P(30, 70));
	}

	// The swarm builds a honeycomb around her, then bursts out of it.
	public static void QueenBee(IntroStage s) {
		float burst = s.P(76, 115);
		for (int i = 0; i < 36; i++) {
			int side = i / 6;
			Vector2 cell = Vector2.Lerp(IntroStage.Around(side * MathHelper.Pi / 3f, 200f), IntroStage.Around((side + 1) * MathHelper.Pi / 3f, 200f), i % 6 / 6f);
			s.Item(ItemID.Hive, s.Boss + cell * (1f + burst * 2.6f), burst * 6f, s.P(30 + i, 42 + i) * (1f - burst));
		}
		s.Glow(s.Boss, 200f, new Color(255, 185, 40), s.P(42, 70) * (1f - burst));
		for (int i = 0; i < 30; i++) {
			int side = i / 5;
			Vector2 spot = Vector2.Lerp(IntroStage.Around(side * MathHelper.Pi / 3f, 200f), IntroStage.Around((side + 1) * MathHelper.Pi / 3f, 200f), i % 5 / 5f);
			Vector2 start = new(i % 2 == 0 ? -700f : 700f, (IntroStage.Seed(i) - 0.5f) * 500f);
			Vector2 buzz = IntroStage.Around(s.T * 0.4f + i, 5f);
			Vector2 at = s.Boss + Vector2.Lerp(start, spot, s.P(i, 40 + i)) * (1f + burst * 2.6f) + buzz;
			s.Npc(NPCID.Bee, at, 0f, 1f, s.T / 3 + i, at.X < s.Boss.X);
		}
	}

	// Its hands claw up from below, trailing bone, and clap.
	public static void Skeletron(IntroStage s) {
		float rise = s.P(8, 50), clap = s.P(60, 72);
		for (int side = -1; side <= 1; side += 2) {
			Vector2 low = s.Boss + new Vector2(side * 300f, 560f), high = s.Boss + new Vector2(side * 230f, 40f);
			Vector2 hand = Vector2.Lerp(Vector2.Lerp(low, high, rise), s.Boss + new Vector2(side * 36f, -140f), clap);
			for (int k = 1; k < 9; k++) s.Item(ItemID.Bone, Vector2.Lerp(low, hand, k / 9f), k * 0.7f);
			s.Npc(NPCID.SkeletronHand, hand, side * (1f - clap) * 0.4f, 1f, 0, side > 0);
		}
		for (int i = 0; i < 8; i++) {
			float fly = s.P(72, 115);
			if (fly > 0f)
				s.Proj(ProjectileID.Skull, s.Boss + new Vector2(0f, -140f) + IntroStage.Around(i * MathHelper.PiOver4 + fly * 3f, 30f + fly * 300f),
					0f, 1f - fly * 0.6f, s.T / 6);
		}
	}

	// A line of ice spikes races toward it from both sides, and shadows reach in.
	public static void Deerclops(IntroStage s) {
		for (int i = 0; i < 9; i++)
			for (int side = -1; side <= 1; side += 2) {
				float p = s.P(10 + i * 6, 18 + i * 6);
				Vector2 at = new(s.Boss.X + side * (560f - i * 56f), s.Boss.Y + s.Actor.height * 0.5f - p * (24f + i * 3f));
				if (p > 0f) s.Proj(ProjectileID.DeerclopsIceSpike, at, -MathHelper.PiOver2 + side * 0.2f, p, i);
			}
		for (int i = 0; i < 6; i++) {
			Vector2 out_ = IntroStage.Around(i * MathHelper.Pi / 3f + 0.4f, 1f);
			s.Proj(ProjectileID.InsanityShadowHostile, s.Boss + out_ * MathHelper.Lerp(520f, 150f, s.P(35, 90)), out_.ToRotation() + MathHelper.Pi, s.P(35, 60), s.T / 8);
		}
		for (int i = 0; i < 40; i++)
			s.Proj(ProjectileID.SnowBallFriendly, new Vector2((IntroStage.Seed(i) * Main.screenWidth + s.T * 5f) % Main.screenWidth,
				(IntroStage.Seed(i + 99) * Main.screenHeight + s.T * 3f) % Main.screenHeight), s.T * 0.1f + i, 0.75f);
	}

	// Out of one side its eyes open and take aim, with the hungry straining beside them.
	public static void WallOfFlesh(IntroStage s) {
		float edge = MathHelper.Lerp(-120f, s.Boss.X - 190f, s.P(5, 65));
		for (int i = 0; i < 14; i++)
			s.Npc(NPCID.TheHungryII, new Vector2(edge - 90f + MathF.Sin(s.T * 0.12f + i) * 30f, (i + 0.5f) * Main.screenHeight / 14f), 0f, 1f, s.T / 6 + i, true);
		for (int side = -1; side <= 1; side += 2) {
			Vector2 eye = new(edge, s.Boss.Y + side * 190f);
			s.Glow(eye, 150f, new Color(255, 60, 90), s.P(20, 60));
			s.Npc(NPCID.WallofFleshEye, eye, 0f, 1f, 0, true);
			if (s.T <= 72) continue;
			Vector2 aim = (s.Player - eye).SafeNormalize(Vector2.UnitX);
			s.Beam(eye, eye + aim * 900f, 40f, new Color(255, 60, 90), 1f - s.P(95, 110));
			for (int k = 0; k < 7; k++)
				s.Proj(ProjectileID.EyeLaser, eye + aim * ((s.T - 72) * 22f - k * 90f), aim.ToRotation() + MathHelper.PiOver2, (s.T - 72) * 22f > k * 90f ? 1f : 0f);
		}
	}
}
