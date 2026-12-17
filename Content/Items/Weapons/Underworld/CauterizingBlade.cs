using Wispbound.Content.Projectiles.Underworld;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Weapons.Underworld;

public class CauterizingBlade : ModItem, IMarkSource
{
	private const int ComboWindow = 90;
	private const int HeatTicks = 180;
	private int step;
	private int heat;
	private ulong lastCut;
	private ulong heatUntil;

	public Mark Mark => Mark.Static;
	public int Heat => Main.GameUpdateCount < heatUntil ? heat : 0;

	public void AddHeat() {
		heat = Math.Min(3, Heat + 1);
		heatUntil = Main.GameUpdateCount + HeatTicks;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 52;
		Item.damage = 38;
		Item.knockBack = 6f;
		Item.DamageType = DamageClass.Melee;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 30;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.noMelee = Item.noUseGraphic = true;
		Item.shoot = ModContent.ProjectileType<CauterSwing>();
		Item.shootSpeed = 1f;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 1);
	}

	// Down, back up, then the overhead slam; pausing starts the combo again.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (Main.GameUpdateCount - lastCut > ComboWindow) step = 0;
		lastCut = Main.GameUpdateCount;
		player.ChangeDir(velocity.X >= 0f ? 1 : -1);
		Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI,
			velocity.ToRotation(), player.itemAnimationMax * player.direction, step);
		step = (step + 1) % 3;
		return false;
	}

	public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 10)
		.AddIngredient(ItemID.HellstoneBar, 10).AddTile(TileID.Anvils).Register();
}
