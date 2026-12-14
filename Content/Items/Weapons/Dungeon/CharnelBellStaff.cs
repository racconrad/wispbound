using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Dungeon;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Items.Weapons.Dungeon;

public class CharnelBellStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 42;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 13;
		Item.mana = 10;
		Item.knockBack = 2.5f;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.buffType = ModContent.BuffType<MarrowHoundBuff>();
		Item.shoot = ModContent.ProjectileType<MarrowHound>();
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 85));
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

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Bone, 40)
		.AddTile(TileID.Anvils)
		.Register();
}
