using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Wispite;

namespace Wispbound.Content.Items.Wispite
{
	public class LanternHook : ModItem
	{
		public override void SetDefaults() {
			Item.CloneDefaults(ItemID.AmethystHook);
			Item.shoot = ModContent.ProjectileType<LanternHookHead>();
			Item.shootSpeed = 14f;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(10).AddIngredient(ItemID.Chain, 10).AddTile(TileID.Anvils).Register();
	}
}
