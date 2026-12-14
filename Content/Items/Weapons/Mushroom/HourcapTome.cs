using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.Items.Weapons.Mushroom;

public class HourcapTome : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = 32;
		Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 24;
		Item.mana = 12;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item8;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<ChronoSporeOrb>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			Vector2 goal = Main.MouseWorld;
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, goal.X, goal.Y);
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.GlowingMushroom, 30)
		.AddIngredient(ItemID.Book, 1)
		.AddTile(TileID.Anvils)
		.Register();
}
