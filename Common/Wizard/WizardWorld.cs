using System;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Wizard;

// A joke seed after The Binding of Isaac: every shot leaves crooked and everyone wears the hat.
public class WizardWorld : ModSystem
{
	public static bool On { get; private set; }

	public override void ClearWorld() => On = false;

	internal static bool IsSeed(string text) => string.Equals(text?.Trim(), "IaMWizard", StringComparison.OrdinalIgnoreCase);

	public override void PreWorldGen() => On = IsSeed(Main.ActiveWorldFileData.SeedText);

	public override void SaveWorldData(TagCompound tag) {
		if (On) tag["wizard"] = true;
	}

	public override void LoadWorldData(TagCompound tag) => On = tag.GetBool("wizard");

	public override void NetSend(BinaryWriter writer) => writer.Write(On);

	public override void NetReceive(BinaryReader reader) => On = reader.ReadBoolean();
}
