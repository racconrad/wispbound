using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Items.Events;

/// <summary>Rolls along the ground; ai[0] is the distance rolled, which builds up damage.</summary>
public class RollingMillstoneProj : ModProjectile, IMarkSource
{
	private const float FullRoll = 480f;

	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 28;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = 4;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
		Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height,
			ref Projectile.stepSpeed, ref Projectile.gfxOffY);
		Projectile.rotation += Projectile.velocity.X / 14f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (Projectile.velocity.X != oldVelocity.X)
			return true;

		Projectile.velocity.Y = 0f;
		Projectile.velocity.X = Math.Sign(oldVelocity.X) * Math.Max(7f, Math.Abs(oldVelocity.X));
		Projectile.ai[0] += Math.Abs(Projectile.velocity.X);
		return false;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		modifiers.SourceDamage *= 1f + 0.3f * Math.Min(1f, Projectile.ai[0] / FullRoll);
}
