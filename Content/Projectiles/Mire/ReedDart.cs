using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public class ReedDart : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 8;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.friendly = true;
		Projectile.timeLeft = 180;
	}

	public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer != Projectile.owner || !target.active || target.life <= 0)
			return;

		foreach (Projectile shot in Main.ActiveProjectiles) {
			if (shot.owner != Projectile.owner || shot.ModProjectile is not ReedSporeBud bud || !bud.IsAttachedTo(target))
				continue;
			bud.TryPop(Projectile, target);
			return;
		}

		Projectile.NewProjectile(Projectile.GetSource_OnHit(target), target.Center, Vector2.Zero,
			ModContent.ProjectileType<ReedSporeBud>(), Projectile.damage, 0f, Projectile.owner, target.whoAmI, target.netID);
	}
}
