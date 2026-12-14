using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// Loose pages whirl in and a line writes itself across a blank leaf before they bind into the book.
	public static void UnfinishedTale(IntroStage s) {
		Vector2 leaf = s.Boss + new Vector2(-150f, -230f);
		float gone = 1f - s.P(72, 90);
		s.Box(leaf.X, leaf.Y, 300f, 120f, new Color(232, 214, 170), s.P(5, 20) * gone);
		for (int row = 0; row < 5; row++) {
			float written = Math.Clamp((s.T - 15 - row * 11) / 11f, 0f, 1f);
			float length = (row == 4 ? 120f : 260f) * written;
			for (float x = 0f; x < length; x += 22f)
				s.Box(leaf.X + 20f + x, leaf.Y + 18f + row * 20f, Math.Min(16f, length - x), 4f, new Color(40, 30, 30), gone);
		}
		for (int i = 0; i < 28; i++) {
			float p = s.P(i, 60 + i);
			float angle = i * 0.9f + s.T * 0.07f;
			s.Own("Items/Moon/TornPage", s.Boss + IntroStage.Around(angle, 40f + 460f * (1f - p)), angle * 2f, p < 1f ? 1f : 0f);
		}
		float ink = s.P(72, 100);
		for (int i = 0; i < 20 && ink > 0f; i++)
			s.Disc(s.Boss + IntroStage.Around(i * 0.7f, 30f + ink * 220f * (0.5f + IntroStage.Seed(i))), 4f + IntroStage.Seed(i + 3) * 10f, new Color(20, 14, 26), 1f - ink);
	}

	// His lantern swings on its chain out of the dark, and his skulls wake to its light.
	public static void ElderWisp(IntroStage s) {
		s.Box(0f, 0f, Main.screenWidth, Main.screenHeight, Color.Black, 0.45f * (1f - s.P(75, 95)));
		Vector2 pivot = s.Boss + new Vector2(0f, -400f);
		float swing = MathF.Sin(s.T * 0.09f) * Math.Max(0.1f, 1f - s.T / 110f);
		Vector2 lamp = pivot + IntroStage.Around(MathHelper.PiOver2 + swing, 250f);
		s.Chain("Chain", pivot, lamp + (pivot - lamp).SafeNormalize(Vector2.UnitY) * 60f);
		s.Glow(lamp, 150f + 20f * MathF.Sin(s.T * 0.3f), new Color(255, 205, 100));
		s.Own("NPCs/Boss/ElderLantern", lamp, swing);
		for (int i = 0; i < 8; i++) {
			float wake = s.P(30 + i * 5, 48 + i * 5);
			Vector2 at = s.Boss + new Vector2((IntroStage.Seed(i) - 0.5f) * 620f, 180f - (s.T - 30 - i * 5) * 2.4f);
			s.Glow(at, 40f, new Color(150, 255, 190), wake);
			s.Own("Projectiles/Boss/LanternSkull", at, MathF.Sin(s.T * 0.1f + i) * 0.3f, wake);
		}
	}

	// The guardian fairies gather in a ring around her. Nothing else.
	public static void ThresholdGuardian(IntroStage s) {
		string[] fairies = { "Forest", "Desert", "Ocean", "Storm", "Wisp", "Crystal" };
		for (int i = 0; i < fairies.Length; i++) {
			float shown = s.P(i * 7, 24 + i * 7);
			Vector2 at = s.Boss + IntroStage.Around(i * MathHelper.TwoPi / fairies.Length + s.T * 0.025f, MathHelper.Lerp(440f, 210f, shown));
			// the first four frames of each sheet are her calm form
			s.Own($"NPCs/Guardians/{fairies[i]}Guardian", at, 0f, shown, 8, s.T / 6 % 4);
		}
	}

	// In the black of the mine a lamp beam sweeps until it finds you; the roof comes loose.
	public static void SunkenForeman(IntroStage s) {
		s.Box(0f, 0f, Main.screenWidth, Main.screenHeight, Color.Black, 0.55f);
		Vector2 lamp = s.Boss + new Vector2(0f, -40f);
		float found = s.P(55, 75);
		float aim = MathHelper.Lerp((s.Player - lamp).ToRotation() + MathF.Sin(s.T * 0.09f) * 2.2f, (s.Player - lamp).ToRotation(), found);
		for (int i = -6; i <= 6; i++)
			s.Line(lamp, lamp + IntroStage.Around(aim + i * 0.035f, 620f), 12f, new Color(255, 200, 90), 0.16f);
		s.Glow(lamp, 60f, new Color(255, 170, 60));
		s.Item(ItemID.IronPickaxe, s.Boss + new Vector2(80f, -10f), -1.4f + 2.4f * s.P(66, 74));
		for (int i = 0; i < 24 && s.T > 74; i++) {
			float fall = (s.T - 74) * (6f + IntroStage.Seed(i) * 8f);
			s.Item(ItemID.StoneBlock, new Vector2(s.Boss.X + (IntroStage.Seed(i + 40) - 0.5f) * 800f, s.Boss.Y - 420f + fall), s.T * 0.1f + i);
		}
	}

	// Her sun comes up behind her, ringed by her stars, and opens into a fan of her feathers.
	public static void Alkonost(IntroStage s) {
		const string Art = "Projectiles/Sky/Art/";
		Vector2 sun = s.Boss + new Vector2(0f, MathHelper.Lerp(420f, -150f, s.P(0, 70)));
		Color gold = new(255, 196, 70);
		s.Glow(sun, 300f, gold);
		for (int i = 0; i < 16; i++)
			s.Beam(sun + IntroStage.Around(i * MathHelper.Pi / 8f + s.T * 0.012f, 60f),
				sun + IntroStage.Around(i * MathHelper.Pi / 8f + s.T * 0.012f, 60f + 380f * s.P(40, 80)), 26f, gold, 0.35f);
		s.Own(Art + "AlkonostSun", sun, s.T * 0.04f, 1f, 4, (int)(s.T / 6));
		for (int i = 0; i < 12; i++) {
			float angle = i * MathHelper.Pi / 6f + s.T * 0.035f;
			s.Own(Art + (i % 2 == 0 ? "AlkonostStar" : "AlkonostCrescent"), sun + IntroStage.Around(angle, 50f + 90f * s.P(25, 65)),
				angle + MathHelper.PiOver2, s.P(20 + i * 3, 35 + i * 3), 4, (int)(s.T / 6) + i);
		}
		for (int i = 0; i < 18; i++) {
			float angle = -MathHelper.Pi + i * MathHelper.Pi / 17f, p = s.P(66 + i % 5 * 2, 100 + i % 5 * 2);
			s.Own(Art + "AlkonostFeather", s.Boss + IntroStage.Around(angle, 80f + p * 320f), angle, p > 0f ? 1f - p * 0.5f : 0f, 4, (int)(s.T / 6) + i);
		}
	}

	// Her crescent comes down over her, her song goes out in waves and her comets fall.
	public static void Sirin(IntroStage s) {
		const string Art = "Projectiles/Sky/Art/";
		Vector2 moon = s.Boss + new Vector2(0f, MathHelper.Lerp(-520f, -170f, s.P(0, 55)));
		Color blue = new(150, 180, 255);
		s.Glow(moon, 220f, blue);
		s.Own(Art + "SirinCrescent", moon, MathF.Sin(s.T * 0.04f) * 0.25f, 1f, 4, (int)(s.T / 8));
		for (int i = 0; i < 8; i++) {
			float angle = i * MathHelper.PiOver4 - s.T * 0.04f;
			s.Own(Art + "SirinCrest", moon + IntroStage.Around(angle, 90f), angle + MathHelper.PiOver2, s.P(25 + i * 3, 40 + i * 3), 4, (int)(s.T / 6) + i);
		}
		for (int i = 0; i < 5; i++) {
			float age = s.T - 45 - i * 13;
			if (age is > 0f and < 55f) s.Ring(s.Boss, 30f + age * 7f, 8f, blue, 1f - age / 55f);
		}
		for (int i = 0; i < 20; i++) {
			float x = (IntroStage.Seed(i) - 0.5f) * 900f + MathF.Sin(s.T * 0.05f + i) * 40f;
			float y = -420f + (IntroStage.Seed(i + 11) * 500f + s.T * 3.5f) % 620f;
			s.Own(Art + "SirinComet", s.Boss + new Vector2(x, y), MathHelper.PiOver2 + MathF.Sin(s.T * 0.06f + i) * 0.4f, s.P(10, 30), 4, (int)(s.T / 6) + i);
		}
	}

	// Arrows close in from both flanks and three claw marks tear across the screen.
	public static void HuntMaster(IntroStage s) {
		for (int i = 0; i < 14; i++) {
			int side = i % 2 == 0 ? -1 : 1;
			float p = s.P(i * 3, 40 + i * 3);
			Vector2 spot = s.Boss + new Vector2(side * (90f + i * 7f), (i / 2 - 3) * 42f);
			s.Item(ItemID.WoodenArrow, Vector2.Lerp(spot + new Vector2(side * 800f, 0f), spot, p), side < 0 ? -MathHelper.PiOver2 : MathHelper.PiOver2);
		}
		for (int i = 0; i < 3; i++) {
			float tear = s.P(60 + i * 5, 68 + i * 5);
			if (tear <= 0f) continue;
			Vector2 from = s.Boss + new Vector2(-300f + i * 100f, -280f), to = from + new Vector2(360f, 520f);
			s.Line(from, Vector2.Lerp(from, to, tear), 20f, new Color(150, 220, 255), 0.7f * (1f - s.P(95, 115)));
			s.Line(from, Vector2.Lerp(from, to, tear), 6f, Color.White, 1f - s.P(95, 115));
		}
	}

	// High noon: the sun stands straight above, the air wavers, and the sickle swings.
	public static void Poludnitsa(IntroStage s) {
		Color glare = new(255, 235, 150);
		Vector2 sun = new(s.Boss.X, s.Boss.Y - 330f);
		s.Glow(sun, 340f, glare);
		s.Disc(sun, 70f * s.P(0, 40), Color.White);
		s.Box(sun.X - 70f * s.P(20, 60), sun.Y, 140f * s.P(20, 60), Main.screenHeight, glare, 0.18f);
		for (int row = 0; row < 12; row++)
			for (float x = 0f; x < Main.screenWidth; x += 24f)
				s.Box(x, s.Boss.Y + 40f + row * 22f + MathF.Sin(x * 0.03f + s.T * 0.2f + row) * 7f, 18f, 2f, glare, 0.3f);
		float swing = s.P(66, 82);
		float angle = MathHelper.Lerp(-2.8f, 0.9f, swing);
		s.Item(ItemID.Sickle, s.Boss + IntroStage.Around(angle, 110f), angle + 0.8f);
		for (int i = 1; i < 14 && swing is > 0f and < 1f; i++)
			s.Line(s.Boss + IntroStage.Around(angle - i * 0.1f, 140f), s.Boss + IntroStage.Around(angle - (i - 1) * 0.1f, 140f), 16f - i, Color.White, 1f - i / 14f);
	}
}
