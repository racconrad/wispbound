using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Menace;

/// <summary>Very rarely a spiked slime hops among the ordinary ones.</summary>
public class RareSlimes : GlobalNPC
{
	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (!Main.dayTime || spawnInfo.PlayerInTown || spawnInfo.Invasion || !spawnInfo.Player.ZoneForest) return;
		pool[NPCID.SlimeSpiked] = 0.02f;
	}
}
