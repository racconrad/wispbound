using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Light, cheap early wand: motes curve toward enemies and ricochet off walls.
	public class FaeMoteWand : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.DefaultToStaff(ModContent.ProjectileType<FaeMote>(), 9f, 24, 5);
			Item.width = 34;
			Item.height = 34;
			Item.UseSound = SoundID.Item8;
			Item.SetWeaponValues(14, 1.5f);
			Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 40));
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<SpiritEssence>(12)
				.AddIngredient(ItemID.FallenStar, 4)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
