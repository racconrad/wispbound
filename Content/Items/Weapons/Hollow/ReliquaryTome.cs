using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hollow;

namespace Wispbound.Content.Items.Weapons.Hollow;

public class ReliquaryTome : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 32;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 30;
		Item.knockBack = 2f;
		Item.mana = 12;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item8;
		Item.noMelee = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<ReliquaryBolt>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<VoidEssence>(10)
		.AddIngredient(ItemID.Book).AddIngredient(ItemID.HellstoneBar, 4).AddTile(TileID.Anvils).Register();
}
