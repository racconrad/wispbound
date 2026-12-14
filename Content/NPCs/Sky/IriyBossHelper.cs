using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Sky;

namespace Wispbound.Content.NPCs.Sky;

public static class IriyBossHelper
{
    public static NPC FindLivingPartner(int partnerType) {
        foreach (NPC npc in Main.npc)
            if (npc.active && npc.type == partnerType && npc.life > 0 &&
                npc.ModNPC is not Alkonost { IsDying: true } && npc.ModNPC is not Sirin { IsDying: true }) return npc;
        return null;
    }

    public static bool IsLastTwin(NPC self, int partnerType) =>
        IriyEncounter.DeathMask == 3 && IriyEncounter.RewardNpc == self.whoAmI;

    public static void RegisterLoot(NPCLoot loot, int weapon, int partner) {
        var last = new LeadingConditionRule(new LastTwinDropCondition(partner));
        var classic = new LeadingConditionRule(new Conditions.NotExpert());
        classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<ChoralPlume>(), 1, 14, 22));
        classic.OnSuccess(ItemDropRule.Common(weapon));
        classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<TwinChoirCharm>(), 3));
        classic.OnSuccess(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 1, 10, 16));
        last.OnSuccess(classic);
        last.OnSuccess(ItemDropRule.BossBag(ModContent.ItemType<IriyDuoBag>()));
        loot.Add(last);
    }

    public static void AwardDuoDowned(NPC self, int partnerType) {
        if (Main.netMode == NetmodeID.MultiplayerClient || !IsLastTwin(self, partnerType)) return;
        NPC.SetEventFlagCleared(ref IriySystem.downedAlkonostSirin, -1);
        IriyEncounter.Announce("Reunited");
    }
}

public class LastTwinDropCondition(int partnerType) : IItemDropRuleCondition
{
    public bool CanDrop(DropAttemptInfo info) => IriyBossHelper.IsLastTwin(info.npc, partnerType);
    public bool CanShowItemDropInUI() => true;
    public string GetConditionDescription() => null;
}
