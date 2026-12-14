using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Placeable;

namespace Wispbound.Content.Items
{
	public class WispiteBar : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 10);
			Item.rare = ItemRarityID.Blue;
		}

		public override void AddRecipes() {
			// Wispite is silver steeped in the Lanternist's spirit essence; there is no ore of its own.
			foreach (int silver in new[] { ItemID.SilverBar, ItemID.TungstenBar })
				CreateRecipe(4).AddIngredient(silver, 2).AddIngredient<SpiritEssence>().AddTile(TileID.Furnaces).Register();
		}
	}
}
