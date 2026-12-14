using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class BogLash : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Spore;

		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BogLashWhip>(), 17, 2f, 4f, 30);
			Item.width = 38;
			Item.height = 34;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 60);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SporeGland>(17)
				.AddIngredient(ItemID.Cobweb, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
