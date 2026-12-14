using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Town;

/// <summary>The little show around a townsperson, in the game's own dust.</summary>
internal static class TownFlourish
{
	public static void Play(NPC npc, Neighbour who, int tick) {
		if (tick % (who.Move == Flourish.Toss ? 12 : 5) != 0) return;
		Vector2 hand = npc.Center + new Vector2(npc.direction * 12f, -2f);
		(Vector2 at, Vector2 velocity, bool floats) = who.Move switch {
			Flourish.Rise => (npc.Bottom + new Vector2(Main.rand.NextFloat(-14f, 14f), -6f), new Vector2(0f, -1.1f), true),
			Flourish.Burst => (hand, Main.rand.NextVector2Circular(2f, 2f), true),
			Flourish.Fall => (npc.Top + new Vector2(Main.rand.NextFloat(-30f, 30f), -28f), new Vector2(0f, 0.8f), true),
			Flourish.Orbit => (npc.Center + (tick * 0.12f).ToRotationVector2() * new Vector2(22f, 14f), Vector2.Zero, true),
			Flourish.Puff => (npc.Top + new Vector2(npc.direction * 8f, 8f), new Vector2(npc.direction * 0.3f, -0.7f), true),
			_ => (hand, new Vector2(npc.direction * Main.rand.NextFloat(0.6f, 1.4f), -3f), false),
		};
		Dust spark = Dust.NewDustPerfect(at, who.Dust, velocity, 0, default, 1.1f);
		spark.noGravity = floats;
	}
}
