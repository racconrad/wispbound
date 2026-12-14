using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Transmuted;

namespace Wispbound.Content.Projectiles.Lost;

// One of the two crystals of the true staff: it floats beside its bearer and fires on whoever is nearest. ai[0]: side.
public class GuardianCrystalProj : MoonDrawn
{
	private const int Life = 90, Every = 24;
	private const float Sight = 560f;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Life;
	}

	public override bool? CanDamage() => false;

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (owner.dead) {
			Projectile.Kill();
			return;
		}
		float bob = MathF.Sin(Main.GameUpdateCount * 0.08f + Projectile.ai[0]) * 4f;
		Projectile.Center = owner.MountedCenter + new Vector2(Projectile.ai[0] * 54f, -34f + bob);
		Lighting.AddLight(Projectile.Center, Light.Blue.ToVector3());
		if (++Projectile.localAI[0] % Every != 0 || Projectile.owner != Main.myPlayer) return;
		NPC prey = Light.Nearest(Projectile.Center, Sight);
		if (prey == null || !Collision.CanHitLine(Projectile.Center, 1, 1, prey.position, prey.width, prey.height)) return;
		Vector2 to = prey.Center - Projectile.Center;
		Light.Spawn<LightRayProj>(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, Projectile.damage,
			Projectile.knockBack, Projectile.owner, DamageClass.Magic, to.X, to.Y);
	}

	public override bool PreDraw(ref Color lightColor) {
		var batch = Main.spriteBatch;
		float grown = Math.Min(1f, Math.Min((Life - Projectile.timeLeft) / 8f, Projectile.timeLeft / 8f));
		for (int y = -14; y <= 14; y += 2) {
			float half = (1f - Math.Abs(y) / 16f) * 7f * grown;
			Vector2 row = Projectile.Center + new Vector2(0f, y * grown);
			MoonPixels.Line(batch, row - new Vector2(half, 0f), row + new Vector2(half, 0f), Light.Blue);
		}
		MoonPixels.Line(batch, Projectile.Center - new Vector2(0f, 8f * grown), Projectile.Center + new Vector2(0f, 6f * grown), Color.White);
		MoonPixels.Ring(batch, Projectile.Center, 16f * grown, new Vector2(1f, 0.3f), Light.Gold);
		return false;
	}
}

// The ray of a crystal: it strikes the whole line at once. ai: the line.
public class LightRayProj : MoonDrawn
{
	private const int Life = 10;

	private Vector2 End => Projectile.Center + new Vector2(Projectile.ai[0], Projectile.ai[1]);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float point = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 12f, ref point);
	}

	public override void AI() {
		if (Projectile.localAI[0]++ == 0f) MoonPixels.Burst(End, Light.Gold, 26f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float fade = Projectile.timeLeft / (float)Life;
		Vector2 side = (End - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 3f * fade;
		MoonPixels.Line(Main.spriteBatch, Projectile.Center + side, End + side, Light.Blue * fade);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center - side, End - side, Light.Gold * fade);
		MoonPixels.Line(Main.spriteBatch, Projectile.Center, End, Color.White * fade);
		return false;
	}
}
