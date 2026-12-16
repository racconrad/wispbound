using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;

namespace Wispbound.Common.Arsenal;

// So others see the reload: only its length travels, zero when it ends.
internal static class ReloadNet
{
	public static void Send(int ticks) {
		if (Main.netMode != NetmodeID.MultiplayerClient) return;
		ModPacket packet = Packets.Begin(PacketType.Reload);
		packet.Write((byte)Main.myPlayer);
		packet.Write((byte)ticks);
		packet.Send();
	}

	public static void Read(BinaryReader reader, int whoAmI) {
		int player = reader.ReadByte(), ticks = reader.ReadByte();
		if (Main.netMode != NetmodeID.Server) {
			Main.player[player].GetModPlayer<ArsenalPlayer>().OtherReloads(ticks);
			return;
		}
		ModPacket packet = Packets.Begin(PacketType.Reload);
		packet.Write((byte)whoAmI);
		packet.Write((byte)ticks);
		packet.Send(-1, whoAmI);
	}
}
