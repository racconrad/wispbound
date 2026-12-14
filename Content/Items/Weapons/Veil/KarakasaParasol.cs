using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Veil;

namespace Wispbound.Content.Items.Weapons.Veil
{
	public class KarakasaParasol : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = Item.useAnimation = 18;
			Item.DamageType = DamageClass.Melee;
			Item.damage = 16;
			Item.knockBack = 5f;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<KarakasaGuard>();
			Item.shootSpeed = 1f;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 55);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			bool opening = player.altFunctionUse == 2;
			Item.noMelee = Item.noUseGraphic = opening;
			Item.useTime = Item.useAnimation = opening ? KarakasaGuard.OpenTicks : 18;
			Item.UseSound = opening ? WeaponAudio.HauntCast : WeaponAudio.HauntSwing;
			return !opening || player.ownedProjectileCounts[Item.shoot] == 0;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2 && Main.myPlayer == player.whoAmI) {
				int facing = velocity.X == 0f ? player.direction : System.Math.Sign(velocity.X);
				Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, 0, 0f,
					player.whoAmI, ai1: facing);
			}
			return false;
		}

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
				CreateRecipe().AddIngredient<VeilShard>(10).AddIngredient(bar, 5)
					.AddTile(TileID.Anvils).Register();
			}
		}
	}
}
