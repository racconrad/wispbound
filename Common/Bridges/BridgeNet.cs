using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;

namespace Wispbound.Common.Bridges;

// A client asks, the server checks and builds, then tells every client to play the effects.
public static class BridgeNet
{
	public static void Confirm(bool rope, Point a, Point b) {
		if (Main.netMode == NetmodeID.SinglePlayer) BridgeBuilder.Start(rope, a, b);
		else Write(rope, a, b).Send();
	}

	private static ModPacket Write(bool rope, Point a, Point b) {
		ModPacket packet = Packets.Begin(PacketType.Bridge);
		packet.Write(rope);
		packet.Write((short)a.X);
		packet.Write((short)a.Y);
		packet.Write((short)b.X);
		packet.Write((short)b.Y);
		return packet;
	}

	public static void Read(BinaryReader reader, int whoAmI) {
		bool rope = reader.ReadBoolean();
		Point a = new(reader.ReadInt16(), reader.ReadInt16()), b = new(reader.ReadInt16(), reader.ReadInt16());
		if (Main.netMode != NetmodeID.Server) {
			BridgeBuilder.Start(rope, a, b);
			return;
		}
		Player player = Main.player[whoAmI];
		Item held = player.HeldItem;
		if (!player.active || player.dead || held.type != BridgePlan.ItemOf(rope) || held.stack < 1) return;
		if (!WorldGen.InWorld(a.X, a.Y, 10) || !WorldGen.InWorld(b.X, b.Y, 10)) return;
		if (BridgePlan.Check(player, a, b, BridgePlan.Path(a, b, rope)) != BridgeFault.None) return;
		held.stack--;
		if (held.stack <= 0) held.TurnToAir();
		NetMessage.SendData(MessageID.SyncEquipment, -1, -1, null, whoAmI, player.selectedItem, held.prefix);
		BridgeBuilder.Start(rope, a, b);
		Write(rope, a, b).Send();
	}
}
