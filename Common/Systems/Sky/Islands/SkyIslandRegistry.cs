using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Sky.Islands;

// Where the islands are, so their ambience knows where to live.
public class SkyIslandRegistry : ModSystem
{
	private static readonly List<(Point At, IslandTheme Theme)> islands = new();

	internal static IReadOnlyList<(Point At, IslandTheme Theme)> Islands => islands;

	internal static void Add(Point at, IslandTheme theme) => islands.Add((at, theme));

	public override void ClearWorld() => islands.Clear();

	public override void SaveWorldData(TagCompound tag) {
		if (islands.Count > 0)
			tag["islands"] = islands.Select(island => new Vector3(island.At.X, island.At.Y, (byte)island.Theme)).ToList();
	}

	public override void LoadWorldData(TagCompound tag) {
		islands.Clear();
		foreach (Vector3 saved in tag.GetList<Vector3>("islands"))
			Add(new Point((int)saved.X, (int)saved.Y), (IslandTheme)(byte)saved.Z);
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)islands.Count);
		foreach ((Point at, IslandTheme theme) in islands) {
			writer.Write((short)at.X);
			writer.Write((short)at.Y);
			writer.Write((byte)theme);
		}
	}

	public override void NetReceive(BinaryReader reader) {
		islands.Clear();
		for (int i = reader.ReadByte(); i > 0; i--)
			Add(new Point(reader.ReadInt16(), reader.ReadInt16()), (IslandTheme)reader.ReadByte());
	}
}
