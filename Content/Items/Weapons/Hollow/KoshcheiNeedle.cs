using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hollow;

namespace Wispbound.Content.Items.Weapons.Hollow;

public class KoshcheiNeedle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 21;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 14;
		Item.useStyle = ItemUseStyleID.Rapier;
		Item.UseSound = SoundID.Item1;
		Item.noMelee = Item.noUseGraphic = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<NeedleStab>();
		Item.shootSpeed = 2.1f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<VoidEssence>(12)
		.AddIngredient(ItemID.HellstoneBar, 6).AddTile(TileID.Anvils).Register();
}
