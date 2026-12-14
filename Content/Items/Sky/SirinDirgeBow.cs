using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class SirinDirgeBow : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 52;
			Item.damage = 64;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3.5f;
			Item.value = Item.sellPrice(gold: 2, silver: 50);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 10.5f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly)
				type = ModContent.ProjectileType<SirinArrowProj>();
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ChoralPlume>(12)
				.AddIngredient<StormShard>(8)
				.AddIngredient(ItemID.DemoniteBar, 6)
				.AddTile(TileID.Anvils)
				.Register();
			CreateRecipe()
				.AddIngredient<ChoralPlume>(12)
				.AddIngredient<StormShard>(8)
				.AddIngredient(ItemID.CrimtaneBar, 6)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
