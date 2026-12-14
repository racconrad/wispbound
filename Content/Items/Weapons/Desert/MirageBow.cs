using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Desert;

namespace Wispbound.Content.Items.Weapons.Desert;

public class MirageBow : ModItem, IMarkSource
{
	private const float MirageOffsetX = 80f;

	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Item.DefaultToBow(26, 8.5f, true);
		Item.width = 24;
		Item.height = 46;
		Item.damage = 12;
		Item.knockBack = 1.5f;
		Item.UseSound = SoundID.Item5;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (player.whoAmI != Main.myPlayer)
			return false;

		Vector2 aimDir = velocity.SafeNormalize(new Vector2(player.direction, 0f));
		Vector2 target = Main.MouseWorld;
		if (Vector2.DistanceSquared(target, player.Center) < 96f * 96f)
			target = player.Center + aimDir * 240f;

		float speed = velocity.Length();
		int mirageDamage = Math.Max(1, (int)(damage * 0.4f));
		foreach (float offset in new[] { -MirageOffsetX, MirageOffsetX }) {
			Vector2 miragePos = position + new Vector2(offset, 0f);
			Vector2 mirageVel = (target - miragePos).SafeNormalize(aimDir) * speed;
			Projectile arrow = Projectile.NewProjectileDirect(source, miragePos, mirageVel, type,
				mirageDamage, knockback * 0.5f, player.whoAmI);
			arrow.noDropItem = true;
			arrow.GetGlobalProjectile<MirageArrows>().Mirage = true;
			arrow.netUpdate = true;
		}
		return true;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.DemoniteBar, ItemID.CrimtaneBar }) {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 5).AddIngredient(bar, 6)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
