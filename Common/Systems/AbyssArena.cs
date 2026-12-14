using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems;

// Where the Hollow Deep arena was dug. The biome is this rectangle, since it has no tiles of its own.
public class AbyssArena : ModSystem
{
	public static Rectangle Bounds;

	public static bool Contains(Player player) => Bounds.Width > 0 && Bounds.Contains(player.Center.ToTileCoordinates());

	public override void ClearWorld() => Bounds = Rectangle.Empty;

	public override void SaveWorldData(TagCompound tag) {
		if (Bounds.Width == 0) return;
		tag["abyssX"] = Bounds.X;
		tag["abyssY"] = Bounds.Y;
		tag["abyssW"] = Bounds.Width;
		tag["abyssH"] = Bounds.Height;
	}

	public override void LoadWorldData(TagCompound tag) =>
		Bounds = tag.ContainsKey("abyssW") ? new Rectangle(tag.GetInt("abyssX"), tag.GetInt("abyssY"), tag.GetInt("abyssW"), tag.GetInt("abyssH")) : Rectangle.Empty;

	public override void NetSend(BinaryWriter writer) {
		writer.Write(Bounds.X);
		writer.Write(Bounds.Y);
		writer.Write(Bounds.Width);
		writer.Write(Bounds.Height);
	}

	public override void NetReceive(BinaryReader reader) => Bounds = new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
}
