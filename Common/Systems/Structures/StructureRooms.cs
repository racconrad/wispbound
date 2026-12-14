using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Structures;

/// <summary>Where the generated rooms are, so they can have their own creatures and rules.</summary>
public class StructureRooms : ModSystem
{
	private static readonly List<(RoomKind kind, Rectangle area)> rooms = [];

	public static IReadOnlyList<(RoomKind kind, Rectangle area)> All => rooms;

	public static bool InDungeon(RoomKind kind) => kind <= RoomKind.Treasury || kind >= RoomKind.JungleVault;

	public static void Add(RoomKind kind, Rectangle area) => rooms.Add((kind, area));

	/// <summary>The room holding a world position, in pixels.</summary>
	public static RoomKind? At(Vector2 position) {
		var tile = new Point((int)(position.X / 16f), (int)(position.Y / 16f));
		foreach ((RoomKind kind, Rectangle area) in rooms)
			if (area.Contains(tile))
				return kind;
		return null;
	}

	public override void ClearWorld() => rooms.Clear();

	public override void SaveWorldData(TagCompound tag) {
		if (rooms.Count > 0)
			tag["rooms"] = rooms.SelectMany(r => new[] { (int)r.kind, r.area.X, r.area.Y, r.area.Width, r.area.Height }).ToArray();
	}

	public override void LoadWorldData(TagCompound tag) {
		int[] data = tag.GetIntArray("rooms");
		for (int i = 0; i + 4 < data.Length; i += 5)
			rooms.Add(((RoomKind)data[i], new Rectangle(data[i + 1], data[i + 2], data[i + 3], data[i + 4])));
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)rooms.Count);
		foreach ((RoomKind kind, Rectangle area) in rooms) {
			writer.Write((byte)kind);
			writer.Write(area.X);
			writer.Write(area.Y);
			writer.Write(area.Width);
			writer.Write(area.Height);
		}
	}

	public override void NetReceive(BinaryReader reader) {
		rooms.Clear();
		for (int count = reader.ReadByte(); count > 0; count--)
			rooms.Add(((RoomKind)reader.ReadByte(), new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32())));
	}
}
