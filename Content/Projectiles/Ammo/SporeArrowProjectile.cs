using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Ammo
{
	public class SporeArrowProjectile : ResonantArrowProjectile
	{
		public override Mark Mark => Mark.Spore;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.myPlayer != Projectile.owner || Projectile.ai[1] != 0f) return;
			Projectile.ai[1] = 1f;
			Projectile.netUpdate = true;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<SporeArrowPuff>(), Math.Clamp(Projectile.damage / 5, 1, 8), 0f, Projectile.owner);
		}
	}
}
