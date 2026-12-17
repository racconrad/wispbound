using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Ocean;
using Wispbound.Content.Projectiles.Ocean;

namespace Wispbound.Content.Items.Weapons.Ocean;

public class DrownedSailorBell : MinionStaff
{
	public override Mark Mark => Mark.Static;
	protected override int BuffType => ModContent.BuffType<DrownedSailorBuff>();
	protected override int MinionType => ModContent.ProjectileType<DrownedSailor>();

	public override void SetDefaults() {
		base.SetDefaults();
		(Item.width, Item.height) = (20, 32);
		Item.damage = 9;
		Item.knockBack = 2.5f;
		Item.UseSound = SoundID.Item35;
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 45));
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Coral, 8)
		.AddRecipeGroup(RecipeGroupID.IronBar, 6).AddIngredient(ItemID.Seashell, 4).AddTile(TileID.Anvils).Register();
}
