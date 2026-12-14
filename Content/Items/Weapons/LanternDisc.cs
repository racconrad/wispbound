using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	// Thrown disc that flies out and comes back, crafted from what the Lanternist leaves behind.
	public class LanternDisc : ModItem, IMarkSource
	{
		private const int MaxOut = 2;

		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = Item.height = 40;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.damage = 28;
			Item.knockBack = 5f;
			Item.useTime = Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<LanternDiscProj>();
			Item.shootSpeed = 12f;
			Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(gold: 3));
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < MaxOut;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SpiritEssence>(12).AddIngredient<WispCore>(8)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
