using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems.Mire;

/// <summary>Where the swamp arena is and how big, kept with the world and sent to clients.</summary>
public class MireWorld : ModSystem
{
	public static Point Centre { get; set; }

	public static int Radius { get; set; } = MireShape.MinRadius;

	public static bool Exists => Centre != Point.Zero;

	public static bool Inside(Vector2 world) {
		if (!Exists) return false;
		float dx = world.X / 16f - Centre.X, dy = world.Y / 16f - Centre.Y, reach = MireShape.Reach(Radius);
		return dx * dx + dy * dy < reach * reach;
	}

	public override void ClearWorld() {
		Centre = Point.Zero;
		Radius = MireShape.MinRadius;
	}

	public override void SaveWorldData(TagCompound tag) {
		if (!Exists) return;
		tag["mire"] = new Vector2(Centre.X, Centre.Y);
		tag["mireRadius"] = Radius;
	}

	// Swamps saved before the dome have no radius and keep the smallest.
	public override void LoadWorldData(TagCompound tag) {
		if (!tag.ContainsKey("mire")) return;
		Vector2 at = tag.Get<Vector2>("mire");
		Centre = new Point((int)at.X, (int)at.Y);
		Radius = tag.ContainsKey("mireRadius") ? tag.GetInt("mireRadius") : MireShape.MinRadius;
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write(Centre.X);
		writer.Write(Centre.Y);
		writer.Write(Radius);
	}

	public override void NetReceive(BinaryReader reader) {
		Centre = new Point(reader.ReadInt32(), reader.ReadInt32());
		Radius = reader.ReadInt32();
	}
}
