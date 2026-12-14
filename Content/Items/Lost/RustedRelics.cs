using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Lost;

namespace Wispbound.Content.Items.Lost;

// What is left of the lost heroes' weapons: useless as weapons, until the Shimmer wakes them.
public abstract class RustedRelic : ModItem
{
	protected abstract int Awakened { get; }

	public override void SetStaticDefaults() {
		Item.ResearchUnlockCount = 1;
		ItemID.Sets.ShimmerTransformToItem[Type] = Awakened;
	}

	// No bonus of the player reaches it: it stays at its handful of damage.
	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) => damage = StatModifier.Default;

	protected void Rust() {
		Item.rare = ItemRarityID.Gray;
		Item.value = Item.sellPrice(silver: 40);
	}
}

public class RustedBlade : RustedRelic
{
	protected override int Awakened => ItemID.EnchantedSword;

	public override void SetDefaults() {
		Item.DamageType = DamageClass.Melee;
		Item.damage = 3;
		Item.knockBack = 2f;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 30;
		Item.UseSound = SoundID.Item1;
		Item.width = Item.height = 36;
		Rust();
	}
}

public class RustedBow : RustedRelic
{
	protected override int Awakened => ModContent.ItemType<EnchantedBow>();

	public override void SetDefaults() {
		Item.DefaultToBow(36, 6f);
		Item.damage = 1;
		Rust();
	}

	// The arrow's own damage is lost in the broken string too.
	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage,
		ref float knockback) => damage = Item.damage;
}

public class RustedStaff : RustedRelic
{
	protected override int Awakened => ModContent.ItemType<EnchantedStaff>();

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		Item.staff[Type] = true;
	}

	public override void SetDefaults() {
		Item.DefaultToStaff(ProjectileID.AmethystBolt, 6f, 40, 6);
		Item.damage = 2;
		Item.UseSound = SoundID.Item43;
		Rust();
	}
}

public class RustedLash : RustedRelic
{
	protected override int Awakened => ModContent.ItemType<EnchantedLash>();

	public override void SetDefaults() {
		Item.DefaultToWhip(ModContent.ProjectileType<RustedWhip>(), 2, 1f, 4f);
		Rust();
	}
}
