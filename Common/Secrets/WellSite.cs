using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Secrets;

/// <summary>Where the wells were built, so only their own water grants wishes. Worlds made before this keep any narrow shaft.</summary>
public class WellSite : ModSystem
{
	// Null when the world has no record: it predates the list, or the secrets were off.
	private static List<Rectangle> sites;

	internal static void Begin() => sites = new();

	internal static void Add(Rectangle area) => sites?.Add(area);

	internal static bool Contains(Point tile) => sites == null || sites.Exists(site => site.Contains(tile));

	internal static bool Find(Point tile, out Rectangle site) {
		site = sites?.Find(s => s.Contains(tile)) ?? default;
		return site.Width > 0;
	}

	// Clients never load the world file, so a joining one is told where the wells are.
	internal static IReadOnlyList<Rectangle> All => sites ?? [];

	public override void NetSend(BinaryWriter writer) {
		writer.Write(sites?.Count ?? -1);
		foreach (Rectangle site in All) {
			writer.Write(site.X);
			writer.Write(site.Y);
			writer.Write(site.Width);
			writer.Write(site.Height);
		}
	}

	public override void NetReceive(BinaryReader reader) {
		int count = reader.ReadInt32();
		sites = count < 0 ? null : new();
		for (int i = 0; i < count; i++) sites.Add(new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()));
	}

	public override void ClearWorld() => sites = null;

	public override void SaveWorldData(TagCompound tag) {
		if (sites == null) return;
		var flat = new List<int>();
		foreach (Rectangle site in sites) flat.AddRange([site.X, site.Y, site.Width, site.Height]);
		tag["wellSites"] = flat;
	}

	public override void LoadWorldData(TagCompound tag) {
		if (!tag.ContainsKey("wellSites")) return;
		var flat = tag.GetList<int>("wellSites");
		sites = new();
		for (int i = 0; i + 3 < flat.Count; i += 4) sites.Add(new Rectangle(flat[i], flat[i + 1], flat[i + 2], flat[i + 3]));
	}
}
