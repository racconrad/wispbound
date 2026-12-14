using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Wispbound.Common.Audio;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.NPCs.Sky;

internal static class IriyVfx
{
    public static void Update(NPC npc, bool solar) {
        if (Main.dedServ) return;
        Color color = solar ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        if (npc.localAI[0] != IriyEncounter.Phase + 1) {
            npc.localAI[0] = IriyEncounter.Phase + 1;
            Release(npc.Center, solar);
            BossAudio.Play(solar ? BossAudio.AlkonostIntro : BossAudio.SirinIntro, npc.Center);
        }
        IriyAura.Update(npc, solar, color);
        bool singing = IriyScore.IsVoiceActive(IriyEncounter.Clock, IriyEncounter.Phase, solar);
        // The sisters meet the player with a chord as they arrive.
        if (IriyEncounter.Phase == 0 && IriyEncounter.Clock == -30) Release(npc.Center, solar);
        if (npc.velocity.LengthSquared() > 12f * 12f) {
            // a streak of light behind a dive or an arrival
            new SparkParticle(npc.Center, -npc.velocity * 0.1f + Main.rand.NextVector2Circular(1f, 1f), color, 0.9f, 22).Emit();
            new SparkParticle(npc.Center + Main.rand.NextVector2Circular(40f, 40f), Vector2.Zero, Color.White, 0.5f, 14).Emit();
        }
        else if (!solar && singing && Main.GameUpdateCount % 6 == 0) {
            // Sirin weeps as she sings: tears fall from her and fade before the ground
            VfxArt.SpawnDust(npc.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), -10f), new Vector2(0f, 1.6f), DustID.TintableDustLighted, color, 1f);
        }
        if (Main.GameUpdateCount % (singing ? 4u : 16u) != 0) return;
        float t = (float)Main.GameUpdateCount * 0.1f;
        for (int side = -1; side <= 1; side += 2) {
            Vector2 wing = npc.Center + new Vector2(side * 80f, MathF.Sin(t) * 18f);
            VfxArt.SpawnDust(wing, -npc.velocity * 0.18f + new Vector2(solar ? side * 1.4f : side * 0.2f, solar ? -1.2f : 0.35f),
                DustID.TintableDustLighted, color, 1.1f);
            if (singing && IriyEncounter.Beat < IriyScore.TellTicks)
                new SparkParticle(wing, (npc.Center - wing) * 0.07f, color, 0.55f, 25).Emit();
        }
    }

    public static void Release(Vector2 center, bool solar) {
        if (Main.dedServ) return;
        Color color = solar ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        Common.Resonance.ResonanceVisualSystem.AddRing(center, color, 180f, pixel: true);
        Common.Resonance.ResonanceVisualSystem.AddRing(center, Color.White, 95f, pixel: true);
        for (int i = 0; i < 16; i++) {
            Vector2 direction = (i * MathHelper.TwoPi / 16).ToRotationVector2();
            new SparkParticle(center, direction * Main.rand.NextFloat(3f, 8f), color, 0.75f, 32).Emit();
        }
        VfxArt.DustBurst(center, color, 24, 30f, 4f, 1.15f);
        Common.Vfx.Kit.VfxShake.Cue(center);
    }

    public static bool Draw(NPC npc, SpriteBatch batch, Vector2 screen, bool solar) {
        Texture2D texture = TextureAssets.Npc[npc.type].Value;
        Vector2 pos = npc.Center - screen;
        Color color = solar ? IriyVfxColors.Sun : IriyVfxColors.Moon;
        int clock = IriyEncounter.Clock, beat = IriyEncounter.Beat;
        bool singing = IriyScore.IsVoiceActive(clock, IriyEncounter.Phase, solar);
        if (clock < 0 && IriyEncounter.Phase > 0) {
            float t = Math.Clamp(1f + clock / (IriyEncounter.Phase == 2 ? 90f : 48f), 0f, 1f);
            Common.Resonance.ResonanceVisualSystem.PixelRing(batch, npc.Center, 35f + t * 120f, color, (1f - t) * 0.65f);
        }
        if (singing && beat < 48) {
            float progress = beat / 48f;
            Common.Resonance.ResonanceVisualSystem.PixelRing(batch, npc.Center, 100f - progress * 45f, color, 0.2f + progress * 0.4f);
            if (solar && IriyEncounter.Attack == 1) {
                // the dive: the line she will streak along, through where the player stood
                float dir = IriyEncounter.Clock / IriyScore.VerseTicks % 2 == 0 ? 1f : -1f;
                Vector2 middle = IriyEncounter.Anchor - screen;
                WarnLine.Draw(batch, middle + new Vector2(-dir * 340f, -250f), middle + new Vector2(dir * 340f, 60f), color, 0.4f + progress * 0.6f, WarnStyle.Lane);
            }
            if (solar && IriyEncounter.Attack == 0) {
                Vector2 anchor = IriyEncounter.Anchor - screen;
                Vector2 last = anchor + new Vector2(-300f, -145f);
                for (int i = 1; i <= 18; i++) {
                    float t = i / 18f;
                    Vector2 next = anchor + new Vector2(-300f + t * 600f, -145f - MathF.Sin(t * MathHelper.Pi) * 90f);
                    WarnLine.Draw(batch, last, next, color, 0.5f + progress * 0.5f);
                    last = next;
                }
            }
        }
        Rectangle frame = new(0, npc.frame.Y, texture.Width, texture.Height / IriyAnimation.ImageCount);
        Vector2 origin = frame.Size() * 0.5f;
        float death = npc.ModNPC is Alkonost a ? a.DeathProgress : npc.ModNPC is Sirin s ? s.DeathProgress : 0f;
        float appearance = IriyEncounter.Phase == 0 && clock < 0 ? Math.Clamp((clock + 120f) / 45f, 0f, 1f) : 1f;
        float opacity = appearance * (1f - death);
        float scale = npc.scale;
        pos = MysticGlow.Snap(pos);
        // Alkonost's sheet faces right and Sirin's faces left; flip when the way she faces is not the sheet's.
        SpriteEffects effects = (npc.spriteDirection > 0) == solar ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
        IriyAura.Draw(batch, pos, solar, opacity);
        Vector2 nudge = npc.ModNPC is Alkonost dawn ? dawn.Nudge : npc.ModNPC is Sirin dusk ? dusk.Nudge : Vector2.Zero;
        // The sheet faces one way; flipped, its sideways nudges flip too.
        if (effects == SpriteEffects.FlipHorizontally) nudge.X = -nudge.X;
        MysticGlow.Draw(batch, npc, texture, frame, pos + nudge * scale, effects, color, opacity, IriyEncounter.Phase == 2 ? 1.4f : 1f);
        batch.Draw(texture, pos + nudge * scale, frame, Color.White * opacity, npc.rotation, origin, scale, effects, 0f);
        return false;
    }
}
