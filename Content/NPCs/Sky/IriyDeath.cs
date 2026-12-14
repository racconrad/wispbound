using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

internal static class IriyDeath
{
    public const int Duration = 60;

    public static bool Begin(NPC npc, ref int ticks, bool finishing, bool solar) {
        if (Main.netMode == NetmodeID.MultiplayerClient) {
            npc.life = 1;
            npc.dontTakeDamage = true;
            return false;
        }
        if (finishing) {
            IriyEncounter.MarkDeath(npc, solar);
            return true;
        }
        if (ticks == 0) {
            ticks = 1;
            IriyEncounter.BeginDeath();
            npc.netUpdate = true;
        }
        npc.life = 1;
        npc.dontTakeDamage = true;
        return false;
    }

    public static bool Update(NPC npc, ref int ticks, ref bool finishing, bool solar) {
        if (ticks == 0) return false;
        ticks++;
        npc.velocity = npc.velocity * 0.88f + new Vector2(0f, -0.035f);
        npc.rotation *= 0.92f;
        npc.dontTakeDamage = true;
        if (ticks == 2) {
            BossAudio.Play(solar ? BossAudio.AlkonostDeath : BossAudio.SirinDeath, npc.Center);
            IriyVfx.Release(npc.Center, solar);
        }
        if (ticks is 20 or 40) IriyVfx.Release(npc.Center, solar);
        // The one who falls last ends the hymn: her fall is louder and decides the weather that follows.
        if (IriyEncounter.DeathMask != 0 && ticks is 8 or 14 or 30 or 34 or 50 or 56) IriyVfx.Release(npc.Center + Main.rand.NextVector2Circular(40f, 40f), solar);
        if (ticks == Duration - 1) IriyGoreLoader.Scatter(npc, solar);
        if (ticks >= Duration && Main.netMode != NetmodeID.MultiplayerClient) {
            finishing = true;
            npc.life = 0;
            npc.checkDead();
        }
        return true;
    }
}
