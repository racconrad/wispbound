using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Sword whose every swing throws a crescent of spirit light that cuts through enemies and walls.
	public class MoonhoundBlade : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.autoReuse = true;
			Item.DamageType = DamageClass.Melee;
			Item.damage = 22;
			Item.knockBack = 5.5f;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<CrescentWave>();
			Item.shootSpeed = 9f;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 3));
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI == Main.myPlayer) {
				Projectile.NewProjectile(source, position, velocity, type, System.Math.Max(1, (int)(damage * 0.75f)), knockback, player.whoAmI);
			}
			return false;
		}
	}
}
