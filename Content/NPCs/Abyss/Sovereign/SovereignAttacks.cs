using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Abyss;

namespace Wispbound.Content.NPCs.Abyss;

// What each move launches. Only the server (or a single-player game) spawns projectiles.
internal static class SovereignAttacks
{
	// Classic damage by dance stage: the later the stage, the harder a hit, up to the tier cap of 40.
	private static readonly int[] StageDamage = [22, 25, 28];

	private static void Spawn<T>(NPC owner, Vector2 position, Vector2 velocity, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f)
		where T : ModProjectile {
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;
		Projectile.NewProjectile(owner.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<T>(),
			StageDamage[Math.Clamp((int)owner.ai[3], 0, StageDamage.Length - 1)], 0f, Main.myPlayer, ai0, ai1, ai2);
	}

	// The floor around a landed blow stays safe, so a melee player can stand next to the fallen piece and hit it.
	private const float SafeReach = 190f, Gap = 140f;

	public static void Fissures(NPC owner, Vector2 floorPosition, int count) {
		for (int i = 0; i < count; i++)
			for (int side = -1; side <= 1; side += 2)
				Fissure(owner, floorPosition + new Vector2(side * (SafeReach + i * Gap), 0f), 36 + i * 12);
	}

	// Three cracks around where the player stands now: they have `delay` ticks to step between them.
	public static void Hunt(NPC owner, Vector2 target, int delay) {
		for (int i = -1; i <= 1; i++)
			Fissure(owner, new Vector2(target.X + i * Gap, target.Y), delay);
	}

	// One crack on the floor below the point, which erupts after `delay` ticks. Nothing over a pit.
	public static void Fissure(NPC owner, Vector2 near, int delay) {
		float floor = SovereignWorld.FloorY(near - new Vector2(0f, 80f));
		if (floor - near.Y < 320f)
			Spawn<SovereignFissure>(owner, new Vector2(near.X, floor - SovereignFissure.Height * 0.5f), Vector2.Zero, delay);
	}

	// Rubble shaken loose from the ceiling above the strike point.
	public static void Rubble(NPC owner, Vector2 center, int count) {
		for (int i = 0; i < count; i++) {
			float x = center.X + Main.rand.NextFloat(-380f, 380f);
			float ceiling = SovereignWorld.CeilingY(new Vector2(x, center.Y - 100f));
			float y = Math.Min(ceiling + 24f, center.Y - 220f);
			Spawn<SovereignRock>(owner, new Vector2(x, y), Vector2.Zero, Main.rand.Next(0, 46));
		}
	}

	public static void Fan(NPC owner, Vector2 from, Vector2 toward, int count, float spread, float speed, float curve = 0f) {
		float baseAngle = (toward - from).ToRotation();
		for (int i = 0; i < count; i++) {
			float t = count == 1 ? 0f : i / (count - 1f) - 0.5f;
			Vector2 velocity = (baseAngle + t * 2f * spread).ToRotationVector2() * speed;
			Spawn<SovereignShard>(owner, from, velocity, curve * (i % 2 == 0 ? 1f : -1f));
		}
	}

	// Crescents of the sword's magic, fanned around the line toward a target.
	public static void Slashes(NPC owner, Vector2 from, Vector2 toward, int count, float spread, float speed, float size = 1f, float curve = 0f) {
		float baseAngle = (toward - from).ToRotation();
		for (int i = 0; i < count; i++) {
			float t = count == 1 ? 0f : i / (count - 1f) - 0.5f;
			Spawn<SovereignSlash>(owner, from, (baseAngle + t * 2f * spread).ToRotationVector2() * speed, size, curve * (i % 2 == 0 ? 1f : -1f));
		}
	}

	// Ghosts that drift out of a pauldron and swoop one after another.
	public static void Specters(NPC owner, Vector2 from, int count, int drift) {
		for (int i = 0; i < count; i++)
			Spawn<SovereignSpecter>(owner, from + Main.rand.NextVector2Circular(20f, 20f), Vector2.Zero, drift + i * 18);
	}

	// source is the piece that fires it (helmet or gauntlet): the ray stays attached to it as it moves.
	public static void Beam(NPC owner, NPC source, Vector2 from, float angle, float sweep) =>
		Spawn<SovereignBeam>(owner, from, Vector2.Zero, angle, sweep, source.whoAmI + 1);
}
