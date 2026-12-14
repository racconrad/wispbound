using System;
using Microsoft.Xna.Framework;
using Wispbound.Common.Vfx.Kit;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles
{
	public class ReactionBolt : ModProjectile
	{
		private int bouncesLeft = 1;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.extraUpdates = 1;
			Projectile.timeLeft = 90;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.aiStyle = -1;
			Projectile.light = 0.3f;
		}

		public override bool? CanHitNPC(NPC target) => Valid(target) ? null : false;

		public override Color? GetAlpha(Color lightColor) {
			float hue = float.IsFinite(Projectile.ai[1]) ? Math.Clamp(Projectile.ai[1], 0f, 1f) : 0f;
			return Main.hslToRgb(hue, 0.8f, 0.65f);
		}

		public override bool PreDraw(ref Color lightColor) => false;

		// With no sprite the bolt is a bright core plus a trail that differs by attack type: crystal chips, wisp smoke or sparks.
		private void Trail(int mode) {
			Color color = GetAlpha(Color.White).Value;
			Vector2 at = Projectile.Center, back = -Projectile.velocity * 0.15f;
			new GlowParticle(at, Vector2.Zero, color, 0.7f, 4).Emit();
			if (mode == 0) {
				if (Projectile.timeLeft % 2 == 0)
					new ShardParticle(at, Main.rand.NextVector2Circular(1.5f, 1.5f), color, 0.5f, 16).Emit();
			}
			else if (mode == 1)
				new SmokeParticle(at, back, color, 0.3f, 0.9f, 26, 0.95f, -0.01f, true).Emit();
			else
				new SparkParticle(at, back, Color.Lerp(color, Color.White, 0.5f), 0.8f, 8).Emit();
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if ((int)Projectile.ai[0] == 0 && bouncesLeft-- > 0) {
				if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > float.Epsilon) Projectile.velocity.X = -oldVelocity.X;
				if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > float.Epsilon) Projectile.velocity.Y = -oldVelocity.Y;
				return false;
			}
			return true;
		}

		public override void AI() {
			int mode = (int)Projectile.ai[0];
			if (Projectile.localAI[1] == 0f) {
				Projectile.localAI[1] = 1f;
				ConfigureMode(mode);
			}

			if (mode == 3) {
				RunVortex();
				return;
			}
			if (!float.IsFinite(Projectile.velocity.X) || !float.IsFinite(Projectile.velocity.Y))
				Projectile.velocity = Vector2.UnitY * 8f;
			if (mode == 1) Home();
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			if (Main.netMode != NetmodeID.Server) Trail(mode);
		}

		private void ConfigureMode(int mode) {
			if (mode == 0) {
				Projectile.tileCollide = true;
				Projectile.penetrate = 2;
				Projectile.usesLocalNPCImmunity = true;
				Projectile.localNPCHitCooldown = 12;
			}
			else if (mode == 2) {
				Projectile.extraUpdates = 2;
				Projectile.timeLeft = 75;
			}
			else if (mode == 3) {
				Projectile.width = Projectile.height = 96;
				Projectile.extraUpdates = 0;
				Projectile.timeLeft = 90;
				Projectile.penetrate = -1;
				Projectile.usesLocalNPCImmunity = true;
				Projectile.localNPCHitCooldown = 25;
				Projectile.velocity = Vector2.Zero;
			}
		}

		private void RunVortex() {
			Projectile.rotation += 0.2f;
			if (Main.netMode == NetmodeID.Server) return;
			Color col = GetAlpha(Color.White).Value;
			for (int i = 0; i < 2; i++) {
				float ang = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 pos = Projectile.Center + ang.ToRotationVector2() * Main.rand.NextFloat(16f, 52f);
				Vector2 vel = ang.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 3f;
				Dust d = Dust.NewDustPerfect(pos, DustID.Electric, vel, 0, col, 0.9f);
				d.noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if ((int)Projectile.ai[0] == 3 && !target.boss && target.knockBackResist > 0f)
				target.AddBuff(BuffID.Confused, 180);
		}

		private void Home() {
			NPC nearest = null;
			float best = 240f * 240f;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!Valid(npc)) continue;
				float d = Vector2.DistanceSquared(Projectile.Center, npc.Center);
				if (d < best && float.IsFinite(d) && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height)) {
					nearest = npc;
					best = d;
				}
			}
			if (nearest == null) return;
			Vector2 desired = (nearest.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 11f;
			Projectile.velocity = (Projectile.velocity * 16f + desired) / 17f;
			float speed = Projectile.velocity.Length();
			if (speed > 13f) Projectile.velocity *= 13f / speed;
		}

		private static bool Valid(NPC npc) => npc.active && !npc.friendly && !npc.townNPC
			&& !npc.immortal && !npc.dontTakeDamage && npc.CanBeChasedBy();
	}
}
