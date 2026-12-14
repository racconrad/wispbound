using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Veil;

namespace Wispbound.Content.Items.Weapons.Veil
{
	public class ChochinLantern : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 42;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = Item.useAnimation = 27;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.DamageType = DamageClass.Ranged;
			Item.damage = 18;
			Item.knockBack = 2f;
			Item.UseSound = SoundID.Item5;
			Item.shoot = ModContent.ProjectileType<ChochinShot>();
			Item.shootSpeed = 8f;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 55);
		}

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
				CreateRecipe().AddIngredient<VeilShard>(9).AddIngredient(bar, 5)
					.AddTile(TileID.Anvils).Register();
			}
		}
	}
}
