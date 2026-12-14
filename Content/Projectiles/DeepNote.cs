using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class DeepNote : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Void;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.aiStyle = -1;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 240;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
			Projectile.light = 0.25f;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] % 15f == 1f)
				ChooseTarget();
			int index = (int)Projectile.ai[1] - 1;
			if (index >= 0 && index < Main.maxNPCs) {
				NPC target = Main.npc[index];
				if (target != null && target.CanBeChasedBy(this) &&
					Collision.CanHitLine(Projectile.Center, 1, 1, target.position, target.width, target.height)) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 7f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.045f);
				}
			}
			Vector2 perpendicular = new Vector2(-Projectile.velocity.Y, Projectile.velocity.X);
			Projectile.velocity += perpendicular * (float)Math.Sin(Projectile.ai[0] * 0.22f) * 0.012f;
			Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX) * 7f;
			Projectile.rotation = Projectile.velocity.ToRotation();
		}

		private void ChooseTarget() {
			int selected = 0;
			float closest = 500f * 500f;
			for (int i = 0; i < Main.maxNPCs; i++) {
				NPC npc = Main.npc[i];
				if (npc == null || !npc.CanBeChasedBy(this))
					continue;
				float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
				if (distance < closest && Collision.CanHitLine(Projectile.Center, 1, 1, npc.position, npc.width, npc.height)) {
					closest = distance;
					selected = i + 1;
				}
			}
			if (Projectile.ai[1] != selected) {
				Projectile.ai[1] = selected;
				Projectile.netUpdate = true;
			}
		}
	}
}
