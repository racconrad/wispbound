using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Gems;
using Wispbound.Content.Items;
using Wispbound.Content.Items.Keepers;
using Wispbound.Content.Items.Materials.Gems;
using Wispbound.Content.Items.Prism;
using Wispbound.Content.NPCs.Abyss;
using Wispbound.Content.NPCs.Dungeon.Keepers;
using Wispbound.Content.NPCs.Geode;
using Wispbound.Content.NPCs.Guardians;
using Wispbound.Content.NPCs.Jungle.Prism;

namespace Wispbound.Common.Systems;

// Drops elemental gem ore from subterranean/geode/granite/marble enemies and boss bags, plus any of the 7 gems.
public class ElementalGemDrops : GlobalNPC
{
	private static readonly HashSet<int> CavernMobs = [
		NPCID.GraniteGolem, NPCID.GraniteFlyer, NPCID.GreekSkeleton, NPCID.Medusa,
		NPCID.Skeleton, NPCID.MotherSlime, NPCID.BlueJellyfish, NPCID.CaveBat,
	];

	public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot) {
		int ore = ModContent.ItemType<ElementalGemOre>();
		if (CavernMobs.Contains(npc.type)
			|| npc.type == ModContent.NPCType<PrismBat>()
			|| npc.type == ModContent.NPCType<Shardback>()) {
			npcLoot.Add(ItemDropRule.Common(ore, 4, 1, 3));
		}

		if (npc.type == ModContent.NPCType<MirePrism>()
			|| npc.type == ModContent.NPCType<Librarian>()
			|| npc.type == ModContent.NPCType<ChainedCustodian>()
			|| npc.type == ModContent.NPCType<HollowSovereign>()
			|| npc.type == ModContent.NPCType<ThresholdGuardian>()) {
			npcLoot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), ore, 1, 6, 12));
		}
	}
}

public class ElementalGemBagDrops : GlobalItem
{
	public override void ModifyItemLoot(Item item, ItemLoot itemLoot) {
		if (item.type == ModContent.ItemType<MireBag>()
			|| item.type == ModContent.ItemType<CustodianBag>()
			|| item.type == ModContent.ItemType<ThresholdBag>()
			|| item.type == ModContent.ItemType<HollowSovereignBag>()) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ElementalGemOre>(), 1, 8, 16));
			itemLoot.Add(ItemDropRule.OneFromOptions(1,
				GemTraits.ItemOf(0), GemTraits.ItemOf(1), GemTraits.ItemOf(2),
				GemTraits.ItemOf(3), GemTraits.ItemOf(4), GemTraits.ItemOf(5), GemTraits.ItemOf(6)));
		}
	}
}
