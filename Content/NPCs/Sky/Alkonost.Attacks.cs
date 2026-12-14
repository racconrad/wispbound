using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

public partial class Alkonost
{
    private void RunVerse() {
        int beat = IriyEncounter.Beat;
        if (beat == 0) BossAudio.Play(IriyEncounter.Attack switch {
            0 => BossAudio.AlkonostGlissando,
            1 => BossAudio.AlkonostChorus,
            3 => BossAudio.AlkonostGlissando with { Pitch = -0.1f },
            4 => BossAudio.AlkonostChorus with { Pitch = 0.15f },
            5 => BossAudio.AlkonostChoirNote with { Pitch = 0.25f },
            _ => BossAudio.AlkonostChoirNote,
        }, NPC.Center);
        if (beat is 48 or 108 || IriyEncounter.Attack == 1 && beat == IriyScore.DiveStart) IriyVfx.Release(NPC.Center, true);
        if (Main.netMode != NetmodeID.MultiplayerClient) IriySongs.Sing(NPC, true);
    }
}
