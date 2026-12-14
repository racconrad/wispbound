using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs;
using Wispbound.Content.Items.Placeable;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons
{
	public class CloudCaller : MinionStaff
	{
		public override Mark Mark => Mark.Static;
		protected override int BuffType => ModContent.BuffType<StormCloudBuff>();
		protected override int MinionType => ModContent.ProjectileType<StormCloud>();
		protected override Vector2 SpawnPoint(Player player) => player.Center - new Vector2(0f, 100f);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.width = 34;
			Item.height = 34;
			Item.damage = 15;
			Item.knockBack = 1f;
			Item.mana = 12;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormShard>(14).AddIngredient(ItemID.Cloud, 15)
				.AddIngredient(ItemID.Glass, 10).AddTile(TileID.SkyMill).Register();
		}
	}
}
