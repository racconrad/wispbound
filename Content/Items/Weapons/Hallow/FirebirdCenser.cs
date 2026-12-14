using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.Items.Weapons.Hallow;

public class FirebirdCenser : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = Item.height = 36;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 38;
		Item.mana = 11;
		Item.knockBack = 4f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item43;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<PlumeSpark>();
		Item.shootSpeed = 11f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2, silver: 50);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f);
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, MathHelper.Pi);
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.CrystalShard, 10)
		.AddIngredient(ItemID.SoulofLight, 16)
		.AddTile(TileID.Anvils)
		.Register();
}
