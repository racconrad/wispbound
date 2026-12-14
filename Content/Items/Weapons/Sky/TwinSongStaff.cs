using Wispbound.Content.Items.Sky;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Sky;
using Wispbound.Content.Projectiles.Sky;

namespace Wispbound.Content.Items.Weapons.Sky;

public class TwinSongStaff : MinionStaff
{
	public override Mark Mark => Mark.Static;
	protected override int BuffType => ModContent.BuffType<SongbirdDuoBuff>();
	protected override int MinionType => ModContent.ProjectileType<SongbirdDuo>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.width = Item.height = 42;
		Item.damage = 42;
		Item.SetShopValues(ItemRarityColor.LightRed4, Item.sellPrice(gold: 2));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient<ChoralPlume>(10)
		.AddIngredient(ItemID.Feather, 12)
		.AddIngredient(ItemID.SunplateBlock, 10)
		.AddTile(TileID.Anvils)
		.Register();
}
