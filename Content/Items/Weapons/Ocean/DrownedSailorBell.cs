using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Ocean;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.Items.Weapons.Ocean;

public class DrownedSailorBell : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 32;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 9;
		Item.knockBack = 2.5f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item35;
		Item.noMelee = true;
		Item.buffType = ModContent.BuffType<DrownedSailorBuff>();
		Item.shoot = ModContent.ProjectileType<DrownedSailor>();
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 45));
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) {
		position = Main.MouseWorld;
		player.LimitPointToPlayerReachableArea(ref position);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Coral, 8)
		.AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Seashell, 4).AddTile(TileID.Anvils).Register();
}
