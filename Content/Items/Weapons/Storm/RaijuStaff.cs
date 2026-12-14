using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Storm;
using Wispbound.Content.Projectiles.Storm;

namespace Wispbound.Content.Items.Weapons.Storm;

public class RaijuStaff : ModItem, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
		ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
	}

	public override void SetDefaults() {
		Item.width = Item.height = 40;
		Item.DamageType = DamageClass.Summon;
		Item.damage = 30;
		Item.knockBack = 2.5f;
		Item.mana = 10;
		Item.useTime = Item.useAnimation = 30;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.UseSound = SoundID.Item44;
		Item.noMelee = true;
		Item.shoot = ModContent.ProjectileType<RaijuCharge>();
		Item.buffType = ModContent.BuffType<RaijuBuff>();
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (Main.myPlayer != player.whoAmI)
			return false;

		player.AddBuff(Item.buffType, 2);
		// Every use adds a charge; the raiju itself is summoned only once.
		player.SpawnMinionOnCursor(source, player.whoAmI, type, Item.damage, knockback);
		int raiju = ModContent.ProjectileType<RaijuMinion>();
		if (player.ownedProjectileCounts[raiju] == 0)
			player.SpawnMinionOnCursor(source, player.whoAmI, raiju, Item.damage, knockback);
		return false;
	}
}
