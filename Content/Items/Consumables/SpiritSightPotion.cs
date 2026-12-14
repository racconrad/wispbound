using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Items.Consumables
{
	public class SpiritSightPotion : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 20;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.consumable = true;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 20);
			Item.buffType = ModContent.BuffType<SpiritSightBuff>();
			Item.buffTime = 8 * 60 * 60;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SpiritEssence>()
				.AddIngredient(ItemID.Daybloom)
				.AddIngredient(ItemID.BottledWater)
				.AddTile(TileID.Bottles)
				.Register();
		}
	}
}
