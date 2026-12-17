using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.Items.Weapons.Oddities;

// Every cast leaves a blank page circling you. Right-click and all of them go for the cursor at once.
public class BlankPagesBook : OddityStaff
{
	private const int Pages = 12;
	internal static readonly Color Paper = new(245, 240, 220);
	protected override int Look => ItemID.DemonScythe;

	public override void SetDefaults() {
		Cast(72, 12, 30, 10, SoundID.Item8);
		Item.shoot = ModContent.ProjectileType<SeekerBolt>();
		Item.shootSpeed = 14f;
	}

	public override bool AltFunctionUse(Player player) => true;

	public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || Count(player) > 0;

	public override void ModifyManaCost(Player player, ref float reduce, ref float mult) {
		if (player.altFunctionUse == 2) mult = 0f;
	}

	private static int Count(Player player) {
		int n = 0;
		foreach (Projectile p in Main.ActiveProjectiles)
			if (p.owner == player.whoAmI && p.type == ModContent.ProjectileType<BlankPage>() && p.ai[0] == 0f) n++;
		return n;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
		if (player.altFunctionUse == 2) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner != player.whoAmI || p.type != ModContent.ProjectileType<BlankPage>() || p.ai[0] != 0f) continue;
				p.ai[0] = 1f;
				WeaponFx.Pop(p.Center, Paper, 0.6f, 4);
				p.velocity = (Main.MouseWorld - p.Center).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.12f) * 16f;
				p.timeLeft = 90;
				p.tileCollide = true;
				p.netUpdate = true;
			}
			return false;
		}
		Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, 1.1f);
		int count = Count(player);
		if (count < Pages) Projectile.NewProjectile(source, player.Center, Vector2.Zero, ModContent.ProjectileType<BlankPage>(), damage * 3 / 2, knockback, player.whoAmI, 0f, count * MathHelper.TwoPi / Pages);
		return false;
	}

	public override void AddRecipes() => Forge(ItemID.SoulofNight, ItemID.Silk, 20).Register();
}

// ai0: 0 circling, 1 sent; ai1: where on the circle.
public class BlankPage : ModProjectile
{
	public override string Texture => "Terraria/Images/Item_" + ItemID.Book;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 3600;
		Projectile.scale = 0.8f;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		Projectile.rotation += 0.25f;
		if (Projectile.ai[0] == 0f) {
			if (owner.dead || !owner.active) {
				Projectile.Kill();
				return;
			}
			Projectile.friendly = false;
			Projectile.timeLeft = 3600;
			Projectile.Center = owner.Center + (Main.GameUpdateCount * 0.04f + Projectile.ai[1]).ToRotationVector2() * 70f;
			if (Main.rand.NextBool(40)) WeaponFx.Rise(Projectile.Center, BlankPagesBook.Paper, 1, 4);
			return;
		}
		Projectile.friendly = true;
		WeaponFx.Trail(Projectile, BlankPagesBook.Paper);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => WeaponFx.Pop(target.Center, BlankPagesBook.Paper, 0.9f, 6);
}
