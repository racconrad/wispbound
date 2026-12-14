using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Guardians;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Guardians;

namespace Wispbound.Content.Items.Weapons.Guardians;

// Calls one will-o'-wisp that takes three minion slots and wields the three elements.
public class TrinityStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetStaticDefaults() {
		Item.staff[Type] = true;
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		ItemID.Sets.StaffMinionSlotsRequired[Type] = 3;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.SetWeaponValues(15, 2f);
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<TrinityWisp>();
		Item.buffType = ModContent.BuffType<TrinityBuff>();
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 3);
		Item.UseSound = SoundID.Item44;
	}

	public override bool CanUseItem(Player player) => player.maxMinions >= 3;

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		player.AddBuff(Item.buffType, 2);
		int index = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
		Main.projectile[index].originalDamage = Item.damage;
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<ForestWill>(2).AddIngredient<OceanWill>(2)
		.AddIngredient<DesertWill>(2).AddIngredient(ItemID.FallenStar, 15)
		.AddRecipeGroup("Wispbound:EvilBar", 10).AddTile(TileID.Anvils).Register();
}
