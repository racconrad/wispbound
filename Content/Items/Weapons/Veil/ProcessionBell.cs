using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Veil;

namespace Wispbound.Content.Items.Weapons.Veil
{
	public class ProcessionBell : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 38;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 32;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.DamageType = DamageClass.Magic;
			Item.damage = 20;
			Item.mana = 10;
			Item.knockBack = 2f;
			Item.UseSound = SoundID.Item35;
			Item.shoot = ModContent.ProjectileType<ProcessionWave>();
			Item.shootSpeed = 1f;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 55);
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
			ref int type, ref int damage, ref float knockback) {
			position = player.MountedCenter;
			velocity = Vector2.Zero;
		}

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
				CreateRecipe().AddIngredient<VeilShard>(12).AddIngredient(bar, 3).AddIngredient(ItemID.FallenStar, 3)
					.AddTile(TileID.Anvils).Register();
			}
		}
	}
}
