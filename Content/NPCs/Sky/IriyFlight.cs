using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

internal static class IriyFlight
{
    public static void Move(NPC npc, bool solar) {
        int clock = IriyEncounter.Clock, beat = IriyEncounter.Beat;
        float side = solar ? -1f : 1f;
        Vector2 anchor = IriyEncounter.Anchor;
        Vector2 goal;
        bool solo = IriyEncounter.Phase == 2;
        bool diving = false, orbiting = false;
        if (clock < 0) {
            float bow = solo ? 30f : -30f;
            goal = anchor + new Vector2(side * 220f, (solar ? -130f : -10f) + bow);
        }
        else if (solar && IriyEncounter.Attack == 1 && IriyScore.IsVoiceActive(clock, IriyEncounter.Phase, true)) {
            // The dive: she hangs at one end of a line through the player, then streaks to the other end.
            float dir = clock / IriyScore.VerseTicks % 2 == 0 ? 1f : -1f;
            Vector2 high = anchor + new Vector2(-dir * 340f, -250f), low = anchor + new Vector2(dir * 340f, 60f);
            Vector2 highBack = anchor + new Vector2(dir * 340f, -250f), lowBack = anchor + new Vector2(-dir * 340f, 60f);
            diving = IriyScore.IsDive(beat, solo);
            if (beat < IriyScore.DiveStart) goal = high;
            else if (beat < IriyScore.DiveStart + IriyScore.DiveTicks) goal = low;
            else if (!solo) goal = low + new Vector2(0f, -190f);
            else goal = beat < IriyScore.SecondDiveStart ? highBack : beat < IriyScore.SecondDiveStart + IriyScore.DiveTicks ? lowBack : highBack;
        }
        else if (IriyEncounter.Attack == 0 && solar && IriyScore.IsVoiceActive(clock, IriyEncounter.Phase, true)) {
            float sweep = Math.Clamp((beat - 48f) / 72f, 0f, 1f);
            goal = anchor + new Vector2(MathHelper.Lerp(-300f, 300f, sweep), -145f - MathF.Sin(sweep * MathHelper.Pi) * 90f);
        }
        else if (IriyEncounter.Attack == 3) {
            float progress = Math.Clamp((beat - IriyScore.TellTicks) / 110f, 0f, 1f);
            goal = anchor + new Vector2(side * (320f - MathF.Sin(progress * MathHelper.Pi) * 95f),
                (solar ? -100f : 0f) + (solar ? -1f : 1f) * MathF.Sin(progress * MathHelper.Pi) * 100f);
        }
        else if (IriyEncounter.Attack == IriyScore.Eclipse) {
            // Both sisters join above the player and spin faster around a point that becomes a fire; at the end it breaks them apart.
            Vector2 centre = anchor + new Vector2(0f, -170f);
            float close = Math.Clamp(beat / 90f, 0f, 1f);
            float radius = MathHelper.Lerp(260f, 55f, close * close * (3f - 2f * close)) + Math.Max(0, beat - 160) * 7f;
            float angle = (solar ? 0f : MathHelper.Pi) + beat * 0.03f + beat * beat * 0.00045f;
            goal = centre + angle.ToRotationVector2() * radius;
            orbiting = true;
        }
        else if (IriyEncounter.Attack == IriyScore.Duet) {
            // The twins cross over the player, one high and one low, meet at the centre of the verse and part again.
            float p = Math.Min(1f, beat / (float)IriyScore.VerseTicks * 1.25f);
            float dir = clock / IriyScore.VerseTicks % 2 == 0 ? 1f : -1f;
            float x = MathHelper.Lerp(-360f, 360f, p * p * (3f - 2f * p)) * (solar ? dir : -dir);
            goal = anchor + new Vector2(x, solar ? -210f - MathF.Sin(p * MathHelper.Pi) * 40f : 40f - MathF.Sin(p * MathHelper.Pi) * 30f);
        }
        else if (IriyEncounter.Attack == 4) {
            goal = anchor + new Vector2(side * 200f, solar ? -300f : 110f);
        }
        else if (IriyEncounter.Attack == 5) {
            float angle = side * (0.5f + Math.Min(beat, 180) * 0.008f);
            goal = anchor + new Vector2(MathF.Sin(angle) * 310f, (solar ? -160f : -40f) - MathF.Cos(angle) * 95f);
        }
        else if (IriyEncounter.Attack == 2 && IriyEncounter.Phase == 1) {
            float angle = (solar ? MathHelper.Pi : 0f) + beat * 0.013f;
            goal = anchor + new Vector2(MathF.Cos(angle) * 300f, MathF.Sin(angle) * 130f - 140f);
        }
        else {
            float sway = MathF.Sin(Math.Max(0, clock) * (solar ? 0.04f : 0.03f));
            // Alkonost keeps to the sky; Sirin mourns low, near the ground the player stands on.
            goal = anchor + new Vector2(side * (250f + sway * 110f), solar ? -220f + sway * 40f : 10f + sway * 45f);
        }
        // Never still: a wingbeat bob and a slow figure-eight drift on top of every path.
        float time = Main.GameUpdateCount * (solar ? 0.09f : 0.07f) + npc.whoAmI;
        if (!diving && !orbiting) goal += new Vector2(MathF.Sin(time * 0.5f) * 60f, MathF.Sin(time) * 26f);
        Vector2 delta = goal - npc.Center;
        float speed = diving ? 34f : clock < 0 && IriyEncounter.Phase == 0 ? 16f : solo ? (solar ? 22f : 17f) : IriyEncounter.Phase == 1 ? (solar ? 18f : 14f) : solar ? 15f : 12f;
        Vector2 desired = delta.LengthSquared() < 80f * 80f ? delta * 0.12f : delta.SafeNormalize(Vector2.UnitY) * speed;
        npc.velocity = orbiting ? Vector2.Lerp(npc.velocity, delta.LengthSquared() > 38f * 38f / 0.1225f ? delta.SafeNormalize(Vector2.UnitX) * 38f : delta * 0.35f, 0.6f)
            : Vector2.Lerp(npc.velocity, desired, 0.2f);
        // Face where she goes, or the player when she hovers; lean into the motion and point along a dive.
        float toward = Main.player[npc.target].Center.X - npc.Center.X;
        npc.spriteDirection = Math.Abs(npc.velocity.X) > 1.5f ? Math.Sign(npc.velocity.X) : toward != 0f ? Math.Sign(toward) : npc.spriteDirection;
        float lean = Math.Clamp(npc.velocity.X * 0.025f, -0.32f, 0.32f);
        if (diving && npc.velocity.LengthSquared() > 36f) {
            // the dive pose is drawn level, facing right: turn it to the flight heading
            float heading = npc.velocity.ToRotation();
            lean = npc.velocity.X >= 0f ? heading : MathHelper.WrapAngle(heading - MathHelper.Pi);
        }
        npc.rotation = MathHelper.Lerp(npc.rotation, lean, 0.25f);
        Lighting.AddLight(npc.Center, solar ? new Vector3(0.6f, 0.42f, 0.17f) : new Vector3(0.2f, 0.25f, 0.55f));
    }
}
