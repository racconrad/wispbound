using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Items.Materials.Guardians;
using Wispbound.Content.Projectiles.Lost;

namespace Wispbound.Content.Items.Lost;

// The restored weapon reforged with a hero's broken sword, the barrier guardian's core and hallowed metal.
public abstract class TrueRelic : AwakenedRelic
{
	protected abstract int Base { get; }
	protected override Color Glow => Light.Gold;

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(Base)
		.AddIngredient(ItemID.BrokenHeroSword)
		.AddIngredient<ThresholdCore>()
		.AddIngredient(ItemID.HallowedBar, 12)
		.AddTile(TileID.MythrilAnvil)
		.Register();

	protected void Blessed() {
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(gold: 10);
	}
}

public class TrueBlade : TrueRelic
{
	private int swings;

	protected override int Base => ItemID.EnchantedSword;

	public override void SetDefaults() {
		Item.DamageType = DamageClass.Melee;
		Item.damage = 70;
		Item.knockBack = 6f;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTime = Item.useAnimation = 20;
		Item.autoReuse = true;
		Item.UseSound = SoundID.Item1;
		Item.shoot = ModContent.ProjectileType<LightCrescentProj>();
		Item.shootSpeed = 14f;
		Item.width = Item.height = 52;
		Blessed();
	}

	// A wave of light with every swing; every third one, three swords gather behind and follow it.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		Projectile.NewProjectile(source, position, velocity, type, damage * 2 / 3, knockback, player.whoAmI, 1f);
		if (++swings % 3 != 0) return false;
		Vector2 flight = velocity.SafeNormalize(Vector2.UnitX) * 18f;
		for (int i = -1; i <= 1; i++)
			Light.Spawn<LightSwordProj>(source, player.MountedCenter, flight, damage * 3 / 4, knockback, player.whoAmI,
				DamageClass.Melee, 16f + (i + 1) * 4f, i);
		return false;
	}
}

public class TrueBow : TrueRelic
{
	private int shots;

	protected override int Base => ModContent.ItemType<EnchantedBow>();

	public override void SetDefaults() {
		Item.DefaultToBow(22, 12f, true);
		Item.damage = 62;
		Item.knockBack = 3f;
		Blessed();
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage,
		ref float knockback) {
		if (type == ProjectileID.WoodenArrowFriendly) type = ModContent.ProjectileType<LightArrowProj>();
	}

	// Two feathers ride beside every arrow; every fifth shot the great wings open.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		for (int side = -1; side <= 1; side += 2)
			Light.Spawn<LightArrowProj>(source, position, velocity.RotatedBy(side * 0.12f), damage / 2, knockback, player.whoAmI,
				DamageClass.Ranged, 1f, 1f);
		if (++shots % 5 == 0) {
			Wings(player);
			for (int i = -4; i <= 4; i++)
				Light.Spawn<LightArrowProj>(source, position, velocity.RotatedBy(i * 0.2f) * 0.85f, damage / 2, knockback, player.whoAmI,
					DamageClass.Ranged, 1f, 1f);
		}
		if (type != ModContent.ProjectileType<LightArrowProj>()) return true;
		// The bow's own feather is golden, so it is loosed by hand.
		Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 1f);
		return false;
	}

	private static void Wings(Player player) {
		if (Main.dedServ) return;
		for (int side = -1; side <= 1; side += 2)
			for (int i = 0; i < 12; i++)
				new SparkParticle(player.Center + new Vector2(side * (10f + i * 7f), -4f - i * 5f + i * i * 0.3f),
					new Vector2(side * 0.6f, 0.4f), i % 3 == 0 ? Color.White : Light.Gold, 2f, 34, 0.95f).Emit();
	}
}

public class TrueStaff : TrueRelic
{
	protected override int Base => ModContent.ItemType<EnchantedStaff>();

	public override void SetStaticDefaults() => Item.staff[Type] = true;

	public override void SetDefaults() {
		Item.DefaultToStaff(ModContent.ProjectileType<LightLanceProj>(), 13f, 30, 16);
		Item.damage = 60;
		Item.knockBack = 5f;
		Item.UseSound = SoundID.Item43;
		Blessed();
	}

	// Three crystal lances, and the two guardian crystals when they are not already out.
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type,
		int damage, float knockback) {
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.18f), type, damage * 3 / 5, knockback, player.whoAmI, 1f);
		if (player.ownedProjectileCounts[ModContent.ProjectileType<GuardianCrystalProj>()] == 0)
			for (int side = -1; side <= 1; side += 2)
				Light.Spawn<GuardianCrystalProj>(source, player.MountedCenter, Vector2.Zero, damage * 2 / 5, knockback, player.whoAmI,
					DamageClass.Magic, side);
		return false;
	}
}

public class TrueLash : TrueRelic
{
	protected override int Base => ModContent.ItemType<EnchantedLash>();

	public override void SetDefaults() {
		Item.DefaultToWhip(ModContent.ProjectileType<TrueWhip>(), 105, 3f, 4f);
		Blessed();
	}
}
