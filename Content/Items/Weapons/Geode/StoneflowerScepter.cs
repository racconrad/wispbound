using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Geode;
using Wispbound.Content.Projectiles.Geode;

namespace Wispbound.Content.Items.Weapons.Geode;

public class StoneflowerScepter : ModItem, IMarkSource
{
	public Mark Mark => Mark.Shard;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		ItemID.Sets.StaffMinionSlotsRequired[Type] = 0.5f;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 15;
		Item.knockBack = 2f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 36;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<StoneflowerPetal>();
		Item.buffType = ModContent.BuffType<StoneflowerBuff>();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		player.AddBuff(Item.buffType, 2);
		player.SpawnMinionOnCursor(source, player.whoAmI, type, Item.damage, knockback);
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient<PrismShard>(12)
		.AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.Anvils).Register();
}
