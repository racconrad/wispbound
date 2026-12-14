using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Common.Vanilla.Drops;

// Vanilla creatures that carry mod materials, at low rates so the crafting stays a gate.
public class VanillaMaterialDrops : GlobalNPC
{
	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
		switch (npc.type) {
			case NPCID.Snatcher or NPCID.ManEater or NPCID.JungleSlime or NPCID.SpikedJungleSlime:
				npcLoot.Add(new CommonDrop(ModContent.ItemType<SporeGland>(), 5, 1, 2, 3));
				break;
			case NPCID.Harpy:
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 4, 1, 2));
				break;
			case NPCID.GraniteGolem or NPCID.GraniteFlyer:
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<PrismShard>(), 6));
				break;
			case NPCID.Ghost:
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 4, 1, 2));
				break;
			case NPCID.Pixie:
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FaeDust>(), 8));
				break;
		}
	}
}
