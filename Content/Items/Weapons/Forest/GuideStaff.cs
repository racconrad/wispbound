using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Forest;
using Wispbound.Content.Projectiles.Forest;

namespace Wispbound.Content.Items.Weapons.Forest;

public class GuideStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
	}

	public override void SetDefaults() {
		Item.DefaultToMagicWeapon(ModContent.ProjectileType<LanternBearer>(), 36, 0f, false);
		Item.DamageType = DamageClass.Summon;
		Item.width = Item.height = 40;
		Item.damage = 9;
		Item.knockBack = 1f;
		Item.mana = 10;
		Item.UseSound = SoundID.Item44;
		Item.buffType = ModContent.BuffType<GuideBuff>();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (player.whoAmI == Main.myPlayer) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, player.MountedCenter, Vector2.Zero, type, damage, knockback,
				player.whoAmI).originalDamage = Item.damage;
		}
		return false;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient<SpiritEssence>(10).AddIngredient(bar, 5)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
