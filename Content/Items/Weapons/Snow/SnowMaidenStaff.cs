using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Snow;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Items.Weapons.Snow;

public class SnowMaidenStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 11;
		Item.knockBack = 2f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.buffType = ModContent.BuffType<SnowMaidenBuff>();
		Item.shoot = ModContent.ProjectileType<SpectralFae>();
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 40));
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) {
		// The fairy appears beside its owner, not under the cursor.
		position = player.Center;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
		}
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.IceBlock, 30)
		.AddIngredient(ItemID.Silk, 3).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
}
