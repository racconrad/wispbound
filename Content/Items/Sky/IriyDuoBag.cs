using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class IriyDuoBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = ItemRarityID.Expert;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<ChoralPlume>(), 1, 14, 22));
			itemLoot.Add(ItemDropRule.OneFromOptions(1,
				ModContent.ItemType<AlkonostHarp>(),
				ModContent.ItemType<SirinDirgeBow>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<TwinChoirCharm>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<StormShard>(), 1, 10, 16));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<Alkonost>()));
		}
	}
}
