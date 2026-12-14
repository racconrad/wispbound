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
	// Crowd control: opens a rift at the cursor that drags enemies into its damaging core.
	public class SpiritRiftScepter : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		private const float MaxRange = 640f;

		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<SpiritRift>(), 0f, 36, 16);
			Item.width = 42;
			Item.height = 42;
			Item.UseSound = SoundID.Item117;
			Item.SetWeaponValues(16, 0f);
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 2));
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.whoAmI != Main.myPlayer) {
				return false;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.type == type) {
					p.Kill();
				}
			}

			Vector2 offset = Main.MouseWorld - player.Center;
			if (offset.Length() > MaxRange) {
				offset = offset.SafeNormalize(Vector2.Zero) * MaxRange;
			}

			Projectile.NewProjectile(source, player.Center + offset, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SpiritEssence>(20)
				.AddIngredient(ItemID.MeteoriteBar, 10)
				.AddIngredient(ItemID.FallenStar, 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
