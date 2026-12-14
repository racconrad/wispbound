using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.NPCs.Sky;

// What makes the sisters loom: Alkonost carries a turning sun, Sirin three crescents circling her, and both shed light.
internal static class IriyAura
{
    public static void Update(NPC npc, bool solar, Color color) {
        if (!VfxArt.Visible(npc.Center, 500f)) return;
        ulong now = Main.GameUpdateCount;
        if (now % 4 == 0) {
            Vector2 at = npc.Center + Main.rand.NextVector2Circular(110f, 70f);
            if (solar)
                new RoundGlowParticle(at, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -1.5f), color, 0.5f, 40, 0.99f).Emit();
            else
                VfxArt.SpawnDust(at, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), 1.2f), Terraria.ID.DustID.TintableDustLighted, color, 1f);
        }
        if (now % 96 == 0)
            global::Wispbound.Common.Resonance.ResonanceVisualSystem.AddRing(npc.Center, color, 220f, pixel: true);
    }

    public static void Draw(SpriteBatch batch, Vector2 pos, bool solar, float opacity) {
        float t = Main.GameUpdateCount;
        if (solar) {
            float pulse = 1f + 0.06f * MathF.Sin(t * 0.05f);
            VfxTextures.Bloom(batch, pos, new Color(255, 196, 80), 190f * pulse, 0.55f * opacity);
            // A ring of rays turning behind her.
            for (int i = 0; i < 8; i++) {
                float angle = t * 0.008f + i * MathHelper.PiOver4;
                ChoirVisuals.Sprite(batch, "AlkonostSun", pos + angle.ToRotationVector2() * 120f * pulse, angle, 0.4f * opacity);
            }
            return;
        }
        VfxTextures.Bloom(batch, pos, new Color(130, 160, 255), 180f, 0.45f * opacity);
        for (int i = 0; i < 3; i++) {
            float angle = t * 0.02f + i * MathHelper.TwoPi / 3f;
            Vector2 orbit = pos + new Vector2(MathF.Cos(angle) * 140f, MathF.Sin(angle) * 60f);
            ChoirVisuals.Sprite(batch, "SirinCrescent", orbit, angle + MathHelper.Pi, 0.55f * opacity);
        }
    }
}
