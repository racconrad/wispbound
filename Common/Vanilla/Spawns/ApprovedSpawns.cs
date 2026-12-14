using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Wispbound.Common.Vanilla.Spawns;

// Only creatures with their final sprite appear; the rest stay in the mod, idle, until their art is redone.
public class ApprovedSpawns : GlobalNPC
{
	private static readonly HashSet<string> Final = new() {
		"Knocker", "VeilWanderer", "PrismBat", "Shardback", "Alkonost", "Sirin", "ElderWisp", "HollowSovereign",
		"CloudFae", "FireflyFae", "FoamFae", "FrostFae", "Kodama", "MirageFae", "PrismFae", "QuartzFae", "SporeFae",
		"BloodFae", "EmberFae", "MisfortuneFae", "ShroudFae", "PetrifiedMaiden", "MarbleSerpentHead",
	};

	// Whole folders whose art is final.
	private static readonly string[] FinalFolders = { ".Guardians", ".Bosses", ".Town" };

	private bool Hidden(ModNPC npc) => npc != null && npc.Mod == Mod && !Final.Contains(npc.Name)
		&& !FinalFolders.Any(folder => (npc.GetType().Namespace ?? "").EndsWith(folder));

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		List<int> pending = new();
		foreach (int type in pool.Keys)
			if (type > 0 && Hidden(NPCLoader.GetNPC(type))) pending.Add(type);
		foreach (int type in pending) pool.Remove(type);
	}

	// World events place their creatures directly, past the spawn pool.
	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (source is EntitySource_WorldEvent && Hidden(npc.ModNPC)) npc.active = false;
	}
}
