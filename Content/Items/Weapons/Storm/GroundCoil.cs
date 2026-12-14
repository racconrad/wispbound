using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Content.Items.Weapons.Storm;

public class GroundCoil : ModItem, IMarkSource
{
	private const float MinReach = 160f;
	private const float ChargedReach = 440f;
	private const float ChargedDamage = 1.4f;
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 38;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 24;
		Item.knockBack = 3f;
		Item.mana = 12;
		Item.useTime = Item.useAnimation = 28;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item93;
		Item.noMelee = Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<GroundArc>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		float charge = player.GetModPlayer<GroundCoilPlayer>().Release();
		Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
		float reach = StormArc.Reach(position, direction, MinReach + ChargedReach * charge);
		Vector2 span = direction * reach;
		Projectile.NewProjectile(source, position + span / 2f, Vector2.Zero, type, (int)(damage * (1f + ChargedDamage * charge)),
			knockback * (1f + charge), player.whoAmI, span.X, span.Y);
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<StormShard>(10)
		.AddIngredient(ItemID.Wire, 30).AddIngredient(ItemID.Bone, 8).AddTile(TileID.Anvils).Register();
}
