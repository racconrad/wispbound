using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Items.Placeable;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class FacetYoyo : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Shard;

		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 12;
			ItemID.Sets.GamepadSmartQuickReach[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 26;
			Item.damage = 19;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.knockBack = 2.5f;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = Item.useAnimation = 25;
			Item.channel = true;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<FacetYoyoProj>();
			Item.shootSpeed = 16f;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(8).AddIngredient(ItemID.Amethyst, 10)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
