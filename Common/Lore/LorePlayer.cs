using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Lore;

/// <summary>The newest stage each neighbour has already commented on to this character.</summary>
public class LorePlayer : ModPlayer
{
	private readonly Dictionary<string, int> told = new();

	internal int Told(string who) => told.GetValueOrDefault(who, -1);

	internal void Tell(string who, int stage) => told[who] = stage;

	public override void SaveData(TagCompound tag) => tag["loreTold"] = told.Select(t => $"{t.Key}={t.Value}").ToList();

	public override void LoadData(TagCompound tag) {
		told.Clear();
		foreach (string entry in tag.GetList<string>("loreTold")) {
			string[] part = entry.Split('=');
			if (part.Length == 2 && int.TryParse(part[1], out int stage)) told[part[0]] = stage;
		}
	}
}
