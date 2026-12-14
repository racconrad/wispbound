using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Jungle;
using Wispbound.Content.Projectiles.Jungle;

namespace Wispbound.Content.Items.Weapons.Jungle;

public class KodamaColonyStaff : MinionStaff
{
	public override Mark Mark => Mark.Spore;
	protected override int BuffType => ModContent.BuffType<KodamaColonyBuff>();
	protected override int MinionType => ModContent.ProjectileType<KodamaSprite>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.damage = 10;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Vine, 3).AddIngredient(ItemID.JungleSpores, 12).AddTile(TileID.Anvils).Register();
}
