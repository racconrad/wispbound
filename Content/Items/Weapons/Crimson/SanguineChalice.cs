using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.Items.Weapons.Crimson;

public class SanguineChalice : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 21;
		Item.knockBack = 3f;
		Item.mana = 9;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item21;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<BloodTitheBolt>();
		Item.shootSpeed = 10.5f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.TissueSample, 8).AddTile(TileID.Anvils).Register();
}
