using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Hallow;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.Items.Weapons.Hallow;

public class ZharPerchStaff : MinionStaff
{
	public override Mark Mark => Mark.Shard;
	protected override int BuffType => ModContent.BuffType<ZharChickBuff>();
	protected override int MinionType => ModContent.ProjectileType<ZharChick>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.width = Item.height = 42;
		Item.damage = 24;
		Item.knockBack = 2.5f;
		Item.SetShopValues(ItemRarityColor.LightRed4, Item.sellPrice(gold: 2, silver: 50));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.PixieDust, 10)
		.AddIngredient(ItemID.SoulofLight, 14)
		.AddTile(TileID.Anvils)
		.Register();
}
