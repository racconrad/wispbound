using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;
using Wispbound.Content.Items.Weapons.Guardians;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Items.Transmuted;

public class LunarFinchStaff : TransmutedItem
{
	public override void SetStaticDefaults() => ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;

	public override void SetDefaults() {
		Reshape(ItemID.BabyBirdStaff, 28);
		Item.buffType = ModContent.BuffType<LunarFinchBuff>();
		Item.shoot = ModContent.ProjectileType<LunarFinchMinion>();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		player.AddBuff(Item.buffType, 2);
		Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI)
			.originalDamage = Item.damage;
		return false;
	}
}

public class MoonTrinityStaff : TrinityStaff
{
	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 85;
		Item.shoot = ModContent.ProjectileType<MoonTrinityWisp>();
		Item.rare = ItemRarityID.Yellow;
	}

	public override void AddRecipes() { }
}
