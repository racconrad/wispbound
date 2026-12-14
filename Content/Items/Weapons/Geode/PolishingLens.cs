using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Geode;

namespace Wispbound.Content.Items.Weapons.Geode;

public class PolishingLens : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = Item.height = 34;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 28;
		Item.knockBack = 1.5f;
		Item.mana = 8;
		Item.useTime = Item.useAnimation = LensBeam.HitInterval;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item13;
		Item.noMelee = Item.channel = true;
		Item.shoot = ModContent.ProjectileType<LensBeam>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

	public override void AddRecipes() => CreateRecipe().AddIngredient<PrismShard>(14)
		.AddIngredient(ItemID.BeeWax, 4).AddTile(TileID.Anvils).Register();
}
