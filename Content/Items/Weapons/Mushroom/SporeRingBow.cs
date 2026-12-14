using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Mushroom;

namespace Wispbound.Content.Items.Weapons.Mushroom;

public class SporeRingBow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Item.width = 26;
		Item.height = 54;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 23;
		Item.knockBack = 2.5f;
		Item.useTime = Item.useAnimation = 24;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<RingSporeArrow>();
		Item.shootSpeed = 11.5f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 80);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<RingSporeArrow>();

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.GlowingMushroom, 30)
		.AddIngredient(ItemID.Bone, 8)
		.AddTile(TileID.Anvils)
		.Register();
}
