using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vfx.Bosses;

internal static partial class IntroScenes
{
	// Marble shards rise from the floor and gather where she forms, drawn in by gold threads; her own pieces assemble
	// in the fight itself (LastInnocent.FormScene).
	public static void LastInnocent(IntroStage s) {
		const string Art = "NPCs/Marble/Innocent/Art/";
		Color gold = new(255, 214, 110);
		s.Box(0f, 0f, Main.screenWidth, Main.screenHeight, Color.Black, 0.4f * (1f - s.P(80, 100)));
		Vector2 heart = s.Boss;
		for (int i = 0; i < 14; i++) {
			float angle = IntroStage.Seed(i) * MathHelper.TwoPi;
			float gather = s.P(10 + i * 2, 60 + i * 2);
			Vector2 from = heart + new Vector2((IntroStage.Seed(i + 30) - 0.5f) * 700f, 260f);
			Vector2 at = Vector2.Lerp(from, heart + IntroStage.Around(angle, 40f + IntroStage.Seed(i + 7) * 30f), gather);
			if (gather > 0.05f) s.Line(at, heart, 2f, gold, 0.5f * gather * (1f - s.P(70, 90)));
			s.Own(Art + "InnocentShard", at, s.T * 0.05f + i, 1f - s.P(75, 85), 6, i % 6);
		}
	}
}
