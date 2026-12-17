using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Menu;
using Wispbound.Content.Buffs.Secrets;

namespace Wispbound.Content.Projectiles.Secrets;

// The menu's moon of grains, small enough to follow someone around.
public class LittleMoon : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.LightPet[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 28;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.dead && owner.HasBuff<LittleMoonBuff>()) Projectile.timeLeft = 2;
		Vector2 home = owner.Center + new Vector2(-owner.direction * 40f, -48f);
		Projectile.Center = Vector2.Distance(Projectile.Center, home) > 800f ? home : Vector2.Lerp(Projectile.Center, home, 0.08f);
		Lighting.AddLight(Projectile.Center, 0.7f, 0.8f, 1f);
	}

	public override bool PreDraw(ref Color lightColor) {
		MenuMoon.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, 14f, Main.GlobalTimeWrappedHourly);
		return false;
	}
}
