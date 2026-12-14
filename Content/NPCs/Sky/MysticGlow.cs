using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Content.NPCs.Sky;

// The sky's creatures shine from their outline: the sprite itself, copied 2 px out on each side in light, so the
// glow keeps Terraria's pixel size. Fast ones leave fading afterimages from npc.oldPos.
internal static class MysticGlow
{
    public static void Draw(SpriteBatch batch, NPC npc, Texture2D texture, Rectangle frame, Vector2 pos, SpriteEffects effects,
        Color color, float opacity, float strength = 1f) {
        Vector2 origin = frame.Size() * 0.5f;
        float pulse = 0.75f + 0.25f * MathF.Sin(Main.GameUpdateCount * 0.08f + npc.whoAmI);
        Color rim = color with { A = 0 } * (0.55f * pulse * opacity * strength);
        Color halo = color with { A = 0 } * (0.22f * pulse * opacity * strength);
        if (npc.velocity.LengthSquared() > 25f) {
            for (int i = npc.oldPos.Length - 1; i >= 1; i--) {
                if (npc.oldPos[i] == Vector2.Zero) continue;
                Vector2 at = Snap(npc.oldPos[i] + npc.Size * 0.5f - Main.screenPosition + (pos - (npc.Center - Main.screenPosition)));
                float fade = 1f - i / (float)npc.oldPos.Length;
                batch.Draw(texture, at, frame, color with { A = 0 } * (0.35f * fade * opacity), npc.rotation, origin, 1f, effects, 0f);
            }
        }
        for (int i = 0; i < 4; i++) {
            Vector2 step = (i * MathHelper.PiOver2).ToRotationVector2();
            batch.Draw(texture, pos + step * 4f, frame, halo, npc.rotation, origin, 1f, effects, 0f);
            batch.Draw(texture, pos + step * 2f, frame, rim, npc.rotation, origin, 1f, effects, 0f);
        }
    }

    // Default NPC drawing with the glow underneath, for the sky's minor creatures.
    public static bool DrawMinor(NPC npc, SpriteBatch batch, Vector2 screen, Color light, Color glow) {
        Texture2D texture = TextureAssets.Npc[npc.type].Value;
        Vector2 pos = Snap(npc.Center - screen + new Vector2(0f, npc.gfxOffY));
        SpriteEffects effects = npc.spriteDirection > 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        Draw(batch, npc, texture, npc.frame, pos, effects, glow, npc.Opacity, 0.8f);
        batch.Draw(texture, pos, npc.frame, npc.GetAlpha(Color.Lerp(light, Color.White, 0.35f)), npc.rotation, npc.frame.Size() * 0.5f, 1f, effects, 0f);
        return false;
    }

    // Even screen positions keep the 2x2 art pixels on the screen's grid.
    public static Vector2 Snap(Vector2 p) => new(MathF.Round(p.X / 2f) * 2f, MathF.Round(p.Y / 2f) * 2f);
}
