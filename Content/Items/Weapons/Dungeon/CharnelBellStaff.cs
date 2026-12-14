using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Dungeon;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Items.Weapons.Dungeon;

public class CharnelBellStaff : MinionStaff
{
	public override Mark Mark => Mark.Void;
	protected override int BuffType => ModContent.BuffType<MarrowHoundBuff>();
	protected override int MinionType => ModContent.ProjectileType<MarrowHound>();

	public override void SetDefaults() {
		base.SetDefaults();
		Item.width = Item.height = 42;
		Item.damage = 13;
		Item.knockBack = 2.5f;
		Item.SetShopValues(ItemRarityColor.Orange3, Item.sellPrice(silver: 85));
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Bone, 40)
		.AddTile(TileID.Anvils)
		.Register();
}
