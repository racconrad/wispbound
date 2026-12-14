using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Projectiles.Sky;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Sky;

internal static class IriyAttacks
{
    // Holds are halved from the score's values: the warning stays readable while the fight keeps its pace.
    public static void Feather(NPC npc, Vector2 position, Vector2 velocity, int palette, int hold) =>
        Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, ModContent.ProjectileType<ChoirFeather>(),
            24, 0f, Main.myPlayer, System.Math.Max(ChoirFeather.MinHold, hold / 2), palette);

    public static void Fan(NPC npc, int palette, int count, float speed) {
        Vector2 aim = (IriyEncounter.Anchor - npc.Center).SafeNormalize(Vector2.UnitY);
        for (int i = 0; i < count; i++)
            Feather(npc, npc.Center + new Vector2(0f, 30f), aim.RotatedBy((i - (count - 1) * 0.5f) * 0.25f) * speed, palette, 48);
    }

    // A fan thrown straight at where the player is now, not where the verse began.
    public static void Aimed(NPC npc, int palette, int count, float speed, float spread = 0.2f) {
        Vector2 aim = (Main.player[npc.target].Center - npc.Center).SafeNormalize(Vector2.UnitY);
        for (int i = 0; i < count; i++)
            Feather(npc, npc.Center + new Vector2(0f, 30f), aim.RotatedBy((i - (count - 1) * 0.5f) * spread) * speed, palette, 48);
    }

    // The twin that is not singing still answers three times a verse, so neither ever just waits.
    public static void Answer(NPC npc, bool solar) {
        if (Main.netMode == NetmodeID.MultiplayerClient || IriyEncounter.Clock < 0 || IriyEncounter.Phase != 0) return;
        int palette = solar ? 0 : 1, beat = IriyEncounter.Beat;
        // Every 40 beats: a fan, a ring or a wide fan, so the silent twin keeps the pressure on.
        if (beat % 40 != 20) return;
        switch (beat / 40 % 3) {
            case 0: Aimed(npc, palette, 3, solar ? 6f : 5.2f); break;
            case 1: IriyPatterns.Spiral(npc, solar, beat * 0.02f, 10); break;
            default: Aimed(npc, palette, 5, solar ? 6.4f : 5.6f, 0.16f); break;
        }
    }

    public static void Wave(NPC npc, Vector2 position, int palette, int direction) =>
        Projectile.NewProjectile(npc.GetSource_FromAI(), position, Vector2.Zero, ModContent.ProjectileType<ChoirWave>(),
            30, 0f, Main.myPlayer, palette, direction);

    public static void Bell(NPC npc, Vector2 anchor, int side, int palette, int hold) =>
        Projectile.NewProjectile(npc.GetSource_FromAI(), new Vector2(anchor.X + side * 235f, BossDraw.GroundY(anchor) - 20f),
            new Vector2(-side * 4f, 0f), ModContent.ProjectileType<ChoirBell>(), 30, 0f, Main.myPlayer, palette, hold);

    public static void Bells(NPC npc, Vector2 anchor, int palette, int hold) {
        for (int side = -1; side <= 1; side += 2) Bell(npc, anchor, side, palette, hold);
    }
}
