using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

// The sisters' own shapes, all built from their feathers, bells and waves; no beams, which other bosses already use.
internal static class IriyPatterns
{
    // Feathers leave the singer in a ring and open out in turn, so the ring turns as it grows.
    public static void Spiral(NPC npc, bool solar, float turn, int count = 10) {
        for (int i = 0; i < count; i++) {
            Vector2 radial = (turn + i * MathF.Tau / count).ToRotationVector2();
            IriyAttacks.Feather(npc, npc.Center + radial * 30f, radial * (solar ? 4.6f : 3.9f), solar ? 0 : 1, 48 + i * 3);
        }
    }

    // A ring of feathers around the singer with the opening turned toward the player: the way out is always the way in.
    public static void Halo(NPC npc, bool solar, int count = 18) {
        float toward = (Main.player[npc.target].Center - npc.Center).ToRotation();
        for (int i = 0; i < count; i++) {
            float angle = i * MathF.Tau / count;
            if (Math.Abs(MathHelper.WrapAngle(angle - toward)) < MathF.Tau / count * 1.6f) continue;
            Vector2 radial = angle.ToRotationVector2();
            IriyAttacks.Feather(npc, npc.Center + radial * 60f, radial * (solar ? 4.8f : 4f), solar ? 0 : 1, 48);
        }
    }

    // One feather of a falling curtain: called every few ticks while the singer sweeps, so the curtain trails her path.
    // Kept for the VFX test command only: sweeping attacks are not used in the fight (mod rule).
    public static void Glissando(NPC npc, float lean = 0f) =>
        IriyAttacks.Feather(npc, npc.Center + new Vector2(0f, 30f), new Vector2(lean, 4.8f), 0, 48);

    // The sun's lance: five feathers leave her along one line at the player, one after another, a thrust of light.
    public static void Lance(NPC npc) {
        Vector2 aim = (Main.player[npc.target].Center - npc.Center).SafeNormalize(Vector2.UnitY);
        for (int i = 0; i < 5; i++)
            IriyAttacks.Feather(npc, npc.Center + aim * (30f + i * 18f), aim * 6.5f, 0, 40 + i * 8);
    }

    // The moon's starfall: four feathers hang over the player, a little apart, and drop one after another.
    public static void Starfall(NPC npc) {
        Vector2 over = Main.player[npc.target].Center + new Vector2(0f, -320f);
        float start = Main.rand.NextFloat(-1f, 1f);
        for (int i = 0; i < 4; i++)
            IriyAttacks.Feather(npc, over + new Vector2((start + i * 0.66f - 1f) * 150f, Main.rand.NextFloat(-30f, 30f)), new Vector2(0f, 4.6f), 1, 48 + i * 12);
    }

    // Feathers left standing along a dive's path, then dropped one after another from the end where she started.
    public static void Afterimage(NPC npc, float dir) {
        Vector2 high = IriyEncounter.Anchor + new Vector2(-dir * 340f, -250f);
        Vector2 low = IriyEncounter.Anchor + new Vector2(dir * 340f, 60f);
        for (int i = 0; i < 9; i++)
            IriyAttacks.Feather(npc, Vector2.Lerp(high, low, i / 8f), new Vector2(dir * 1.4f, 4.4f), 0, 48 + i * 6);
    }

    // A slanted shower from one top corner (sun) or bottom corner (moon) of the arena.
    public static void Slant(NPC npc, bool solar, float dir) {
        float side = solar ? -1f : 1f;
        for (int lane = -5; lane <= 5; lane++) {
            if (Math.Abs(lane) <= 0 && solar) continue;
            Vector2 position = IriyEncounter.Anchor + new Vector2(lane * 95f - dir * 120f, side * 310f);
            IriyAttacks.Feather(npc, position, new Vector2(dir * 2.6f, -side * 4.4f), solar ? 0 : 1, 48 + (lane + 5) * 4);
        }
    }

    // Three arms of feathers that turn as they are thrown; call every few ticks with the verse's beat.
    public static void Pinwheel(NPC npc, bool solar, int beat, float direction) {
        float turn = beat * 0.052f * direction;
        for (int arm = 0; arm < 3; arm++) {
            Vector2 radial = (turn + arm * MathF.Tau / 3f).ToRotationVector2();
            IriyAttacks.Feather(npc, npc.Center + radial * 40f, radial * 4.6f, solar ? 0 : 1, 48);
        }
    }

    // A weeping stream: one feather straight down from where she hangs.
    public static void Tear(NPC npc) =>
        IriyAttacks.Feather(npc, npc.Center + new Vector2(0f, 20f), new Vector2(0f, 3.8f), 1, 48);

    // A wide, slow arc of feathers in the shape of her halo.
    public static void Crescent(NPC npc) => IriyAttacks.Aimed(npc, 1, 7, 3.9f, 0.3f);
}
