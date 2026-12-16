using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Cutscenes;
using Wispbound.Common.Vanilla.Bosses;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Common.Config;

namespace Wispbound.Common.PillarSiege;

/// <summary>Each pillar defends itself in the manner of its element. Decided on the server.</summary>
public class PillarDefense : GlobalNPC
{
	private const int Rest = 300, Damage = 80, Notice = 45;
	private const float Ring = 130f;

	// Starts long enough for the arrival scene to play out.
	private int clock = 360;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		Array.Exists(Pillars.All, p => p.Npc == entity.type);

	public override void PostAI(NPC npc) {
		if (!WispboundWorldConfig.Now.PillarSiege || Main.netMode == NetmodeID.MultiplayerClient || --clock > 0) return;
		if (Someone(npc) is not { } target) return;
		clock = Rest;
		Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero, ModContent.ProjectileType<PillarCharge>(),
			0, 0f, Main.myPlayer, npc.whoAmI, Notice);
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

	// Every shot waits on the ring around the pillar's core, on the side facing its prey.
	private static Vector2 Muzzle(NPC npc, Vector2 to, int place) =>
		npc.Center + BossPatternNPC.Toward(npc.Center, to).RotatedBy(place * 0.55f) * Ring;

	// Fast enough to still arrive from the far rim of the zone.
	private static Vector2 Speed(Vector2 from, Vector2 to) =>
		BossPatternNPC.Toward(from, to) * MathHelper.Clamp(from.Distance(to) / 110f, 7f, 22f);

	private static void Shot(NPC npc, int sprite, Vector2 at, Vector2 velocity, Flight flight) =>
		FoeShot.Spawn(npc, sprite, at, velocity, Notice, flight, Damage);

	private static void Fireballs(NPC npc, Vector2 to) {
		for (int i = -1; i <= 1; i++) {
			Vector2 from = Muzzle(npc, to, i), aim = to + new Vector2(i * 160f, 0f);
			float ticks = MathHelper.Clamp(from.Distance(aim) / 16f, 60f, 130f);
			Shot(npc, ProjectileID.CultistBossFireBall, from, BossPatternNPC.Lob(from, aim, ticks, 0.2f), Flight.Ember);
		}
	}

	// Four bolts from around the core that close on the same spot.
	private static void Implosions(NPC npc, Vector2 to) {
		for (int i = 0; i < 4; i++) {
			Vector2 from = Muzzle(npc, to, i * 2 - 3);
			Shot(npc, ProjectileID.VortexAcid, from, Speed(from, to), Flight.Straight);
		}
	}

	private static void Seekers(NPC npc, Vector2 to) {
		for (int i = -1; i <= 1; i++) {
			Vector2 from = Muzzle(npc, to, i);
			// Homing shots settle at a crawl, so from afar they fly straight.
			bool near = from.Distance(to) < 900f;
			Vector2 aim = to + new Vector2(0f, i * 130f);
			Shot(npc, ProjectileID.NebulaSphere, from, near ? BossPatternNPC.Toward(from, aim) * 6f : Speed(from, aim), near ? Flight.Homing : Flight.Straight);
		}
	}

	private static void Shards(NPC npc, Vector2 to) {
		for (int i = -2; i <= 2; i++) {
			Vector2 from = Muzzle(npc, to, i);
			bool near = from.Distance(to) < 330f;
			Vector2 aim = to + new Vector2(i * 90f, 0f);
			Shot(npc, ProjectileID.StardustSoldierLaser, from, near ? BossPatternNPC.Toward(from, aim) * 10f : Speed(from, aim), near ? Flight.Boomerang : Flight.Straight);
		}
	}
}
