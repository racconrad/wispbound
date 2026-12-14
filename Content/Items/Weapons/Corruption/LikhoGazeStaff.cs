using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Corruption;
using Wispbound.Content.Projectiles.Corruption;

namespace Wispbound.Content.Items.Weapons.Corruption;

public class LikhoGazeStaff : MinionStaff
{
	public override Mark Mark => Mark.Void;
	protected override int BuffType => ModContent.BuffType<LikhoFamiliarBuff>();
	protected override int MinionType => ModContent.ProjectileType<LikhoFamiliar>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 14;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.RottenChunk, 6).AddTile(TileID.Anvils).Register();
}
