using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Items.Weapons.Snow;

public class YukiBreath : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = 32;
		Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 6;
		Item.knockBack = 0.5f;
		Item.mana = 2;
		Item.useTime = Item.useAnimation = 8;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item34;
		Item.noMelee = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<YukiPuff>();
		Item.shootSpeed = 8f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 40);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => velocity = velocity.RotatedByRandom(0.3f);

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.IceBlock, 30)
		.AddIngredient(ItemID.FallenStar, 3).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
}
