using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Weapons;

/// <summary>A staff that summons one minion and the buff that keeps it. Each staff adds its damage, price and recipe.</summary>
public abstract class MinionStaff : ModItem, IMarkSource
{
	public abstract Mark Mark { get; }
	protected abstract int BuffType { get; }
	protected abstract int MinionType { get; }

	// Under the cursor unless the minion belongs beside its owner.
	protected virtual Vector2 SpawnPoint(Player player) {
		Vector2 point = Main.MouseWorld;
		player.LimitPointToPlayerReachableArea(ref point);
		return point;
	}

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.knockBack = 2f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.buffType = BuffType;
		Item.shoot = MinionType;
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => position = SpawnPoint(player);

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
		Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer == player.whoAmI) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
		}
		return false;
	}
}
