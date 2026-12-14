using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents;

// Invaders grow tougher each round; nobody new arrives during a breather.
public class InvasionNPC : GlobalNPC
{
	private static bool Invader(NPC npc) => InvasionRounds.Ours && InvasionRounds.Round > 0
		&& NPC.GetNPCInvasionGroup(npc.type) == Main.invasionType;

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (Invader(npc)) modifiers.FinalDamage /= 1.25f + 0.15f * (InvasionRounds.Round - 1);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (Invader(npc)) modifiers.SourceDamage *= 1.2f + 0.1f * (InvasionRounds.Round - 1);
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!InvasionRounds.Ours || InvasionRounds.Rest > 0 || !player.ZoneOverworldHeight) return;
		spawnRate = (int)(spawnRate * 0.75f);
		maxSpawns = (int)(maxSpawns * 1.3f);
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (InvasionRounds.Ours && InvasionRounds.Rest > 0 && spawnInfo.Invasion) pool.Clear();
	}
}
