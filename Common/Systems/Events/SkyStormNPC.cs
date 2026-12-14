using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Events;

/// <summary>What the storm does to the sky's creatures: more of them, tougher, and no wyverns.</summary>
public class SkyStormNPC : GlobalNPC
{
	internal static bool InStorm(Vector2 position) =>
		EventSystem.Current == EventId.SkyStorm && position.Y / 16f <= Main.worldSurface * 0.35;

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!InStorm(player.Center))
			return;
		spawnRate = Math.Max(1, spawnRate / 2);
		maxSpawns = (int)(maxSpawns * 1.8f);
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (InStorm(spawnInfo.Player.Center) && !spawnInfo.PlayerSafe)
			pool[NPCID.Harpy] = 1f;
	}

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (npc.type == NPCID.WyvernHead && InStorm(npc.Center))
			npc.active = false;
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (InStorm(npc.Center))
			modifiers.SourceDamage *= 1.25f;
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (!npc.friendly && InStorm(npc.Center))
			modifiers.FinalDamage *= 0.8f;
	}
}
