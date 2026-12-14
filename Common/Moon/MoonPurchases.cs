using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Town;

namespace Wispbound.Common.Moon;

// What a character has taken from the priestess for good, and the rest of each bundle bought.
public class MoonPurchases : ModPlayer
{
	internal bool Seal, Lantern;

	// The server pays the tributes, so it must know whether anyone carries the lantern's gift.
	internal static bool LanternAround() {
		foreach (Player player in Main.ActivePlayers)
			if (player.GetModPlayer<MoonPurchases>().Lantern) return true;
		return false;
	}

	public override void PostBuyItem(NPC vendor, Item[] shopInventory, Item item) {
		if (vendor.type == ModContent.NPCType<MoonPriestess>() && MoonShop.Bundles.TryGetValue(item.type, out int count))
			item.stack += count - 1;
	}

	public override void SaveData(TagCompound tag) {
		if (Seal) tag["tideSeal"] = true;
		if (Lantern) tag["tributeLantern"] = true;
	}

	public override void LoadData(TagCompound tag) {
		Seal = tag.GetBool("tideSeal");
		Lantern = tag.GetBool("tributeLantern");
	}

	public override void CopyClientState(ModPlayer targetCopy) => ((MoonPurchases)targetCopy).Lantern = Lantern;

	public override void SendClientChanges(ModPlayer clientPlayer) {
		if (((MoonPurchases)clientPlayer).Lantern != Lantern) Send();
	}

	public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
		if (Main.netMode == NetmodeID.MultiplayerClient) Send();
	}

	private void Send() {
		ModPacket packet = Mod.GetPacket();
		packet.Write((byte)ResonancePacket.MoonPurchases);
		packet.Write(Lantern);
		packet.Send();
	}

	internal static void Read(BinaryReader reader, int whoAmI) =>
		Main.player[whoAmI].GetModPlayer<MoonPurchases>().Lantern = reader.ReadBoolean();
}
