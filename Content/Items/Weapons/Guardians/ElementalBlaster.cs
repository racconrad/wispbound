using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

// Click for three orbs, hold to charge a beam. Every shot moves on to the next element.
public class ElementalBlaster : ModItem
{
	private int shots;

	public void Advance() => shots = (shots + 1) % 3;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 32;
		Item.DamageType = DamageClass.Ranged;
		Item.SetWeaponValues(20, 3f);
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useTime = Item.useAnimation = 10;
		Item.channel = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<BlasterHoldout>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 3);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, shots);
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient<OceanWill>(2)
		.AddIngredient<DesertWill>(2).AddIngredient(ItemID.FallenStar, 10)
		.AddRecipeGroup("Wispbound:EvilBar", 10).AddTile(TileID.Anvils).Register();
}
