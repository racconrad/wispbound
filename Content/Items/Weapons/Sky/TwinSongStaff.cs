using Wispbound.Content.Items.Sky;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Weapons.Sky;

public class TwinSongStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 42;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 42;
		Item.mana = 10;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.buffType = ModContent.BuffType<SongbirdDuoBuff>();
		Item.shoot = ModContent.ProjectileType<SongbirdDuo>();
		Item.SetShopValues(ItemRarityColor.LightRed4, Item.sellPrice(gold: 2));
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
		.AddIngredient<ChoralPlume>(10)
		.AddIngredient(ItemID.Feather, 12)
		.AddIngredient(ItemID.SunplateBlock, 10)
		.AddTile(TileID.Anvils)
		.Register();
}
