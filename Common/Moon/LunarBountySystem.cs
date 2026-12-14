using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Moon;

// Per world: how often each boss has paid, and which bosses are currently in their lunar version.
public class LunarBountySystem : ModSystem
{
	internal static readonly Dictionary<string, int> Kills = new();
	internal static readonly HashSet<string> Lunar = new();

	public override void ClearWorld() {
		Kills.Clear();
		Lunar.Clear();
	}

	public override void SaveWorldData(TagCompound tag) {
		if (Kills.Count == 0) return;
		tag["bountyBosses"] = Kills.Keys.ToList();
		tag["bountyKills"] = Kills.Values.ToList();
	}

	public override void LoadWorldData(TagCompound tag) {
		IList<string> bosses = tag.GetList<string>("bountyBosses");
		IList<int> kills = tag.GetList<int>("bountyKills");
		for (int i = 0; i < bosses.Count && i < kills.Count; i++) Kills[bosses[i]] = kills[i];
	}
}
