using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.VanillaBoss;

/// <summary>A hazard of the mechanical bosses: it travels, charges where it stops and goes off.</summary>
// ai[0]: kind, ai[1]: travel ticks, ai[2]: charge ticks; velocity moves it while travelling, and aims a probe once stopped.
public partial class MechCharge : ModProjectile
{
	public enum Kind { Mine, Glob, Geyser, Lens, Probe }

	private const float Blast = 90f, Patch = 36f, ColumnHeight = 260f, ColumnWidth = 56f, Fall = 0.25f;

	private Kind What => (Kind)(int)Projectile.ai[0];
	private int Travel => (int)Projectile.ai[1];
	private int Charge => (int)Projectile.ai[2];
	private int Age => (int)Projectile.localAI[0];
	private bool Moving => Age <= Travel;
	private bool Live => Age > Travel + Charge;
	private float Charged => MathHelper.Clamp((Age - Travel) / (float)Math.Max(1, Charge), 0f, 1f);

	private int Lasts => What switch { Kind.Mine => 14, Kind.Glob => 90, Kind.Geyser => 30, _ => 1 };

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 600;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 600;
	}

	public override bool ShouldUpdatePosition() => Moving;

	public override bool? CanDamage() => What switch {
		Kind.Glob => Moving || Live ? null : false,
		Kind.Mine or Kind.Geyser => Live ? null : false,
		_ => false,
	};

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 at = Projectile.Center;
		if (What == Kind.Geyser)
			return new Rectangle((int)(at.X - ColumnWidth / 2f), (int)(at.Y - ColumnHeight), (int)ColumnWidth, (int)ColumnHeight).Intersects(targetHitbox);
		float reach = What == Kind.Mine ? Blast : Patch;
		Vector2 near = Vector2.Clamp(at, targetHitbox.TopLeft(), targetHitbox.BottomRight());
		return near.DistanceSQ(at) <= reach * reach;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		if (What == Kind.Glob && Moving) Projectile.velocity.Y += Fall;
		if (Age == Travel + Charge + 1) GoOff();
		if (!Main.dedServ) Embers();
		if (Age > Travel + Charge + Lasts) Projectile.Kill();
	}
}
