using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Storm;

// A thunderbolt from the sky: area damage where it lands.
public class RaijuStrike : ModProjectile, IMarkSource
{
	private const int Life = 14;
	private const float Radius = 72f;
	private const int Segments = 10;
	private static readonly Color Bolt = new(253, 188, 6);
	private static readonly Color Core = new(255, 244, 118);
	private static readonly Color Arc = new(107, 210, 252);

	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = (int)(Radius * 2f);
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
		// Shared, so bolts falling together hit each enemy once.
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = Life;
	}

	public override bool? CanCutTiles() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
		Vector2.DistanceSquared(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) <= Radius * Radius;

	public override void AI() {
		if (Main.dedServ)
			return;
		Lighting.AddLight(Projectile.Center, 0.4f, 0.8f, 0.9f);
		if (Projectile.timeLeft != Life - 1)
			return;
		SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		new RingParticle(Projectile.Center, Core, 8f, Radius, 16, aspect: new Vector2(1f, 0.4f)).Emit();
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Core, 16, 6f, 0.2f);
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Arc, 10, 5f, 0.15f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float fade = Projectile.timeLeft / (float)Life;
		Vector2 from = Projectile.Center - new Vector2(0f, 360f);
		for (int i = 1; i <= Segments; i++) {
			float jag = i == Segments ? 0f : MathF.Sin(i * 17.3f + Projectile.identity + Projectile.timeLeft / 3 * 5.1f) * 16f;
			Vector2 to = Projectile.Center + new Vector2(jag, -360f + 36f * i);
			for (int side = -4; side <= 4; side += 2)
				PixelShapes.Line(Main.spriteBatch, from + new Vector2(side, 0f), to + new Vector2(side, 0f),
					(Math.Abs(side) == 4 ? Arc : Math.Abs(side) == 2 ? Bolt : Core) * fade);
			from = to;
		}
		return false;
	}
}
