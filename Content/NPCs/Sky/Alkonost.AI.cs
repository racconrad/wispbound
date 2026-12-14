using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

public partial class Alkonost
{
    public override void AI() {
        if (NPC.localAI[3] > 0f) NPC.localAI[3]--;
        if (IriyDeath.Update(NPC, ref deathTicks, ref finishingDeath, true)) return;
        if (!IriyEncounter.Update(NPC) || !NPC.HasValidTarget) return;
        IriyFlight.Move(NPC, true);
        IriyVfx.Update(NPC, true);
        if (IriyScore.IsVoiceActive(IriyEncounter.Clock, IriyEncounter.Phase, true)) RunVerse();
        else IriyAttacks.Answer(NPC, true);
    }
}
