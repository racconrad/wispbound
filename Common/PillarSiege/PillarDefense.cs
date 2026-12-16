using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;
using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;
using Wispbound.Common.Config;

namespace Wispbound.Common.PillarSiege;

/// <summary>Each pillar defends itself in the manner of its element. Decided on the server.</summary>
public class PillarDefense : GlobalNPC
{
	private const int Rest = 300, Damage = 80;

	// Starts long enough for the arrival scene to play out.
	private int clock = 360;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		Array.Exists(Pillars.All, p => p.Npc == entity.type);

	public override void PostAI(NPC npc) {
		if (!WispboundWorldConfig.Now.PillarSiege || Main.netMode == NetmodeID.MultiplayerClient || --clock > 0) return;
		if (Someone(npc) is not { } target) return;
		clock = Rest;
		BossPatternNPC.Tell(npc, 45, BossTell.Kind.Call);
		switch (npc.type) {
			case NPCID.LunarTowerSolar: Fireballs(npc, target.Center); break;
			case NPCID.LunarTowerVortex: Implosions(npc, target.Center); break;
			case NPCID.LunarTowerNebula: Seekers(npc, target.Center); break;
			default: Shards(npc, target.Center); break;
		}
	}

	// Any of those fighting it, so one player does not take every volley.
	private static Player Someone(NPC npc) {
		List<Player> near = new();
		foreach (Player player in Main.ActivePlayers)
			if (!player.dead && !player.ghost && npc.Distance(player.Center) <= PillarRules.Reach) near.Add(player);
		return near.Count > 0 ? near[Main.rand.Next(near.Count)] : null;
	}

	// Far targets are shot at from closer in, along the way to the pillar, so the attack still arrives.
	private static Vector2 Muzzle(NPC npc, Vector2 to, float range) =>
		npc.Distance(to) <= range ? npc.Center : to + BossPatternNPC.Toward(to, npc.Center) * range;

	private static void Shot(NPC npc, int sprite, Vector2 at, Vector2 velocity, int delay, Flight flight) =>
		FoeShot.Spawn(npc, sprite, at, velocity, delay, flight, Damage);

	private static void Fireballs(NPC npc, Vector2 to) {
		Vector2 at = Muzzle(npc, to, 480f);
		for (int i = -1; i <= 1; i++)
			Shot(npc, ProjectileID.CultistBossFireBall, at, BossPatternNPC.Lob(at, to + new Vector2(i * 160f, 0f), 90f, 0.2f), 45, Flight.Ember);
	}

	private static void Implosions(NPC npc, Vector2 to) {
		float start = Main.rand.NextFloat(MathHelper.TwoPi);
		for (int i = 0; i < 4; i++) {
			Vector2 way = (start + i * MathHelper.PiOver2 + Main.rand.NextFloat(-0.3f, 0.3f)).ToRotationVector2();
			Shot(npc, ProjectileID.VortexAcid, to + way * Main.rand.NextFloat(110f, 200f), Vector2.Zero, 60, Flight.Pop);
		}
	}

	private static void Seekers(NPC npc, Vector2 to) {
		Vector2 at = Muzzle(npc, to, 480f);
		for (int i = -1; i <= 1; i++)
			Shot(npc, ProjectileID.NebulaSphere, at, BossPatternNPC.Toward(at, to).RotatedBy(i * 0.6f) * 4.5f, 45, Flight.Homing);
	}

	private static void Shards(NPC npc, Vector2 to) {
		Vector2 at = Muzzle(npc, to, 260f);
		for (int i = -2; i <= 2; i++)
			Shot(npc, ProjectileID.StardustSoldierLaser, at, BossPatternNPC.Toward(at, to).RotatedBy(i * 0.35f) * 10f, 45, Flight.Boomerang);
	}
}
