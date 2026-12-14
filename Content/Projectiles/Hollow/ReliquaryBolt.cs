using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class ReliquaryBolt : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 90;
	}

	public override void AI() {
		Projectile.rotation += 0.25f;
		if (!Main.dedServ) {
			Lighting.AddLight(Projectile.Center, 0.2f, 0.1f, 0.45f);
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.myPlayer == Projectile.owner)
			ReliquaryCurse.Apply(target, Projectile.owner, damageDone);
	}

	public override Color? GetAlpha(Color lightColor) => Color.White;
}
