using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Lost;

namespace Wispbound.Content.Items.Lost;

// The restored weapons. The melee one is the vanilla Enchanted Sword.
public class EnchantedBow : AwakenedRelic
{
	private int shots;

	protected override Color Glow => Light.Blue;

	public override void SetDefaults() {
		Item.DefaultToBow(26, 9f, true);
		Item.damage = 24;
		Item.knockBack = 2f;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}

	// Plain arrows leave it as feathers of light.
	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage,
		ref float knockback) {
		if (type == ProjectileID.WoodenArrowFriendly) type = ModContent.ProjectileType<LightArrowProj>();
	}

	// Every fourth shot the wings open and loose two feathers that hunt.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		if (++shots % 4 != 0) return true;
		for (int side = -1; side <= 1; side += 2)
			Light.Spawn<LightArrowProj>(source, position, velocity.RotatedBy(side * 0.55f), damage * 3 / 4, knockback, player.whoAmI,
				DamageClass.Ranged, 0f, 1f);
		return true;
	}
}

public class EnchantedStaff : AwakenedRelic
{
	protected override Color Glow => Light.Blue;

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.DefaultToStaff(ModContent.ProjectileType<LightLanceProj>(), 11f, 26, 8);
		Item.damage = 26;
		Item.knockBack = 3f;
		Item.UseSound = SoundID.Item43;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}
}

public class EnchantedLash : AwakenedRelic
{
	protected override Color Glow => Light.Blue;

	public override void SetDefaults() {
		Item.DefaultToWhip(ModContent.ProjectileType<EnchantedWhip>(), 24, 2f, 4f);
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(gold: 1, silver: 50);
	}
}
