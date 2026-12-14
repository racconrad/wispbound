using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Abyss;

public class CrownBolt : ModProjectile, IMarkSource
{
	private static readonly Color Core = new(176, 252, 255);
	private static readonly Color Edge = new(106, 53, 184);

	public Mark Mark => Mark.Void;
	// Drawn as light, so the arrow art is never seen.
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.arrow = true;
		Projectile.friendly = true;
		Projectile.timeLeft = 180;
		Projectile.extraUpdates = 1;
	}

	public override void AI() => Lighting.AddLight(Projectile.Center, 0.1f, 0.35f, 0.45f);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		Main.player[Projectile.owner].GetModPlayer<CrownBowPlayer>().Count(Projectile, target);

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ)
			FlakeParticle.Spray(Flake.Grain, Projectile.Center, Core, 6, 3f, 0.1f);
	}

	public override bool PreDraw(ref Color lightColor) {
		Vector2 tail = Projectile.Center - Projectile.velocity * 3f;
		Vector2 side = Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2) * 2f;
		PixelShapes.Line(Main.spriteBatch, tail, Projectile.Center + side, Edge);
		PixelShapes.Line(Main.spriteBatch, tail, Projectile.Center - side, Edge);
		PixelShapes.Line(Main.spriteBatch, tail, Projectile.Center, Core);
		return false;
	}
}
