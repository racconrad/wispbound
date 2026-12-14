using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Items;

public class ThresholdBag : ModItem
{
	public override void SetStaticDefaults() {
		ItemID.Sets.BossBag[Type] = true;
		ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
		Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.maxStack = Item.CommonMaxStack;
		Item.consumable = true;
		Item.rare = ItemRarityID.Expert;
		Item.expert = true;
	}

	public override bool CanRightClick() => true;

	public override void ModifyItemLoot(ItemLoot itemLoot) {
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<BlessedLight>(), 1, 18, 24));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ThresholdCore>()));
		itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ThresholdHalo>()));
		itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<ThresholdGuardian>()));
	}
}
