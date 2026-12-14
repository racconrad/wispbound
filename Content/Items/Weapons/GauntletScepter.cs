using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Abyss;
using Wispbound.Content.Projectiles.Abyss;

namespace Wispbound.Content.Items.Weapons;

public class GauntletScepter : ModItem, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
	}

	public override void SetDefaults() {
		Item.width = 40;
		Item.height = 38;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 22;
		Item.knockBack = 3f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<GauntletMinion>();
		Item.buffType = ModContent.BuffType<GauntletBuff>();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;
		player.AddBuff(Item.buffType, 2);
		player.SpawnMinionOnCursor(source, player.whoAmI, type, Item.damage, knockback);
		return false;
	}
}
