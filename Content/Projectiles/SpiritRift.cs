using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	// Stationary rift: pulls non-boss enemies toward its core, where it deals repeated damage.
	public class SpiritRift : ModProjectile
	{
		private const float PullRange = 224f;
		private const float PullForce = 0.55f;
		private const float MaxPullSpeed = 9f;

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 24;
		}

		public override void OnSpawn(IEntitySource source) {
			Ring(24, 70f, 1.5f);
		}

		public override void AI() {
			Projectile.rotation -= 0.12f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft / 30f, (300 - Projectile.timeLeft) / 12f));
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.35f, 0.2f, 0.6f);
			}

			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (!n.CanBeChasedBy(Projectile) || n.knockBackResist <= 0f) {
						continue;
					}
					Vector2 toCore = Projectile.Center - n.Center;
					float dist = toCore.Length();
					if (dist > PullRange || dist < 6f) {
						continue;
					}
					n.velocity += toCore / dist * PullForce * n.knockBackResist;
					if (n.velocity.Length() > MaxPullSpeed) {
						n.velocity = n.velocity.SafeNormalize(Vector2.Zero) * MaxPullSpeed;
					}
					if (Main.netMode == NetmodeID.Server && (Main.GameUpdateCount + (ulong)n.whoAmI) % 6 == 0) {
						n.netUpdate = true;
					}
				}
			}

			if (!Main.dedServ && Main.rand.NextBool(2)) {
				Vector2 offset = Main.rand.NextVector2CircularEdge(PullRange, PullRange) * Main.rand.NextFloat(0.5f, 1f);
				VfxArt.SpawnDust(Projectile.Center + offset, -offset * 0.04f, DustID.TintableDustLighted, VfxPalette.For(this), 1.1f);
			}
		}

		public override void OnKill(int timeLeft) {
			Ring(20, 40f, 1f);
		}

		private void Ring(int count, float radius, float scale) {
			if (Main.dedServ) {
				return;
			}
			for (int i = 0; i < count; i++) {
				Vector2 dir = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / count);
				VfxArt.SpawnDust(Projectile.Center + dir * radius * 0.3f, dir * 3f, DustID.TintableDustLighted, VfxPalette.For(this), scale, ambient: false);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}
}
