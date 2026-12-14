using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// The storm picks its way toward it, strike by strike, and the last one is the beast.
	public static void Raiju(IntroStage s) {
		Color spark = new(150, 200, 255);
		float[] where = { -430f, 360f, -250f, 190f, -90f };
		for (int i = 0; i < where.Length; i++) {
			float age = s.T - 10 - i * 12;
			if (age is < 0f or > 16f) continue;
			Vector2 foot = s.Boss + new Vector2(where[i], 80f);
			s.Bolt(new Vector2(foot.X + 60f, -20f), foot, i, spark, 1f - age / 16f);
			s.Glow(foot, 80f, spark, 1f - age / 16f);
		}
		if (s.T is >= 72 and < 96) {
			for (int k = 0; k < 3; k++) s.Bolt(new Vector2(s.Boss.X + (k - 1) * 150f, -20f), s.Boss, 20 + k, spark, 1f - (s.T - 72) / 24f);
			s.Box(0f, 0f, Main.screenWidth, Main.screenHeight, Color.White, 0.5f * (1f - (s.T - 72) / 24f));
		}
	}

	// The marsh floods up, reeds grow through it, and the account book opens.
	public static void ReedBailiff(IntroStage s) {
		float level = MathHelper.Lerp(Main.screenHeight + 10f, s.Boss.Y + 80f, s.P(0, 55));
		s.Box(0f, level, Main.screenWidth, Main.screenHeight - level, new Color(40, 80, 60), 0.5f);
		for (int i = 0; i < 40; i++) {
			float x = (i + IntroStage.Seed(i)) * Main.screenWidth / 40f, tall = (110f + IntroStage.Seed(i + 5) * 190f) * s.P(i % 7 * 4, 55 + i % 7 * 4);
			Vector2 foot = new(x, Main.screenHeight), tip = new(x + MathF.Sin(s.T * 0.06f + i) * 16f, Main.screenHeight - tall - (Main.screenHeight - level));
			s.Line(foot, tip, 5f, new Color(115, 145, 70));
			s.Line(tip, tip + new Vector2(0f, 26f), 12f, new Color(100, 70, 40));
		}
		for (int i = 0; i < 6; i++) {
			float p = s.P(48 + i * 6, 62 + i * 6);
			s.Item(ItemID.Book, s.Boss + IntroStage.Around(i * MathHelper.Pi / 3f + s.T * 0.02f, 150f), MathF.Sin(s.T * 0.1f + i) * 0.3f, p);
		}
	}

	// His sword falls and stands upright, and his empty gauntlets rise to guard it.
	public static void HollowSovereign(IntroStage s) {
		Color cyan = new(90, 220, 255);
		float fall = s.P(8, 40), rise = s.P(44, 74);
		Vector2 sword = s.Boss + new Vector2(0f, MathHelper.Lerp(-640f, 0f, fall * fall));
		s.Glow(sword, 130f, cyan, fall);
		s.Own("NPCs/Abyss/Sovereign/SovereignSword", sword);
		for (int side = -1; side <= 1; side += 2) {
			Vector2 hand = s.Boss + new Vector2(side * 140f, MathHelper.Lerp(280f, 20f, rise) + MathF.Sin(s.T * 0.09f + side) * 8f);
			s.Glow(hand, 80f, cyan, rise);
			s.Own("NPCs/Abyss/Sovereign/" + (side < 0 ? "SovereignGauntlet" : "SovereignGauntletOpen"), hand, side * (1f - rise), rise);
		}
		if (s.T is >= 78 and < 102) s.Ring(s.Boss, 40f + (s.T - 78) * 14f, 8f, cyan, 1f - (s.T - 78) / 24f);
	}

	// Darkness, and in it two lights close, part and find you.
	public static void Likho(IntroStage s) {
		s.Box(0f, 0f, Main.screenWidth, Main.screenHeight, Color.Black, 0.6f);
		float open = s.P(15, 45) - s.P(52, 57) + s.P(57, 63) - s.P(68, 72) + s.P(72, 80) - s.P(108, 125);
		for (int side = -1; side <= 1; side += 2)
			s.Glow(s.Boss + new Vector2(side * (1f - open) * 220f, -150f), 110f, new Color(160, 90, 230), open);
		for (int i = 0; i < 10; i++) {
			float angle = i * MathHelper.TwoPi / 10f + MathF.Sin(s.T * 0.05f + i) * 0.15f;
			s.Line(s.Boss + IntroStage.Around(angle, 560f), s.Boss + IntroStage.Around(angle, 560f - 340f * s.P(70, 95)), 7f, new Color(120, 80, 170), 0.8f);
		}
	}

	// The tale of where his death is kept: in a chest a hare, in the hare a duck, in the duck a needle. It breaks.
	public static void Koschei(IntroStage s) {
		Vector2 at = s.Boss + new Vector2(0f, -170f);
		Color pale = new(130, 255, 190);
		s.Glow(at, 90f, pale);
		if (s.T < 20) s.Item(ItemID.Chest, at + new Vector2(MathF.Sin(s.T * 2f) * s.T * 0.3f, 0f));
		else if (s.T < 38) s.Npc(NPCID.Bunny, at + new Vector2((s.T - 20) * 4f - 36f, -MathF.Abs(MathF.Sin((s.T - 20) * 0.35f)) * 40f), 0f, 1f, s.T / 4);
		else if (s.T < 56) s.Npc(NPCID.Duck, at + new Vector2(0f, -(s.T - 38) * 2f), 0f, 1f, s.T / 4);
		else {
			float snap = s.P(76, 100);
			for (int half = -1; half <= 1; half += 2) {
				Vector2 middle = at + new Vector2(half * snap * 90f, snap * snap * 160f);
				Vector2 reach = IntroStage.Around(-0.5f + half * snap * 2f, half * 62f);
				s.Line(middle, middle + reach, 5f, new Color(230, 235, 240));
			}
		}
		foreach (int change in new[] { 20, 38, 56, 76 })
			if (s.T >= change && s.T < change + 16) s.Ring(at, (s.T - change) * 10f, 5f, pale, 1f - (s.T - change) / 16f);
		for (int i = 0; i < 18 && s.T > 76; i++)
			s.Item(ItemID.Bone, s.Boss + new Vector2((IntroStage.Seed(i) - 0.5f) * 700f, 200f - s.P(76, 105) * (60f + IntroStage.Seed(i + 2) * 200f)), s.T * 0.08f + i);
	}

	// Her fence of skulls lights up post by post, and she circles it in her cauldron.
	public static void BabaYaga(IntroStage s) {
		float floor = s.Boss.Y + 150f;
		for (int i = 0; i < 10; i++) {
			float x = s.Boss.X + (i - 4.5f) * 105f, up = s.P(i * 3, i * 3 + 16);
			s.Line(new Vector2(x, floor), new Vector2(x, floor - 90f * up), 7f, new Color(120, 90, 60));
			Vector2 skull = new(x, floor - 90f * up - 12f);
			s.Item(ItemID.Skull, skull, 0f, up);
			s.Glow(skull, 36f, new Color(170, 255, 90), s.P(35 + i * 4, 40 + i * 4));
		}
		float turn = s.P(20, 80) * MathHelper.TwoPi * 1.25f - MathHelper.Pi;
		for (int i = 6; i >= 0; i--) {
			Vector2 trail = s.Boss + new Vector2(MathF.Cos(turn - i * 0.16f) * 330f, MathF.Sin(turn - i * 0.16f) * 140f - 60f) * (1f - s.P(72, 84));
			s.Item(ItemID.Cauldron, trail, MathF.Sin(s.T * 0.25f) * 0.3f, i == 0 ? 1f : 0.35f - i * 0.04f);
		}
	}

	// Three throats light one after another and their fire meets below.
	public static void Zmey(IntroStage s) {
		Vector2 meet = s.Boss + new Vector2(0f, 150f);
		Vector2[] throats = { new(-300f, -150f), new(0f, -280f), new(300f, -150f) };
		for (int h = 0; h < 3; h++) {
			Vector2 from = s.Boss + throats[h];
			s.Glow(from, 80f, new Color(255, 120, 30), s.P(h * 14, h * 14 + 14));
			for (int i = 0; i < 16; i++) {
				float along = (s.T - 40 - h * 8 - i * 3) / 26f;
				if (along is <= 0f or >= 1f) continue;
				Vector2 at = Vector2.Lerp(from, meet, along) + new Vector2(MathF.Sin(along * 9f + h) * 26f, 0f);
				s.Proj(ProjectileID.Fireball, at, s.T * 0.2f + i);
			}
		}
		float blaze = s.P(74, 105);
		for (int i = 0; i < 24 && blaze > 0f; i++)
			s.Proj(ProjectileID.Fireball, meet + new Vector2((i - 11.5f) * 40f * blaze, -MathF.Abs(MathF.Sin(i * 1.7f + s.T * 0.2f)) * 60f), i, 1f - blaze);
	}

	// The pond swallows the screen to his chin, and fish leap over him.
	public static void Vodyanoy(IntroStage s) {
		float level = MathHelper.Lerp(Main.screenHeight + 20f, s.Boss.Y - 30f, s.P(0, 70)) + Main.screenHeight * s.P(105, 140);
		for (float x = 0f; x < Main.screenWidth; x += 10f) {
			float y = level + MathF.Sin(x * 0.015f + s.T * 0.12f) * 16f;
			s.Box(x, y, 10f, Math.Max(0f, Main.screenHeight - y), new Color(25, 110, 110), 0.55f);
			s.Box(x, y, 10f, 4f, new Color(150, 240, 230));
		}
		for (int i = 0; i < 7; i++) {
			float leap = (s.T - 35 - i * 9) / 38f;
			if (leap is <= 0f or >= 1f) continue;
			int side = i % 2 == 0 ? 1 : -1;
			Vector2 at = new(s.Boss.X + side * (320f - leap * 520f), level - MathF.Sin(leap * MathHelper.Pi) * 220f);
			s.Npc(NPCID.Goldfish, at, side * (leap - 0.5f) * 2.4f, 1f, s.T / 5, side < 0);
		}
	}
}
