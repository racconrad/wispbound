using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Sky
{
	public class AlkonostHarp : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 40;
			Item.damage = 64;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 7;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 2, silver: 50);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item35 with { Pitch = 0.25f };
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<AlkonostNoteProj>();
			Item.shootSpeed = 8.5f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ChoralPlume>(12)
				.AddIngredient<StormShard>(8)
				.AddIngredient(ItemID.GoldBar, 6)
				.AddTile(TileID.Anvils)
				.Register();
			CreateRecipe()
				.AddIngredient<ChoralPlume>(12)
				.AddIngredient<StormShard>(8)
				.AddIngredient(ItemID.PlatinumBar, 6)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
