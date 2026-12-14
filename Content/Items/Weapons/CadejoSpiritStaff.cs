using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Calls a spectral hound that ignores walls: hits enemies sealed behind blocks.
	public class CadejoSpiritStaff : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<CadejoSpirit>(), 14f, 38, 14);
			Item.width = 44;
			Item.height = 42;
			Item.UseSound = SoundID.Item44;
			Item.SetWeaponValues(26, 5f);
			Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(gold: 1));
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SpiritEssence>(16)
				.AddRecipeGroup(RecipeGroupID.IronBar, 8)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
