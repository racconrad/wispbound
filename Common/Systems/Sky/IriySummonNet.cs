using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Net;

namespace Wispbound.Common.Systems.Sky;

internal static class IriySummonNet
{
    public static bool Request(Player player) {
        if (!IriyAltar.CanSummon(player)) return false;
        if (Main.netMode == NetmodeID.MultiplayerClient) {
            ModPacket packet = Packets.Begin(PacketType.IriySummon);
            packet.Send();
            return true;
        }
        return Summon(player);
    }

    public static void Read(int sender) {
        if (Main.netMode != NetmodeID.Server || (uint)sender >= Main.maxPlayers) return;
        Summon(Main.player[sender]);
    }

    private static bool Summon(Player player) {
        if (!IriyAltar.CanSummon(player)) return false;
        return IriyAltar.TrySummon(player, player.Center + new Vector2(0f, -120f));
    }
}
