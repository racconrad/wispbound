using Wispbound.Content.Items.Sky;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Weapons.Sky;

public class ChoraleLyre : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 52;
		Item.mana = 10;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 23;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item26;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<ChoraleWave>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			Vector2 focus = Main.MouseWorld;
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, focus.X, focus.Y);
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient<ChoralPlume>(10)
		.AddIngredient(ItemID.Feather, 12)
		.AddIngredient(ItemID.FallenStar, 8)
		.AddTile(TileID.Anvils)
		.Register();
}
