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
	public class ShardCaster : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Shard;

		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<ShardBurst>(), 9f, 26, 8);
			Item.width = 38;
			Item.height = 38;
			Item.damage = 12;
			Item.knockBack = 2f;
			Item.UseSound = SoundID.Item8;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI == Main.myPlayer) {
				for (int i = -1; i <= 1; i++)
					Projectile.NewProjectile(source, position, velocity.RotatedBy(MathHelper.ToRadians(8f * i)),
						type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			Recipe recipe = CreateRecipe().AddIngredient<PrismShard>(10);
			foreach (int gem in new[] { ItemID.Amethyst, ItemID.Topaz, ItemID.Sapphire, ItemID.Emerald, ItemID.Ruby, ItemID.Diamond })
				recipe.AddIngredient(gem, 2);
			recipe.AddTile(TileID.Anvils).Register();
		}
	}
}
