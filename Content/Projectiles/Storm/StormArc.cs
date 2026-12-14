using Wispbound.Common.Vfx.Rays;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Storm;

// A short-lived zigzag bolt between two points; ai[0], ai[1] hold the span and Center is its midpoint.
public abstract class StormArc : ModProjectile, IMarkSource
{
	private const int Life = 14;
	public Mark Mark => Mark.Static;
	public override string Texture => "Wispbound/Content/Projectiles/Storm/StormArc";
	protected abstract DamageClass ArcClass { get; }

	private Vector2 Span => new(Projectile.ai[0], Projectile.ai[1]);
	private int Segments => Math.Clamp((int)(Span.Length() / 40f), 2, 20);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 64;
		Projectile.friendly = true;
		Projectile.DamageType = ArcClass;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = 30;
	}

	public override bool? CanCutTiles() => false;

	public static float Reach(Vector2 origin, Vector2 direction, float max) {
		float reach = 0f;
		while (reach < max && !Collision.SolidCollision(origin + direction * (reach + 8f), 1, 1))
			reach += 8f;
		return reach;
	}

	private Vector2 Point(int index) {
		Vector2 span = Span;
		Vector2 point = Projectile.Center + span * (index / (float)Segments - 0.5f);
		if (index > 0 && index < Segments) {
			Vector2 normal = new Vector2(-span.Y, span.X).SafeNormalize(Vector2.Zero);
			point += normal * ((index + Projectile.timeLeft / 3) % 2 == 0 ? -6f : 6f);
		}
		return point;
	}

	internal int ParticleSegments => Segments;
	internal Vector2 ParticlePoint(int index) => Point(index);

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		for (int i = 0; i < Segments; i++) {
			float collisionPoint = 0f;
			if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Point(i), Point(i + 1), 8f, ref collisionPoint))
				return true;
		}
		return false;
	}

	public override void AI() {
		if (Main.dedServ)
			return;
		Lighting.AddLight(Projectile.Center, 0.25f, 0.55f, 0.65f);
		if (Projectile.timeLeft == Life - 1) {
			for (int i = 0; i <= Segments; i += 2)
				VfxArt.SpawnDust(Point(i), Main.rand.NextVector2Circular(2f, 2f), DustID.TintableDustLighted, BossColors.Storm, 1f);
		}
	}

	public override bool PreDraw(ref Color lightColor) {
        float fade = Projectile.timeLeft / (float)Life;
        for (int i = 0; i < Segments; i++)
            RayVfx.Draw(Main.spriteBatch, Point(i) - Main.screenPosition, Point(i + 1) - Main.screenPosition,
                BossColors.Storm, 8f, fade, RayStyle.Electric, Projectile.whoAmI + i);

		return false;
	}
}

public class RodArc : StormArc
{
	protected override DamageClass ArcClass => DamageClass.Ranged;
}

public class GroundArc : StormArc
{
	protected override DamageClass ArcClass => DamageClass.Magic;
}

// The raiju's fork; ai[2] is the enemy it leaves from, plus one, which it does not hit again.
public class RaijuArc : StormArc
{
	protected override DamageClass ArcClass => DamageClass.Summon;
	public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;
	public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[2] - 1 ? false : null;
}
