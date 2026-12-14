using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Desert;
using Wispbound.Content.Projectiles.Desert;

namespace Wispbound.Content.Items.Weapons.Desert;

public class ScarabLantern : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
	}

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 36;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 10;
		Item.knockBack = 3.5f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 32;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<ScarabMinion>();
		Item.buffType = ModContent.BuffType<ScarabBuff>();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 65);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		player.AddBuff(Item.buffType, 2);
		player.SpawnMinionOnCursor(source, player.whoAmI, type, Item.damage, knockback);
		return false;
	}

	public override void AddRecipes() {
		foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 5).AddIngredient(bar, 6)
				.AddTile(TileID.Anvils).Register();
		}
	}
}
