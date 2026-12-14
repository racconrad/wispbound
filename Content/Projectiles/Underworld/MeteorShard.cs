using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Underworld;

// Rock thrown off the slam's target; ai0 that target, which it only hits again on the way down.
public class MeteorShard : ModProjectile, IMarkSource
{
	private const int Life = 90;
	private static readonly Color Molten = new(252, 102, 25);
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.timeLeft = Life;
	}

	public override bool? CanHitNPC(NPC target) =>
		target.whoAmI == (int)Projectile.ai[0] && Projectile.timeLeft > Life - 18 ? false : null;

	public override void AI() {
		Projectile.velocity.Y += 0.35f;
		Projectile.rotation += Projectile.velocity.X * 0.08f;
		if (Main.dedServ) return;
		if (Projectile.timeLeft % 2 == 0)
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center, -Projectile.velocity * 0.15f, Molten, 18, 0f);
		Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.05f);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) FlakeParticle.Spray(Flake.Grain, Projectile.Center, Molten, 8, 3f, 0.18f);
	}
}
