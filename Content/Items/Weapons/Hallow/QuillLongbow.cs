using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Hallow;

namespace Wispbound.Content.Items.Weapons.Hallow;

public class QuillLongbow : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 48;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 44;
		Item.knockBack = 3.5f;
		Item.useTime = Item.useAnimation = 23;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<QuillArrow>();
		Item.shootSpeed = 13f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 2, silver: 50);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<QuillArrow>();

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.SoulofLight, 8)
		.AddIngredient(ItemID.CrystalShard, 10)
		.AddIngredient(ItemID.Pearlwood, 12)
		.AddTile(TileID.Anvils)
		.Register();
}
