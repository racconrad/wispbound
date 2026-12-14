using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Wispite;

namespace Wispbound.Content.Items.Weapons
{
	public class BeadWhip : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BeadWhipLash>(), 25, 2f, 4f, 30);
			Item.width = 40;
			Item.height = 34;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(12).AddIngredient(ItemID.Silk, 10).AddTile(TileID.Anvils).Register();
	}
}
