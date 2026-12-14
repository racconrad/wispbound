using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;

namespace Wispbound.Content.Projectiles
{
	// A fae fire of the Spirit Charm. ai[0] = orbit slot; ai[1] = 0 while orbiting, else the hunted NPC index + 1.
	public class CharmFire : ModProjectile
	{
		private const float OrbitRadius = 56f, Range = 480f, Speed = 11f;
		private const int ArmDelay = 30, HuntLife = 150, LaunchWindow = 20;

		public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.timeLeft = 2;
		}

		public override bool? CanDamage() => Projectile.ai[1] > 0f ? null : false;

		public override void AI() {
			if (Projectile.ai[1] == 0f) Orbit();
			else Hunt();
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}
			if (Main.dedServ) return;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);
			if (Main.rand.NextBool(Projectile.ai[1] > 0f ? 2 : 8))
				Dust.NewDustPerfect(Projectile.Center, DustID.BlueTorch, -Projectile.velocity * 0.2f).noGravity = true;
		}

		private void Orbit() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead) {
				Projectile.Kill();
				return;
			}
			SpiritCharmPlayer charm = owner.GetModPlayer<SpiritCharmPlayer>();
			if (Projectile.ai[0] >= charm.MaxFires) {
				Projectile.Kill();
				return;
			}
			if (charm.CharmEquipped) Projectile.timeLeft = 2;
			float angle = Main.GameUpdateCount * 0.05f + Projectile.ai[0] * MathHelper.TwoPi / charm.MaxFires;
			Projectile.Center = owner.Center + angle.ToRotationVector2() * OrbitRadius;
			Projectile.velocity = Vector2.Zero;
			if (Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] < ArmDelay) return;
			// each slot gets its own launch window, so the three never leave on the same tick
			if (Main.GameUpdateCount / LaunchWindow % charm.MaxFires != (uint)Projectile.ai[0]) return;
			NPC target = Nearest(owner.Center);
			if (target == null) return;
			Projectile.ai[1] = target.whoAmI + 1;
			Projectile.netUpdate = true;
		}

		private void Hunt() {
			// set here and not at launch: timeLeft is not synced, ai[1] is
			if (Projectile.localAI[1] == 0f) {
				Projectile.localAI[1] = 1f;
				Projectile.timeLeft = HuntLife;
			}
			NPC target = Main.npc[(int)Projectile.ai[1] - 1];
			if (!target.CanBeChasedBy(Projectile)) target = Nearest(Projectile.Center);
			if (target != null)
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * Speed, 0.12f);
		}

		private NPC Nearest(Vector2 from) {
			NPC best = null;
			float bestDistance = Range * Range;
			foreach (NPC npc in Main.ActiveNPCs) {
				float distance = Vector2.DistanceSquared(npc.Center, from);
				if (distance < bestDistance && npc.CanBeChasedBy(Projectile) && Collision.CanHitLine(from, 1, 1, npc.position, npc.width, npc.height)) {
					best = npc;
					bestDistance = distance;
				}
			}
			return best;
		}

		public override bool PreDraw(ref Color lightColor) => CenteredDraw.Sprite(Projectile);
	}
}
