using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Jungle;

public class VineBridge : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = 80;
		Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 480;
		Projectile.tileCollide = false;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 25;
	}

	public override void AI() {
		// One-way living platform supporting players walking or jumping onto the vine bridge.
		Rectangle topBand = new Rectangle((int)Projectile.position.X, (int)Projectile.position.Y - 2, Projectile.width, 12);
		for (int i = 0; i < Main.maxPlayers; i++) {
			Player p = Main.player[i];
			if (!p.active || p.dead || p.controlDown || p.velocity.Y < 0f)
				continue;
			Rectangle feet = new Rectangle((int)p.position.X, (int)(p.Bottom.Y - 6), p.width, 10);
			if (feet.Intersects(topBand) && p.Bottom.Y <= Projectile.position.Y + 12f) {
				p.position.Y = Projectile.position.Y - p.height;
				p.velocity.Y = 0f;
				p.fallStart = (int)(p.position.Y / 16f);
			}
		}
		if (!Main.dedServ && Main.rand.NextBool(12))
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.JungleGrass, 0f, -0.3f);
	}
}
