using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Ocean;

public class UmibozuWhirlpool : ModProjectile
{
	public override void SetDefaults() {
		Projectile.width = 48;
		Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.timeLeft = 110;
		Projectile.tileCollide = false;
	}

	public override void AI() {
		// Pulls nearby players downward like an undertow before bursting into two jumpable waves.
		for (int i = 0; i < Main.maxPlayers; i++) {
			Player p = Main.player[i];
			if (!p.active || p.dead)
				continue;
			float dist = Vector2.Distance(p.Center, Projectile.Center);
			if (dist < 140f) {
				Vector2 pull = (Projectile.Center - p.Center).SafeNormalize(Vector2.UnitY);
				p.velocity.X += pull.X * 0.14f;
				p.velocity.Y += 0.25f;
			}
		}
		if (!Main.dedServ && Main.rand.NextBool(2))
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Water, 0f, -1.6f);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ)
			SoundEngine.PlaySound(SoundID.Splash, Projectile.Center);
		if (Main.netMode == NetmodeID.MultiplayerClient)
			return;
		int wave = ModContent.ProjectileType<UmibozuWave>();
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(-5.5f, 0f), wave, Projectile.damage, 1f, Main.myPlayer);
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(5.5f, 0f), wave, Projectile.damage, 1f, Main.myPlayer);
	}
}
