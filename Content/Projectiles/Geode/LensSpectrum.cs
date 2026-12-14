using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Geode;

public class LensSpectrum : ModProjectile, IMarkSource
{
	internal const float AngleStep = MathHelper.Pi / 9f;
	internal const float Range = 220f;
	internal static readonly Color[] Colors = { new(255, 139, 197), new(130, 255, 228), new(183, 169, 255) };
	private readonly float[] samples = new float[3];
	public Mark Mark => Mark.Shard;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 6;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 3;
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = 8;
	}

	public override bool ShouldUpdatePosition() => false;
	public override bool? CanCutTiles() => false;
	public override bool? CanHitNPC(NPC target) => target.whoAmI == Projectile.ai[0] ? false : null;

	public override void AI() {
		if (Projectile.localAI[0] == 0f) {
			Projectile.localAI[0] = 1f;
			Projectile.localAI[1] = LensOptics.Trace(Projectile.Center, Projectile.velocity, Range, samples);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		float entry = 0f;
		return LensOptics.Intersects(Projectile.Center, Projectile.Center + Projectile.velocity * Projectile.localAI[1], targetHitbox, ref entry);
	}

	public override bool PreDraw(ref Color lightColor) => false;
}
