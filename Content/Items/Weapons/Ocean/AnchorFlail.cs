using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.Items.Weapons.Ocean;

public class AnchorFlail : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 38;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 22;
		Item.knockBack = 6.5f;
		Item.useTime = Item.useAnimation = 38;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item1;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.channel = true;
		Item.shoot = ModContent.ProjectileType<AnchorFlailProj>();
		Item.shootSpeed = 13.5f;
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 45));
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.SharkFin, 3)
		.AddRecipeGroup(RecipeGroupID.IronBar, 10).AddIngredient(ItemID.Chain, 6).AddTile(TileID.Anvils).Register();
}
