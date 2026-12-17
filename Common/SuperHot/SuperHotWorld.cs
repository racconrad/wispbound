using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.SuperHot;

// The joke seed where time moves only when you do.
public class SuperHotWorld : ModSystem
{
	public static bool Seeded { get; private set; }

	// One player's stillness cannot stop everybody else's game.
	public static bool On => Seeded && Main.netMode == NetmodeID.SinglePlayer;

	public override void ClearWorld() => Seeded = false;

	public override void PreWorldGen() => Seeded = SuperHotRules.IsSeed(Main.ActiveWorldFileData.SeedText);

	public override void SaveWorldData(TagCompound tag) {
		if (Seeded) tag["superhot"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => Seeded = tag.GetBool("superhot");

	public override void NetSend(BinaryWriter writer) => writer.Write(Seeded);

	public override void NetReceive(BinaryReader reader) => Seeded = reader.ReadBoolean();
}
