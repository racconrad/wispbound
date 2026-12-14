using Terraria;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky;

public partial class Sirin
{
    public override void AI() {
        if (NPC.localAI[3] > 0f) NPC.localAI[3]--;
        if (IriyDeath.Update(NPC, ref deathTicks, ref finishingDeath, false)) return;
        if (!IriyEncounter.Update(NPC) || !NPC.HasValidTarget) return;
        IriyFlight.Move(NPC, false);
        IriyVfx.Update(NPC, false);
        if (IriyScore.IsVoiceActive(IriyEncounter.Clock, IriyEncounter.Phase, false)) RunVerse();
        else IriyAttacks.Answer(NPC, false);
    }
}
