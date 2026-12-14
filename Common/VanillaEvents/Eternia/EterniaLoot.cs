using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Eternia;

namespace Wispbound.Common.VanillaEvents.Eternia;

// Where the mana coffers come from: the Tavernkeep's shop and, the final one, Betsy.
public class EterniaLoot : GlobalNPC
{
	public override void ModifyShop(NPCShop shop) {
		if (shop.NpcType == NPCID.DD2Bartender)
			shop.Add(new Item(ModContent.ItemType<ManaCoffer>()) {
				shopCustomPrice = ManaCoffer.Medals,
				shopSpecialCurrency = CustomCurrencyID.DefenderMedals
			});
	}

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
		if (npc.type == NPCID.DD2Betsy) npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EternalManaCoffer>()));
	}
}
