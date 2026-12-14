using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hollow;

namespace Wispbound.Content.Items.Weapons.Hollow;

public class NestedCrossbow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 44;
		Item.height = 32;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 30;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 21;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<NestedBolt>();
		Item.shootSpeed = 14f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

	public override void ModifyShootStats(Player player, ref Vector2 position,
		ref Vector2 velocity, ref int type, ref int damage, ref float knockback) => type = Item.shoot;

	public override void AddRecipes() => CreateRecipe().AddIngredient<VoidEssence>(14)
		.AddIngredient(ItemID.HellstoneBar, 8).AddTile(TileID.Anvils).Register();
}
