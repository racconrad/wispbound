using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Jungle;

public class VineBridgeSeed : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 12;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 90;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Projectile.ai[1] += Projectile.velocity.Length();
		if (Projectile.ai[0] > 0f && Projectile.ai[1] >= Projectile.ai[0]) {
			SpawnBridge();
			Projectile.Kill();
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		SpawnBridge();
		return true;
	}

	private void SpawnBridge() {
		if (Main.myPlayer != Projectile.owner)
			return;
		int bridgeType = ModContent.ProjectileType<VineBridge>();
		int count = 0;
		int oldestIdx = -1;
		int lowestLife = int.MaxValue;
		for (int i = 0; i < Main.maxProjectiles; i++) {
			Projectile p = Main.projectile[i];
			if (p.active && p.owner == Projectile.owner && p.type == bridgeType) {
				count++;
				if (p.timeLeft < lowestLife) {
					lowestLife = p.timeLeft;
					oldestIdx = i;
				}
			}
		}
		if (count >= 3 && oldestIdx >= 0)
			Main.projectile[oldestIdx].Kill();
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
			bridgeType, System.Math.Max(6, Projectile.damage / 2), 1f, Projectile.owner);
	}
}
