using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// An eclipsed moon spun off the scythe: out, then back to the hand, cutting both ways.
public class EclipseDiscProj : ModProjectile
{
	private const int Out = 22;
	internal static readonly Color Violet = new(160, 70, 245), Rim = new(225, 165, 255), Dark = new(22, 16, 44);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 44;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 150;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 16;
	}

	public override void AI() {
		Projectile.rotation += 0.35f;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center + Projectile.rotation.ToRotationVector2() * 20f, Vector2.Zero, Violet, 1f, 16, 0.9f).Emit();
		if (++Projectile.ai[0] < Out) {
			Projectile.velocity *= 0.95f;
			return;
		}
		Projectile.tileCollide = false;
		Vector2 back = Main.player[Projectile.owner].Center - Projectile.Center;
		if (back.Length() < 32f) Projectile.Kill();
		else Projectile.velocity = Vector2.Lerp(Projectile.velocity, back.SafeNormalize(Vector2.Zero) * 20f, 0.14f);
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.ai[0] = Out;
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => MoonPixels.Burst(target.Center, Violet, 32f);

	public override bool PreDraw(ref Color lightColor) {
		var batch = Main.spriteBatch;
		float turn = Projectile.rotation;
		MoonPixels.Disc(batch, Projectile.Center, 17f, Violet);
		MoonPixels.Disc(batch, Projectile.Center, 14f, Dark);
		MoonPixels.Crescent(batch, Projectile.Center, turn, 23f, 7f, Violet, 3.4f);
		MoonPixels.Crescent(batch, Projectile.Center, turn, 24f, 2f, Rim, 2.6f);
		MoonPixels.Crescent(batch, Projectile.Center, turn + MathHelper.Pi, 23f, 4f, Violet, 1.8f);
		return false;
	}
}
