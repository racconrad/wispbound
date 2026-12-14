using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Weapons
{
	public class WispiteSword : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 40;
			Item.damage = 28;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5f;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.value = Item.sellPrice(silver: 70);
			Item.rare = ItemRarityID.Green;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispiteBar>(12).AddTile(TileID.Anvils).Register();
		}
	}
}
