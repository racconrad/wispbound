using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Caverns;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.Items.Weapons.Caverns;

public class KnockerCrewWhistle : MinionStaff
{
	public override Mark Mark => Mark.Shard;
	protected override int BuffType => ModContent.BuffType<KnockerCrewBuff>();
	protected override int MinionType => ModContent.ProjectileType<KnockerCrewMiner>();
	protected override Vector2 SpawnPoint(Player player) => player.Center;

	public override void SetDefaults() {
		base.SetDefaults();
		Item.width = 48;
		Item.height = 34;
		Item.damage = 11;
		Item.useStyle = ItemUseStyleID.HoldUp;
		Item.useTime = Item.useAnimation = 34;
		Item.knockBack = 1.5f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<SpiritEssence>(8)
		.AddRecipeGroup(RecipeGroupID.IronBar, 5).AddTile(TileID.Anvils).Register();
}
