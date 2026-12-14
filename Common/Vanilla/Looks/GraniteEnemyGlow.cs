using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Granite;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Tiles.Granite;

namespace Wispbound.Common.Vanilla.Looks;

// Vanilla's granite creatures light up in the colour of the cave zone they are in.
public class GraniteEnemyGlow : GlobalNPC
{
    public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => npc.type is NPCID.GraniteGolem or NPCID.GraniteFlyer;

    private static int Zone(NPC npc) {
        int zone = GraniteZones.At((int)(npc.Center.X / 16f), (int)(npc.Center.Y / 16f));
        return GraniteZoneLook.Lit(zone) ? zone : GraniteZones.Blue;
    }

    public override void PostAI(NPC npc) {
        int zone = Zone(npc);
        Lighting.AddLight(npc.Center, GraniteZoneLook.Crystal(zone) * 1.4f);
        if (Main.dedServ || !Main.rand.NextBool(14)) return;
        Dust dust = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f), DustID.RainbowMk2,
            new Vector2(0f, -Main.rand.NextFloat(0.2f, 0.8f)), 120, GraniteZoneLook.Glow(zone), 0.8f);
        dust.noGravity = true;
    }

    public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
        VfxTextures.Bloom(spriteBatch, npc.Center - screenPos, GraniteZoneLook.Glow(Zone(npc)), npc.height * 1.5f, 0.35f);
        return true;
    }
}
