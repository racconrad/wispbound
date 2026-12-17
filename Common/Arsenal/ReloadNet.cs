using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;

namespace Wispbound.Common.Arsenal;

// So others see the weapon: reload length (zero when it ends or is cancelled), how far a bow is drawn, how hot the weapon is.
internal static class ReloadNet
{
	// Draw and heat travel in this many steps.
	public const int Steps = 10;

	public static void Send(int reload, int draw, int heat, bool overheated) {
		if (Main.netMode != NetmodeID.MultiplayerClient) return;
		Write(Packets.Begin(PacketType.Reload), Main.myPlayer, reload, draw, heat, overheated).Send();
	}

	private static ModPacket Write(ModPacket packet, int player, int reload, int draw, int heat, bool overheated) {
		packet.Write((byte)player);
		packet.Write((byte)reload);
		packet.Write((byte)draw);
		packet.Write((byte)heat);
		packet.Write(overheated);
		return packet;
	}

	public static void Read(BinaryReader reader, int whoAmI) {
		int player = reader.ReadByte(), reload = reader.ReadByte(), draw = reader.ReadByte(), heat = reader.ReadByte();
		bool overheated = reader.ReadBoolean();
		if (Main.netMode != NetmodeID.Server) {
			if (player < Main.maxPlayers && player != Main.myPlayer)
				Main.player[player].GetModPlayer<ArsenalPlayer>().Remote(reload, draw, heat, overheated);
			return;
		}
		// The sender is whoever the packet came from, never whoever it says it is.
		Write(Packets.Begin(PacketType.Reload), whoAmI, reload, draw, heat, overheated).Send(-1, whoAmI);
	}
}
