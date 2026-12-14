using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Content.NPCs.Sky;

public partial class Alkonost
{
    public override void ModifyNPCLoot(NPCLoot npcLoot) =>
        IriyBossHelper.RegisterLoot(npcLoot, ModContent.ItemType<AlkonostHarp>(), ModContent.NPCType<Sirin>());

    public override void OnKill() => IriyBossHelper.AwardDuoDowned(NPC, ModContent.NPCType<Sirin>());
}
