using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Sky;
using Wispbound.Content.NPCs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Common.Systems.Sky;

public static class IriyAltar
{
    public static bool AreBossesActive() => NPC.AnyNPCs(ModContent.NPCType<Alkonost>()) || NPC.AnyNPCs(ModContent.NPCType<Sirin>());

    // An egg still climbing counts as the fight, so a second one cannot be thrown after it.
    private static bool Hatching() {
        foreach (Projectile projectile in Main.ActiveProjectiles)
            if (projectile.type == ModContent.ProjectileType<IriyEggRite>()) return true;
        return false;
    }

    public static bool CanSummon(Player player) => player != null && IriyScore.CanSummon(Main.hardMode,
        player.active && !player.dead, AreBossesActive() || Hatching(),
        player.ZoneOverworldHeight || player.ZoneSkyHeight || IriySystem.IsNearTemple(player.Center, 36),
        player.HasItem(ModContent.ItemType<ChoralFeather>()));

    public static bool TrySummon(Player player, Vector2 origin) {
        if (!CanSummon(player)) return false;
        if (Main.netMode == NetmodeID.MultiplayerClient) return false;
        if (Vector2.DistanceSquared(player.Center, origin) > 200f * 200f) return false;
        int slot = Array.FindIndex(player.inventory, item => item.type == ModContent.ItemType<ChoralFeather>() && item.stack > 0);
        if (slot < 0) return false;
        int egg = Projectile.NewProjectile(new EntitySource_BossSpawn(player), origin, Vector2.Zero,
            ModContent.ProjectileType<IriyEggRite>(), 0, 0f, Main.myPlayer, player.whoAmI);
        if (egg >= Main.maxProjectiles) return false;
        player.inventory[slot].stack--;
        if (player.inventory[slot].stack <= 0) player.inventory[slot].TurnToAir();
        if (Main.netMode == NetmodeID.Server)
            NetMessage.SendData(MessageID.SyncEquipment, number: player.whoAmI, number2: slot);
        return true;
    }

    // The egg has broken at `point`: both sisters come down from above it. If they cannot, the egg is given back.
    public static void Arrive(Player player, Vector2 point) {
        if (!player.active || player.dead || AreBossesActive() || !Descend(player, point))
            Item.NewItem(new EntitySource_Misc("IriyEgg"), player.getRect(), ModContent.ItemType<ChoralFeather>());
    }

    private static bool Descend(Player player, Vector2 point) {
        IriyEncounter.Begin(player.Center);
        int a = -1, b = -1;
        IriyEncounter.Spawning = true;
        try {
            var source = new EntitySource_BossSpawn(player);
            Vector2 left = Clamp(point + new Vector2(-220f, -250f));
            Vector2 right = Clamp(point + new Vector2(220f, -250f));
            a = NPC.NewNPC(source, (int)left.X, (int)left.Y, ModContent.NPCType<Alkonost>());
            b = NPC.NewNPC(source, (int)right.X, (int)right.Y, ModContent.NPCType<Sirin>());
        }
        finally { IriyEncounter.Spawning = false; }
        if ((uint)a >= Main.maxNPCs || (uint)b >= Main.maxNPCs) {
            if ((uint)a < Main.maxNPCs) Main.npc[a].active = false;
            if ((uint)b < Main.maxNPCs) Main.npc[b].active = false;
            return false;
        }
        foreach (int index in new[] { a, b }) {
            NPC npc = Main.npc[index];
            npc.target = player.whoAmI;
            npc.ai[2] = -IriyScore.OpeningTicks;
            npc.dontTakeDamage = true;
            npc.netUpdate = true;
            Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, Vector2.Zero,
                ModContent.ProjectileType<IriyDescent>(), 0, 0f, Main.myPlayer, index, index == a ? 1f : 0f);
        }
        IriyEncounter.Announce("AltarAwaken");
        return true;
    }

    private static Vector2 Clamp(Vector2 point) => new(
        Math.Clamp(point.X, 160f, Main.maxTilesX * 16f - 160f), Math.Clamp(point.Y, 160f, Main.maxTilesY * 16f - 160f));
}
