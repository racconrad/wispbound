using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Common.Systems.Sky;

internal static class IriySummonNet
{
    public static bool Request(Player player, int tileX = -1, int tileY = -1) {
        if (!IriyAltar.CanSummon(player)) return false;
        if (Main.netMode == NetmodeID.MultiplayerClient) {
            ModPacket packet = ModContent.GetInstance<Wispbound>().GetPacket();
            packet.Write((byte)ResonancePacket.IriySummon);
            packet.Write((short)tileX);
            packet.Write((short)tileY);
            packet.Send();
            return true;
        }
        return Summon(player, tileX, tileY);
    }

    public static void Read(BinaryReader reader, int sender) {
        if (reader.BaseStream.Length - reader.BaseStream.Position < 4) return;
        int x = reader.ReadInt16(), y = reader.ReadInt16();
        if (Main.netMode != NetmodeID.Server || (uint)sender >= Main.maxPlayers) return;
        Summon(Main.player[sender], x, y);
    }

    private static bool Summon(Player player, int x, int y) {
        if (!IriyAltar.CanSummon(player)) return false;
        return IriyAltar.TrySummon(player, player.Center + new Vector2(0f, -120f));
    }
}
