using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Snow;
using Wispbound.Content.Projectiles.Snow;

namespace Wispbound.Content.Items.Weapons.Snow;

public class SnowMaidenStaff : MinionStaff
{
	public override Mark Mark => Mark.Haunt;
	protected override int BuffType => ModContent.BuffType<SnowMaidenBuff>();
	protected override int MinionType => ModContent.ProjectileType<SpectralFae>();
	protected override Vector2 SpawnPoint(Player player) => player.Center;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 11;
		Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 40));
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.IceBlock, 30)
		.AddIngredient(ItemID.Silk, 3).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
}
