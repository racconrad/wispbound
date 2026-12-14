using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.NPCs.Bosses;

// Attack shapes shared by the mod's bosses. Every shot warns before it can hurt.
internal static class Shapes
{
	public static void Fan(NPC npc, int style, Vector2 aim, int count, float spread, float speed, int delay) {
		Vector2 forward = (aim - npc.Center).SafeNormalize(Vector2.UnitY);
		for (int i = 0; i < count; i++) {
			Vector2 dir = forward.RotatedBy((i - (count - 1) * 0.5f) * spread);
			BossPatternNPC.Dart(npc, style, npc.Center + dir * 50f, dir * speed, delay, Damage(npc));
		}
	}

	// A ring around a point with an opening; inward rings close on it, outward ones leave it.
	public static void Ring(NPC npc, int style, Vector2 center, int count, float radius, float speed, int delay, bool inward) {
		int gap = Main.rand.Next(count);
		for (int i = 0; i < count; i++) {
			if ((i - gap + count) % count < 3) continue;
			Vector2 dir = (i * MathHelper.TwoPi / count).ToRotationVector2();
			BossPatternNPC.Dart(npc, style, center + dir * radius, dir * (inward ? -speed : speed), delay, Damage(npc));
		}
	}

	public static void Spiral(NPC npc, int style, int arms, int shots, float speed) {
		float start = Main.rand.NextFloat(MathHelper.TwoPi);
		for (int i = 0; i < arms * shots; i++) {
			Vector2 dir = (start + i % arms * MathHelper.TwoPi / arms + i / arms * 0.3f).ToRotationVector2();
			BossPatternNPC.Dart(npc, style, npc.Center + dir * 60f, dir * speed, 30 + i / arms * 7, Damage(npc));
		}
	}

	// Lines along one axis around a point, lit one after another. from points at the side they start on.
	public static void Curtain(NPC npc, int style, Vector2 center, Vector2 from, int count, float spacing, int delay, int stagger) {
		Vector2 across = new(-from.Y, from.X);
		for (int i = 0; i < count; i++) {
			Vector2 through = center + across * ((i - (count - 1) * 0.5f) * spacing);
			BossPatternNPC.Across(npc, style, through, -from, delay + i * stagger, Damage(npc));
		}
	}

	// Lines through a point, evenly turned.
	public static void Star(NPC npc, int style, Vector2 center, int arms, float turn, int delay) {
		for (int i = 0; i < arms; i++) {
			Vector2 dir = (turn + i * MathHelper.Pi / arms).ToRotationVector2();
			BossPatternNPC.Across(npc, style, center, dir, delay, Damage(npc));
		}
	}

	// A ray out of the boss itself ends at the first wall; curtains and stars are area attacks and cross terrain.
	public static void Beam(NPC npc, int style, Vector2 target, int delay) {
		Vector2 dir = (target - npc.Center).SafeNormalize(Vector2.UnitY);
		BossPatternNPC.Line(npc, style, npc.Center, dir, SovereignWorld.RayLength(npc.Center, dir.ToRotation(), 3000f), delay, Damage(npc));
	}

	private static int Damage(NPC npc) => npc.ModNPC is WispBoss boss ? boss.ShotDamage : 20;
}
