using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// In its own sanctum the sun behind the altar ignites, the temple gives up its stones and the guardian
	// rises out of the floor; the head comes down last.
	private static void GolemRises(IntroStage s) {
		Vector2 body = s.Boss, sun = body + new Vector2(0f, -140f);
		float feet = body.Y + s.Actor.height * 0.5f, lit = s.P(0, 40);
		s.Glow(sun, 80f + 220f * lit, new Color(255, 170, 40), lit);
		s.Ring(sun, 60f + 150f * lit, 10f, new Color(255, 210, 90), lit);
		for (int i = 0; i < 12; i++)
			s.Line(sun + IntroStage.Around(i * MathHelper.Pi / 6f, 230f * lit), sun + IntroStage.Around(i * MathHelper.Pi / 6f, 320f * lit),
				6f, new Color(255, 190, 60), lit);
		for (int i = 0; i < 44; i++) {
			float p = s.P(i, i + 34);
			if (p <= 0f || p >= 1f)
				continue;
			Vector2 from = new(body.X + (IntroStage.Seed(i) - 0.5f) * 1000f, feet - IntroStage.Seed(i + 9) * 30f);
			Vector2 to = body + new Vector2((IntroStage.Seed(i + 3) - 0.5f) * s.Actor.width, (IntroStage.Seed(i + 5) - 0.5f) * s.Actor.height);
			s.Block(TileID.LihzahrdBrick, Vector2.Lerp(from, to, p) - new Vector2(0f, MathF.Sin(p * MathHelper.Pi) * 90f), 1f);
		}
		Main.instance.LoadNPC(NPCID.Golem);
		var sheet = TextureAssets.Npc[NPCID.Golem].Value;
		int shown = (int)(sheet.Height / Math.Max(1, Main.npcFrameCount[NPCID.Golem]) * s.P(14, 68));
		if (shown > 0)
			s.Art("NPC_" + NPCID.Golem, new Vector2(body.X, feet - shown * 0.5f), 0f, 1f, new Rectangle(0, 0, sheet.Width, shown));
		float fall = s.P(40, 74);
		Vector2 head = body + new Vector2(0f, -s.Actor.height * 0.5f - 20f - 340f * (1f - fall * fall));
		s.Npc(NPCID.GolemHead, head, 0f, s.P(36, 46));
		for (int side = -1; side <= 1; side += 2) {
			float slide = s.P(76, 100);
			s.Npc(side < 0 ? NPCID.GolemFistLeft : NPCID.GolemFistRight,
				body + new Vector2(side * MathHelper.Lerp(420f, s.Actor.width * 0.5f + 30f, slide), 0f), 0f, s.P(72, 82));
		}
		s.Glow(head, 70f, new Color(255, 150, 20), s.P(76, 92));
	}
}
