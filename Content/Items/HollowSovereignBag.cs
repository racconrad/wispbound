using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Content.Items
{
	public class HollowSovereignBag : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = ItemRarityID.Expert;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<VoidReaver>(), ModContent.ItemType<DeepSong>(),
				ModContent.ItemType<HollowCrownBow>(), ModContent.ItemType<GauntletScepter>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidHeart>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<VoidEssence>(), 1, 16, 24));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<HollowSovereign>()));
		}
	}
}
