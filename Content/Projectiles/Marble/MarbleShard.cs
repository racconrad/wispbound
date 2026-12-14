using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Marble;

// A chip of carved marble thrown by the statue and spat by the serpent. ai[0] is the thrower, ai[1] its gravity.
public class MarbleShard : ModProjectile
{
	public override string Texture => $"Terraria/Images/Item_{ItemID.MarbleBlock}";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.timeLeft = 180;
	}

	public override void AI() {
		Projectile.velocity.Y += Projectile.ai[1];
		Projectile.rotation += 0.2f * (Projectile.velocity.X < 0f ? -1 : 1);
		if (Main.rand.NextBool(3)) Dust.NewDustDirect(Projectile.position, 14, 14, DustID.Marble, 0f, 0f, 100).noGravity = true;
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Slow, 90);

	public override void OnKill(int timeLeft) {
		SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
		for (int i = 0; i < 6; i++) Dust.NewDust(Projectile.position, 14, 14, DustID.Marble);
	}
}
