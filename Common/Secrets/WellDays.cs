using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Secrets;

// Counts days and nights so each wisher gets one wish in each.
public class WellDays : ModSystem
{
	private static Dictionary<string, int> wished = new();
	private static int half;
	private static bool? day;

	// False if this wisher already had their wish since the sun last rose or set.
	internal static bool Take(string wisher) {
		if (wished.TryGetValue(wisher, out int last) && last == half) return false;
		wished[wisher] = half;
		return true;
	}

	public override void PostUpdateWorld() {
		if (day.HasValue && day != Main.dayTime) half++;
		day = Main.dayTime;
	}

	public override void ClearWorld() => (wished, half, day) = (new(), 0, null);

	public override void SaveWorldData(TagCompound tag) {
		tag["wellHalf"] = half;
		tag["wellNames"] = new List<string>(wished.Keys);
		tag["wellWhen"] = new List<int>(wished.Values);
	}

	public override void LoadWorldData(TagCompound tag) {
		half = tag.GetInt("wellHalf");
		var names = tag.GetList<string>("wellNames");
		var when = tag.GetList<int>("wellWhen");
		for (int i = 0; i < names.Count && i < when.Count; i++) wished[names[i]] = when[i];
	}
}
