using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Mire;

/// <summary>Where the swamp arena is, kept with the world and sent to clients.</summary>
public class MireWorld : ModSystem
{
	public static Point Centre { get; set; }

	public static bool Exists => Centre != Point.Zero;

	public static bool Inside(Vector2 world) {
		if (!Exists) return false;
		float dx = (world.X / 16f - Centre.X) / MireShape.Rx, dy = (world.Y / 16f - Centre.Y) / (MireShape.Ry + 8);
		return dx * dx + dy * dy < 1f;
	}

	public override void ClearWorld() => Centre = Point.Zero;

	public override void SaveWorldData(TagCompound tag) {
		if (Exists) tag["mire"] = new Vector2(Centre.X, Centre.Y);
	}

	public override void LoadWorldData(TagCompound tag) {
		if (tag.ContainsKey("mire")) {
			Vector2 at = tag.Get<Vector2>("mire");
			Centre = new Point((int)at.X, (int)at.Y);
		}
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write(Centre.X);
		writer.Write(Centre.Y);
	}

	public override void NetReceive(BinaryReader reader) => Centre = new Point(reader.ReadInt32(), reader.ReadInt32());
}
