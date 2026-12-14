using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public partial class MillwheelSentry : ModProjectile, IMarkSource
{
	// Where the wheel turns on the tower, from the projectile's center.
	private Vector2 Axle => Projectile.Center - new Vector2(0f, 13f);
	private ref float Spin => ref Projectile.ai[0];
	private ref float Decay => ref Projectile.ai[1];
	private ref float Windup => ref Projectile.ai[2];
	public const int Height = 106;
	public Mark Mark => Mark.Spore;

	public override void SetStaticDefaults() {
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.TurretFeature[Type] = true;
	}

	public override void SetDefaults() {
		// Narrower than the art so it fits between walls.
		Projectile.width = 32;
		Projectile.height = Height;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.sentry = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Projectile.SentryLifeTime;
	}

	public override bool? CanDamage() => false;
	public override bool OnTileCollide(Vector2 oldVelocity) => false;

	public void WindUp() {
		Spin = System.Math.Min(5f, Spin + 1f);
		Decay = 240f;
		Projectile.netUpdate = true;
	}

	public override void AI() {
		Projectile.velocity.Y = System.Math.Min(8f, Projectile.velocity.Y + 0.35f);
		if (!Main.dedServ)
			Projectile.rotation += 0.05f + Spin * 0.032f;
		Churn();
		if (Decay > 0f && --Decay == 0f && Spin > 0f) {
			Spin--;
			Decay = Spin > 0f ? 45f : 0f;
			if (Main.myPlayer == Projectile.owner)
				Projectile.netUpdate = true;
		}

		if (Main.myPlayer != Projectile.owner)
			return;

		float interval = 48f - Spin * 5f;
		Windup = System.Math.Min(interval, Windup + 1f);
		if (Windup < interval)
			return;
		NPC target = Projectile.OwnerMinionAttackTargetNPC;
		if (target == null || !target.CanBeChasedBy(Projectile) || Projectile.Distance(target.Center) > 520f ||
			!Collision.CanHitLine(Projectile.Center, 1, 1, target.Center, 1, 1)) {
			int targetIndex = Projectile.FindTargetWithLineOfSight(520f);
			if (targetIndex < 0 || targetIndex >= Main.maxNPCs)
				return;
			target = Main.npc[targetIndex];
		}

		Vector2 origin = Axle;
		Vector2 reach = target.Center - origin;
		Vector2 velocity = reach.SafeNormalize(Vector2.UnitX) * 11f - new Vector2(0f, MathHelper.Clamp(reach.Length() * 0.009f, 0.5f, 4f));
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), origin, velocity, ModContent.ProjectileType<MillwheelPod>(),
			Projectile.damage, Projectile.knockBack, Projectile.owner);
		Windup = 0f;
	}
}
