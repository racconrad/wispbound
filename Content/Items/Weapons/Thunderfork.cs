using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Placeable;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class Thunderfork : ModItem, IMarkSource
	{
		private int thrustCount;
		public Mark Mark => Mark.Static;

		public override void SetStaticDefaults() => ItemID.Sets.Spears[Type] = true;

		public override void SetDefaults() {
			Item.width = 38;
			Item.height = 38;
			Item.damage = 22;
			Item.knockBack = 4f;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<ThunderforkProj>();
			Item.shootSpeed = 4f;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI == Main.myPlayer) {
				thrustCount = (thrustCount + 1) % 3;
				Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI,
					thrustCount == 0 ? 1f : 0f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormShard>(10).AddIngredient(ItemID.Glass, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
