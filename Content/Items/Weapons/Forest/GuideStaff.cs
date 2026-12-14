using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Forest;
using Wispbound.Content.Projectiles.Forest;

namespace Wispbound.Content.Items.Weapons.Forest;

public class GuideStaff : MinionStaff
{
	public override Mark Mark => Mark.Haunt;
	protected override int BuffType => ModContent.BuffType<GuideBuff>();
	protected override int MinionType => ModContent.ProjectileType<LanternBearer>();
	protected override Vector2 SpawnPoint(Player player) => player.MountedCenter;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.damage = 9;
		Item.knockBack = 1f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient<SpiritEssence>(10).AddIngredient(bar, 5)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
