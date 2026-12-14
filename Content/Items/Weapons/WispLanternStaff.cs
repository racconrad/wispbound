using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class WispLanternStaff : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.damage = 16;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.width = 42;
			Item.height = 42;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.UseSound = SoundID.Item44;
			Item.buffType = ModContent.BuffType<WispMinionBuff>();
			Item.shoot = ModContent.ProjectileType<WispMinion>();
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 3));
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI == Main.myPlayer) {
				player.AddBuff(Item.buffType, 2);
				Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			}
			return false;
		}
	}
}
