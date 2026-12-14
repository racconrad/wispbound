using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.Items.Weapons.Jungle;

public class SeedSpitter : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = 40;
		Item.height = 20;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 22;
		Item.knockBack = 2.5f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item63;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<VineBridgeSeed>();
		Item.shootSpeed = 12f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			float dist = Vector2.Distance(position, Main.MouseWorld);
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI,
				ai0: MathHelper.Clamp(dist, 48f, 400f));
		}
		return false;
	}

	public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.JungleSpores, 6)
		.AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.RichMahogany, 12).AddTile(TileID.Anvils).Register();
}
