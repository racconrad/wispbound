using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs;
using Wispbound.Content.Items.Placeable;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class CloudCaller : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 15;
			Item.knockBack = 1f;
			Item.mana = 12;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.UseSound = SoundID.Item44;
			Item.buffType = ModContent.BuffType<StormCloudBuff>();
			Item.shoot = ModContent.ProjectileType<StormCloud>();
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI == Main.myPlayer) {
				player.AddBuff(Item.buffType, 2);
				Projectile.NewProjectileDirect(source, player.Center - new Vector2(0f, 100f), Vector2.Zero,
					type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormShard>(14).AddIngredient(ItemID.Cloud, 15)
				.AddIngredient(ItemID.Glass, 10).AddTile(TileID.SkyMill).Register();
		}
	}
}
