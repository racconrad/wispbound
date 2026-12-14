using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Mire;

public class FogBank : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = 108;
		Projectile.height = 58;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 720;
		Projectile.alpha = 110;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 35;
	}

	public override bool? CanCutTiles() => false;

	public override bool? CanHitNPC(NPC target) {
		foreach (Projectile other in Main.ActiveProjectiles) {
			if (other.owner == Projectile.owner && other.type == Type && other.identity < Projectile.identity && other.Hitbox.Intersects(target.Hitbox))
				return false;
		}
		return null;
	}

	public override void AI() {
		Projectile.alpha = Projectile.timeLeft < 30 ? 255 - Projectile.timeLeft * 4 : 130;
		if (!Main.dedServ)
			Lighting.AddLight(Projectile.Center, 0.08f, 0.23f, 0.16f);
	}
}
