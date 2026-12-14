using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Content.NPCs.Sky;

public partial class Sirin
{
    public override void ModifyNPCLoot(NPCLoot npcLoot) =>
        IriyBossHelper.RegisterLoot(npcLoot, ModContent.ItemType<SirinDirgeBow>(), ModContent.NPCType<Alkonost>());

    public override void OnKill() => IriyBossHelper.AwardDuoDowned(NPC, ModContent.NPCType<Alkonost>());
}
