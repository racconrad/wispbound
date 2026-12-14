using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Items.Weapons.Dungeon;

public class RibcageRepeater : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 24;
		Item.height = 48;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 26;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item5;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Arrow;
		Item.shoot = ModContent.ProjectileType<MarrowBolt>();
		Item.shootSpeed = 12f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(silver: 85);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<MarrowBolt>();

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.Bone, 40)
		.AddTile(TileID.Anvils)
		.Register();
}
