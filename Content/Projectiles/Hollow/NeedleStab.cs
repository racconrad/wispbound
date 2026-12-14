using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class NeedleStab : ModProjectile, IMarkSource
{
	private const float MinReach = 6f;
	private const float MaxReach = 34f;
	private bool hitWeakPoint;
	private ref float Extension => ref Projectile.localAI[0];
	private Vector2 Tip => Projectile.Center + Projectile.velocity * 14f;
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ownerHitCheck = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	// Damage only lands near full extension so the tip position decides whether the weak point is struck.
	public override bool? CanDamage() => Extension > 0.6f ? null : false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 tip = Tip;
		return new Rectangle((int)tip.X - 10, (int)tip.Y - 10, 20, 20).Intersects(targetHitbox);
	}

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (!player.active || player.dead) {
			Projectile.Kill();
			return;
		}

		int duration = System.Math.Max(1, player.itemAnimationMax);
		player.heldProj = Projectile.whoAmI;
		if (Projectile.timeLeft > duration)
			Projectile.timeLeft = duration;

		Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX * player.direction);
		float half = duration * 0.5f;
		Extension = Projectile.timeLeft < half ? Projectile.timeLeft / half : (duration - Projectile.timeLeft) / half;
		Projectile.Center = player.MountedCenter + Vector2.SmoothStep(Projectile.velocity * MinReach, Projectile.velocity * MaxReach, Extension);
		Projectile.rotation = Projectile.velocity.ToRotation();
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		Projectile marker = NeedleWeakPoint.Find(target, Projectile.owner);
		hitWeakPoint = marker != null && marker.DistanceSQ(Tip) < 26f * 26f;
		if (hitWeakPoint) {
			modifiers.SetCrit();
			modifiers.CritDamage *= 1.25f;
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer != Projectile.owner)
			return;

		Projectile marker = NeedleWeakPoint.Find(target, Projectile.owner);
		if (hitWeakPoint) {
			hitWeakPoint = false;
			marker?.Kill();
		}
		else if (marker == null && target.active && target.life > 0) {
			// Upper half only, so the point is never buried in the ground under a grounded enemy.
			float angle = -MathHelper.Pi * Main.rand.NextFloat();
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero,
				ModContent.ProjectileType<NeedleWeakPoint>(), 0, 0f, Projectile.owner, target.whoAmI, target.netID, angle);
		}
	}
}
