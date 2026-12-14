using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Wispite;

namespace Wispbound.Content.Items.Weapons
{
	public class VowBow : ModItem, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 36;
			Item.damage = 30;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 2f;
			Item.useTime = Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.autoReuse = true;
			Item.UseSound = SoundID.Item5;
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 8f;
			Item.useAmmo = AmmoID.Arrow;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Orange;
		}

		public override void ModifyShootStats(Player player, ref Microsoft.Xna.Framework.Vector2 position,
			ref Microsoft.Xna.Framework.Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.WoodenArrowFriendly) type = ModContent.ProjectileType<VowArrow>();
		}

		public override void AddRecipes() =>
			CreateRecipe().AddIngredient<WispiteBar>(10).AddIngredient(ItemID.MeteoriteBar, 8).AddTile(TileID.Anvils).Register();
	}
}
