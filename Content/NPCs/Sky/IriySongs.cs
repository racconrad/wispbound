using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.NPCs.Sky;

// What each sister does on each verse of the score. Their halves are made to be played together: where the
// sun cuts down, the moon cuts across.
internal static class IriySongs
{
    public static void Sing(NPC npc, bool solar) {
        int beat = IriyEncounter.Beat;
        Verse(npc, solar, beat);
        if (IriyEncounter.Attack is not (IriyScore.Duet or IriyScore.Eclipse)) Frenzy(npc, solar, beat);
    }

    // Once the sisters sing together the verse gets more on top, and the lone survivor throws her own
    // signature twice as often: curtains and halos for the sun, waves and tears for the moon.
    private static void Frenzy(NPC npc, bool solar, int beat) {
        int phase = IriyEncounter.Phase, palette = solar ? 0 : 1;
        if (phase == 1) {
            if (beat == (solar ? 150 : 170)) IriyAttacks.Aimed(npc, palette, 5, solar ? 5.8f : 4.8f, 0.18f);
            if (beat == (solar ? 205 : 215)) IriyPatterns.Spiral(npc, solar, solar ? 0f : MathHelper.Pi / 10f);
        }
        else if (phase == 2) {
            if (beat is 30 or 90 or 150 or 210) IriyAttacks.Aimed(npc, palette, beat % 60 == 30 ? 3 : 5, solar ? 6.4f : 5.4f, 0.17f);
            if (beat is 70 or 190) IriyPatterns.Spiral(npc, solar, beat * 0.01f, 12);
            if (solar && beat is 130 or 180) IriyPatterns.Lance(npc);
            if (!solar && beat is 130 or 190) IriyPatterns.Starfall(npc);
            if (!solar && beat >= 100 && beat <= 220 && beat % 15 == 0) IriyPatterns.Tear(npc);
        }
    }

    private static Vector2 anchorOf(NPC npc) => IriyEncounter.Anchor;

    private static void Verse(NPC npc, bool solar, int beat) {
        Vector2 anchor = IriyEncounter.Anchor;
        int verse = IriyEncounter.Clock / IriyScore.VerseTicks;
        int palette = solar ? 0 : 1;
        switch (IriyEncounter.Attack) {
            case 0:
                // The sun's lance twice; the moon's starfall and her crescent.
                if (solar && beat == 20) IriyAttacks.Aimed(npc, 0, 3, 5.2f);
                if (solar && beat is 60 or 110) IriyPatterns.Lance(npc);
                if (!solar && beat is 0 or 120) IriyPatterns.Starfall(npc);
                if (!solar && beat == 70) IriyPatterns.Crescent(npc);
                break;
            case 1:
                // The dive and the feathers it leaves behind; the moon weeps while the bells toll.
                if (solar && beat is 60 or 72 or 84 or 96) IriyAttacks.Feather(npc, npc.Center, new Vector2(0f, 5f), 0, 48);
                if (solar && beat == 104) IriyPatterns.Afterimage(npc, verse % 2 == 0 ? 1f : -1f);
                if (!solar && beat == 0) IriyPatterns.Starfall(npc);
                if (!solar && beat >= 50 && beat <= 170 && beat % 14 == 0) IriyPatterns.Tear(npc);
                if (!solar && beat == 100) IriyPatterns.Crescent(npc);
                break;
            case 2:
                if (solar && beat == 0) IriyPatterns.Halo(npc, true);
                if (solar && beat == 80) IriyAttacks.Aimed(npc, 0, 5, 5.5f);
                if (!solar && beat == 0) IriyPatterns.Spiral(npc, false, 0f, 8);
                if (!solar && beat == 112) IriyPatterns.Crescent(npc);
                break;
            case 3:
                // The sun's pinwheel, turned one way and then the other; the moon's halo.
                if (solar && beat >= 20 && beat <= 140 && beat % 10 == 0) IriyPatterns.Pinwheel(npc, true, beat, beat < 80 ? 1f : -1f);
                if (!solar && beat is 50 or 130) IriyPatterns.Halo(npc, false, 16);
                break;
            case 4:
                if (beat == 0) { if (solar) IriyPatterns.Lance(npc); else IriyPatterns.Starfall(npc); }
                if (solar && beat is 70 or 100) IriyAttacks.Aimed(npc, 0, 3, 5.6f);
                if (!solar && beat == 80) IriyPatterns.Crescent(npc);
                break;
            case 5:
                if (solar && beat == 0) IriyPatterns.Halo(npc, true, 20);
                if (solar && beat >= 60 && beat <= 150 && beat % 10 == 0) IriyPatterns.Pinwheel(npc, true, beat, -1f);
                if (!solar && beat is 0 or 40) IriyPatterns.Tear(npc);
                if (!solar && beat == 70) IriyPatterns.Starfall(npc);
                if (!solar && beat == 120) IriyPatterns.Spiral(npc, false, 0.3f, 12);
                break;
            case IriyScore.Duet:
                // The crossing: feathers fall from one path and rise from the other, then the sun's lance and the
                // moon's starfall meet where the player stands.
                if (beat is >= 16 and <= 176 && beat % 24 == (solar ? 16 : 4))
                    IriyAttacks.Feather(npc, npc.Center, new Vector2(0f, solar ? 5.2f : -4.4f), palette, 36);
                if (beat == 96) { if (solar) IriyPatterns.Lance(npc); else IriyPatterns.Starfall(npc); }
                break;
            case IriyScore.Eclipse:
                Eclipse(npc, solar, beat);
                break;
        }
    }

    // The joint song. They close in and spin around one point; a fire grows there, beings step out of it and sing
    // feathers at the player, both sisters spray at the player, and at the end the fire breaks open.
    private static void Eclipse(NPC npc, bool solar, int beat) {
        Vector2 centre = IriyEncounter.Anchor + new Vector2(0f, -170f);
        if (solar && beat == 6) Projectile.NewProjectile(npc.GetSource_FromAI(), centre, Vector2.Zero,
            ModContent.ProjectileType<ChoirOrb>(), 32, 0f, Main.myPlayer);
        if (solar && beat >= 60 && beat <= 108 && (beat - 60) % 12 == 0) {
            int n = (beat - 60) / 12;
            for (int side = 0; side < 2; side++)
                Projectile.NewProjectile(npc.GetSource_FromAI(), centre, Vector2.Zero, ModContent.ProjectileType<ChoirSpirit>(),
                    0, 0f, Main.myPlayer, 0f, side, n * 1.1f + side * MathHelper.Pi);
        }
        if (beat is 100 or 116 or 132 or 148) IriyAttacks.Aimed(npc, solar ? 0 : 1, 3, solar ? 5.8f : 4.8f, 0.5f);
    }

}
