using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// A length of iron links circling the Custodian (ai0: who). ai1 is the radius; its sign is the direction.
public class ChainArc : BossTrick
{
	private const float Span = 1.5f;
	protected override int Warn => 30;
	protected override int Life => 150;
	public override string Texture => "Terraria/Images/Projectile_0";

	private float Radius => Math.Abs(Projectile.ai[1]);
	private float Angle => Age * (Projectile.ai[1] > 0f ? 0.035f : -0.025f);

	protected override void Move() {
		NPC owner = Main.npc[(int)Projectile.ai[0]];
		if (!owner.active) Projectile.Kill();
		else Projectile.Center = owner.Center;
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 offset = targetHitbox.Center.ToVector2() - Projectile.Center;
		return Math.Abs(offset.Length() - Radius) < 20f && Math.Abs(MathHelper.WrapAngle(offset.ToRotation() - Angle)) < Span / 2f;
	}

	public override bool PreDraw(ref Color lightColor) {
		for (float a = -Span / 2f; a <= Span / 2f; a += 36f / Radius) {
			float at = Angle + a;
			IronChain.Link(Projectile.Center + at.ToRotationVector2() * Radius, at + MathHelper.PiOver2, Age < Warn ? 0.45f : 1f);
		}
		return false;
	}
}
