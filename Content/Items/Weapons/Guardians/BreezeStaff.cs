using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

public class BreezeStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.DefaultToStaff(ModContent.ProjectileType<LeafDart>(), 8f, 26, 9);
		Item.width = Item.height = 40;
		Item.SetWeaponValues(16, 3f);
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
		Item.UseSound = SoundID.Item8;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.3f), type, damage, knockback, player.whoAmI);
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient(ItemID.Wood, 50)
		.AddRecipeGroup("Wispbound:GoldOrPlatinumBar", 8)
		.AddTile(TileID.Anvils).Register();
}
