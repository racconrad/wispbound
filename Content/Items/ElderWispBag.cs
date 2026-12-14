using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Accessories;
using Wispbound.Content.Items.Weapons;
using Wispbound.Content.NPCs.Boss;

namespace Wispbound.Content.Items
{
	public class ElderWispBag : ModItem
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
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<WispCore>(), 1, 12, 18));
			itemLoot.Add(ItemDropRule.OneFromOptions(1, ModContent.ItemType<MoonhoundBlade>(),
				ModContent.ItemType<WhisperBow>(), ModContent.ItemType<WispLanternStaff>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritCharm>()));
			itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpiritEssence>(), 1, 10, 16));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(ModContent.NPCType<ElderWisp>()));
		}
	}
}
