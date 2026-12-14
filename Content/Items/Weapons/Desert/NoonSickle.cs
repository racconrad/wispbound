using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Desert;
using Wispbound.Content.Projectiles.Desert;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Weapons.Desert;

public class NoonSickle : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.width = Item.height = 44;
		Item.DamageType = DamageClass.Melee;
		Item.damage = 17;
		Item.knockBack = 4.5f;
		Item.useTime = Item.useAnimation = 20;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<HeatShimmerWave>();
		Item.shootSpeed = 10f;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 60);
	}

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
		damage *= DesertSun.NoonDamageMultiplier();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (!DesertSun.IsNoonWindow() || player.whoAmI != Main.myPlayer)
			return false;

		int waveDamage = Math.Max(1, (int)(damage * 0.65f));
		Projectile.NewProjectile(source, position, velocity, type, waveDamage, knockback * 0.6f, player.whoAmI);
		return false;
	}

	public override void MeleeEffects(Player player, Rectangle hitbox) {
		if (!DesertSun.IsNoonWindow() || !Main.rand.NextBool(2))
			return;
		VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(hitbox), new Vector2(player.direction * 1.5f, -0.5f),
			DustID.TintableDustLighted, VfxPalette.For(this), 0.9f);
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 5).AddIngredient(bar, 6)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
