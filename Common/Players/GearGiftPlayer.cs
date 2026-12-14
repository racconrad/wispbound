using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.Resonance;

namespace Wispbound.Common.Players;

// The Guide hands out the first gear slot once he is shown fallen stars; every other slot opens with a boss.
public class GearGiftPlayer : ModPlayer
{
	public const int StarsNeeded = 3;

	public bool received;
	private bool sent;

	public static bool Has(Player player) => player.GetModPlayer<GearGiftPlayer>().received;

	public override void SaveData(TagCompound tag) {
		if (received) tag["gearGift"] = true;
	}

	public override void LoadData(TagCompound tag) => received = tag.GetBool("gearGift");

	// The other clients and the server must know too, or the slot reads as locked on their copy of this player.
	public override void SyncPlayer(int toWho, int fromWho, bool newPlayer) {
		ModPacket packet = Mod.GetPacket();
		packet.Write((byte)ResonancePacket.GearGift);
		packet.Write((byte)Player.whoAmI);
		packet.Write(received);
		packet.Send(toWho, fromWho);
	}

	public override void CopyClientState(ModPlayer targetCopy) => ((GearGiftPlayer)targetCopy).sent = received;

	public override void SendClientChanges(ModPlayer clientPlayer) {
		if (received != ((GearGiftPlayer)clientPlayer).sent) SyncPlayer(-1, Main.myPlayer, false);
	}

	// The server trusts only who sent it, then tells the others; a client takes the index it is given.
	public static void Read(BinaryReader reader, int sender) {
		int index = reader.ReadByte();
		bool value = reader.ReadBoolean();
		if (Main.netMode == NetmodeID.Server) index = sender;
		if ((uint)index >= Main.maxPlayers) return;
		Main.player[index].GetModPlayer<GearGiftPlayer>().received = value;
		if (Main.netMode == NetmodeID.Server) Main.player[index].GetModPlayer<GearGiftPlayer>().SyncPlayer(-1, sender, false);
	}
}
