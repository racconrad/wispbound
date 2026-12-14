using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class BloomcapLauncher : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Spore;

		public override void SetDefaults() {
			Item.DefaultToRangedWeapon(ModContent.ProjectileType<SporePod>(), AmmoID.None, 28, 8f, true);
			Item.width = 40;
			Item.height = 24;
			Item.damage = 19;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item8;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 60);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SporeGland>(14)
				.AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
