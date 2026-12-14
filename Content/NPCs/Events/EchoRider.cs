using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Events;

/// <summary>The Hunt retracing its master's pass. ai[0] is its age (negative while waiting), ai[1] the heading.</summary>
public class EchoRider : ModProjectile
{
	public override string Texture => "Wispbound/Content/Items/Events/PhantomRider";

	public override void SetDefaults() {
		Projectile.width = 56;
		Projectile.height = 44;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 240;
		Projectile.alpha = 110;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		float age = Projectile.ai[0]++;
		int heading = (int)Projectile.ai[1];
		Projectile.spriteDirection = -heading;
		if (age < 0f)
			return;
		Projectile.velocity = HuntMaster.Wave(age + 1, heading) - HuntMaster.Wave(age, heading);
		if (age >= 100f)
			Projectile.Kill();
	}

	public override bool CanHitPlayer(Player target) => Projectile.ai[0] > 0f;

	public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) => Projectile.ai[0] > 0f;
}
