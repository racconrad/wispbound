using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Items.Moon;

public class MoonOwlStaff : ModItem
{
	public override void SetStaticDefaults() => ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;

	public override void SetDefaults() {
		Item.width = Item.height = 36;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 52;
		Item.mana = 10;
		Item.knockBack = 2f;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 28;
		Item.noMelee = true;
		Item.UseSound = SoundID.Item44;
		Item.buffType = ModContent.BuffType<MoonOwlBuff>();
		Item.shoot = ModContent.ProjectileType<MoonOwlMinion>();
		Item.rare = ItemRarityID.LightPurple;
		Item.value = Item.sellPrice(gold: 5);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		player.AddBuff(Item.buffType, 2);
		Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI)
			.originalDamage = Item.damage;
		return false;
	}
}
