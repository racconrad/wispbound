using Wispbound.Common.Vfx.Kit;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Projectiles.Dungeon;

namespace Wispbound.Content.Items.Weapons.Dungeon;

public class GashadokuroSutra : ModItem, IMarkSource
{
	private const int BitesPerSkull = 6;
	private int bites;

	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Item.width = 28;
		Item.height = 28;
		Item.DamageType = DamageClass.Magic;
		Item.damage = 36;
		Item.mana = 11;
		Item.knockBack = 3.5f;
		Item.useTime = Item.useAnimation = 22;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item8;
		Item.noMelee = true;
		Item.autoReuse = true;
		Item.shoot = ModContent.ProjectileType<ChatteringSkull>();
		Item.shootSpeed = 10.5f;
		Item.rare = ItemRarityID.LightRed;
		Item.value = Item.sellPrice(gold: 4);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity,
		int type, int damage, float knockback) {
		for (int side = -1; side <= 1; side += 2)
			Projectile.NewProjectile(source, position, velocity.RotatedBy(side * 0.16f), type, damage, knockback, player.whoAmI);
		if (!Main.dedServ)
			new OrbitStripParticle(player, Main.rand.NextFloat(MathHelper.TwoPi)).Emit();
		return false;
	}

	// Called on the owner's client for every skull that lands.
	public void Bite(Player owner, NPC target, int damage, float knockback) {
		if (++bites < BitesPerSkull) return;
		bites = 0;
		Vector2 aim = (target.Center - owner.MountedCenter).SafeNormalize(Vector2.UnitX * owner.direction);
		Projectile.NewProjectile(owner.GetSource_ItemUse(Item), owner.MountedCenter, aim * 11f,
			ModContent.ProjectileType<GashadokuroSkull>(), damage * 4, knockback * 2f, owner.whoAmI);
	}

	public override void AddRecipes() => CreateRecipe()
		.AddIngredient(ItemID.BookofSkulls)
		.AddIngredient(ItemID.SoulofNight, 15)
		.AddIngredient(ItemID.Bone, 15)
		.AddTile(TileID.MythrilAnvil)
		.Register();
}
