using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Crimson;

namespace Wispbound.Content.Items.Weapons.Crimson;

public class LeechRevolver : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Item.width = 40;
		Item.height = 22;
		Item.DamageType = DamageClass.Ranged;
		Item.damage = 22;
		Item.knockBack = 3f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item11;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.useAmmo = AmmoID.Bullet;
		Item.shoot = ModContent.ProjectileType<VampiricRound>();
		Item.shootSpeed = 13.5f;
		Item.SetShopValues(ItemRarityColor.Green2, Item.sellPrice(silver: 55));
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type,
		ref int damage, ref float knockback) => type = ModContent.ProjectileType<VampiricRound>();

	public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.TissueSample, 6).AddTile(TileID.Anvils).Register();
}
