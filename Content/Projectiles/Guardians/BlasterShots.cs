using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx.Rays;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// The quick-click shot of the elemental blaster. ai[0] is the element.
public class BlasterOrb : ModProjectile, IPaintedShot
{
	private ShotElement Shot => (ShotElement)(int)Projectile.ai[0];

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.timeLeft = 70;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f && Shot == ShotElement.Ocean) ElementShots.Pierce(Projectile);
		Lighting.AddLight(Projectile.Center, ElementShots.Of(Shot).Mid.ToVector3() * 0.4f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ElementShots.Afflict(Shot, target);

	public override void OnKill(int timeLeft) => GuardianFx.Impact(Projectile.Center, ElementShots.Of(Shot), 0.35f);

	// A rapid shot is one of the element's loose pieces: small art for a small bullet.
	public override bool PreDraw(ref Color lightColor) {
		ElementShots.Of(Shot).Pieces.Draw(Main.spriteBatch, 0, Projectile.Center, Color.White, Projectile.velocity.ToRotation());
		return false;
	}
}

// The charged shot: an instant beam up to the first wall. ai[0] element, ai[1] length; velocity is its direction.
public class BlasterBeam : ModProjectile, IPaintedShot
{
	private const int Life = 18;
	private const float Reach = 900f;

	private ShotElement Shot => (ShotElement)(int)Projectile.ai[0];
	private Vector2 End => Projectile.Center + Projectile.velocity * Projectile.ai[1];

	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.WoodenArrowFriendly}";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Life;
		// Each enemy is hit once per beam.
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (Projectile.ai[1] == 0f) {
			float length = 16f;
			while (length < Reach && Collision.CanHitLine(Projectile.Center, 1, 1, Projectile.Center + Projectile.velocity * (length + 16f), 1, 1))
				length += 16f;
			Projectile.ai[1] = length;
			GuardianFx.Impact(End, ElementShots.Of(Shot));
		}
		for (float at = 0f; at < Projectile.ai[1]; at += 64f)
			Lighting.AddLight(Projectile.Center + Projectile.velocity * at, ElementShots.Of(Shot).Mid.ToVector3() * 0.6f);
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 18f, ref point);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => ElementShots.Afflict(Shot, target);

	public override bool PreDraw(ref Color lightColor) {
		float fade = Projectile.timeLeft / (float)Life;
		RayVfx.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, End - Main.screenPosition,
			ElementShots.Of(Shot).Mid, 34f * fade, fade, ElementShots.Ray(Shot), Projectile.whoAmI);
		return false;
	}
}
