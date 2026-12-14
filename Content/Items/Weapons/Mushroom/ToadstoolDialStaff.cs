using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Mushroom;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.Items.Weapons.Mushroom;

public class ToadstoolDialStaff : MinionStaff
{
	public override Mark Mark => Mark.Spore;
	protected override int BuffType => ModContent.BuffType<RingSpriteBuff>();
	protected override int MinionType => ModContent.ProjectileType<RingSprite>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.width = Item.height = 42;
		Item.damage = 12;
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 80));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.GlowingMushroom, 30)
		.AddIngredient(ItemID.Bone, 8)
		.AddTile(TileID.Anvils)
		.Register();
}
