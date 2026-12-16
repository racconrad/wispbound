using System;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.PillarSiege;

/// <summary>The pillar armies hit harder and come in greater numbers.</summary>
public class PillarSoldierNPC : GlobalNPC
{
	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!WispboundWorldConfig.Now.PillarSiege || !(player.ZoneTowerSolar || player.ZoneTowerVortex || player.ZoneTowerNebula || player.ZoneTowerStardust)) return;
		spawnRate = Math.Max(1, (int)(spawnRate / PillarRules.Spawns));
		maxSpawns = (int)Math.Round(maxSpawns * PillarRules.Spawns);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (WispboundWorldConfig.Now.PillarSiege && PillarRules.IsSoldier(npc.type)) modifiers.SourceDamage *= PillarRules.Damage;
	}
}
