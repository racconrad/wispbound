using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.Items.Weapons.Ocean;

public class TetheredHarpoon : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 20;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 24;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 28;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item10;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<HarpoonHead>();
		Item.shootSpeed = 16f;
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 45));
	}

	public override bool CanUseItem(Player player) =>
		player.ownedProjectileCounts[ModContent.ProjectileType<HarpoonHead>()] < 1;

	public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.SharkFin, 3)
		.AddRecipeGroup(RecipeGroupID.IronBar, 8).AddIngredient(ItemID.Coral, 4).AddTile(TileID.Anvils).Register();
}
