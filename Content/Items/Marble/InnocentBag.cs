using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Marble.Innocent;

namespace Wispbound.Content.Items.Marble;

public class InnocentBag : ModItem
{
	public override void SetStaticDefaults() {
		ItemID.Sets.BossBag[Type] = true;
		Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults() {
		Item.width = 56;
		Item.height = 64;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.rare = ItemRarityID.Expert;
		Item.expert = true;
	}

	public override bool CanRightClick() => true;

	public override void ModifyItemLoot(ItemLoot itemLoot) {
		itemLoot.Add(ItemDropRule.OneFromOptions(1, InnocentLoot.Weapons()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<InnocentHeart>()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<VeiledGaze>(), 3));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<LaurelHalo>(), 4));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<InnocentMask>(), 7));
		itemLoot.Add(ItemDropRule.Common(ItemID.SoulofLight, 1, 15, 25));
		itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<LastInnocent>()));
	}
}

public static class InnocentLoot
{
	public static int[] Weapons() => [ModContent.ItemType<GuardianSpear>(), ModContent.ItemType<AthenaVeil>(),
		ModContent.ItemType<GorgonLock>(), ModContent.ItemType<MarbleLament>()];
}
