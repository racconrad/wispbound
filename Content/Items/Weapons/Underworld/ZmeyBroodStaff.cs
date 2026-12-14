using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Underworld;
using Wispbound.Content.Projectiles.Underworld;

namespace Wispbound.Content.Items.Weapons.Underworld;

public class ZmeyBroodStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;

	public override void SetDefaults() {
		Item.width = Item.height = 42;
		Item.damage = 19;
		Item.mana = 10;
		Item.knockBack = 1f;
		Item.DamageType = DamageClass.Summon;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 36;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<ZmeyBrood>();
		Item.buffType = ModContent.BuffType<ZmeyBroodBuff>();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool CanUseItem(Player player) {
		Projectile brood = FindBrood(player);
		if (brood == null) return player.maxMinions >= 1;
		float slots = 0f;
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == player.whoAmI && p.minion) slots += p.minionSlots;
		return brood.ai[0] < 3f && slots + 1f <= player.maxMinions;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (player.whoAmI != Main.myPlayer) return false;
		Projectile brood = FindBrood(player);
		if (brood != null) {
			brood.ai[0]++;
			brood.minionSlots = brood.ai[0];
			brood.netUpdate = true;
		} else {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
			Projectile.NewProjectileDirect(source, position, Vector2.Zero, type, damage, knockback,
				player.whoAmI, 1f).originalDamage = Item.damage;
		}
		player.AddBuff(Item.buffType, 2);
		return false;
	}

	private Projectile FindBrood(Player player) {
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == player.whoAmI && p.type == Item.shoot) return p;
		return null;
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.HellstoneBar, 14).AddTile(TileID.Anvils).Register();
}
