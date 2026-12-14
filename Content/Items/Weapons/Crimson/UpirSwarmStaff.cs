using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Crimson;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.Items.Weapons.Crimson;

public class UpirSwarmStaff : MinionStaff
{
	public override Mark Mark => Mark.Haunt;
	protected override int BuffType => ModContent.BuffType<UpirSwarmBuff>();
	protected override int MinionType => ModContent.ProjectileType<UpirBatling>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 10;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Vertebrae, 6).AddTile(TileID.Anvils).Register();
}
