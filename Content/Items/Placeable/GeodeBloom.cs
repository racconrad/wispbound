using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Tiles.Cave;

namespace Wispbound.Content.Items.Placeable
{
	// The geode stone's decorative use: a glowing flower grown from it.
	public class GeodeBloom : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 5;

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<GeodeBloomTile>());
			Item.width = 16;
			Item.height = 16;
			Item.value = Item.sellPrice(silver: 1);
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient(ItemID.StoneBlock, 5).AddIngredient(ItemID.Daybloom).AddTile(TileID.WorkBenches).Register();
	}
}
