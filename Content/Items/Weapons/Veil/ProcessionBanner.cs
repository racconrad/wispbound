using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Veil;
using Wispbound.Content.Projectiles.Veil;

namespace Wispbound.Content.Items.Weapons.Veil
{
	public class ProcessionBanner : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = Item.useAnimation = 36;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.damage = 16;
			Item.mana = 10;
			Item.knockBack = 2f;
			Item.UseSound = SoundID.Item44;
			Item.buffType = ModContent.BuffType<ProcessionBuff>();
			Item.shoot = ModContent.ProjectileType<ProcessionMarcher>();
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 60);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback) {
			if (Main.myPlayer != player.whoAmI)
				return false;

			float order = 0f;
			foreach (Projectile other in Main.ActiveProjectiles) {
				if (other.owner == player.whoAmI && other.type == type)
					order = System.Math.Max(order, other.ai[2] + 1f);
			}
			player.AddBuff(Item.buffType, 2);
			Vector2 start = player.Bottom - new Vector2(0f, ProcessionMarcher.Height / 2f);
			Projectile.NewProjectileDirect(source, start, Vector2.Zero, type, damage, knockback,
				player.whoAmI, ai2: order).originalDamage = Item.damage;
			return false;
		}

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
				CreateRecipe().AddIngredient<VeilShard>(12).AddIngredient(bar, 3).AddIngredient(ItemID.Silk, 6)
					.AddTile(TileID.Anvils).Register();
			}
		}
	}
}
