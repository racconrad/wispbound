using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Content.Items.Weapons.Storm;

public class LightningRod : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 22;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 19;
		Item.knockBack = 2f;
		Item.useTime = Item.useAnimation = 18;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item11;
		Item.noMelee = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<LightningRodShot>();
		Item.shootSpeed = 17f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<StormShard>(10)
		.AddIngredient(ItemID.MeteoriteBar, 10).AddTile(TileID.Anvils).Register();
}
