using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Projectiles
{
	// Minion that idles beside the owner and rams the nearest enemy.
	public class WispMinion : ModProjectile
	{
		private const float TargetRange = 600f;
		private const float ChargeSpeed = 13f;
		private const float IdleSpeed = 9f;
		private const float Inertia = 16f;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.tileCollide = false;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 28;
		}

		public override bool? CanCutTiles() => false;

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!Minions.Keep(Projectile, ModContent.BuffType<WispMinionBuff>()))
				return;

			NPC target = Minions.Target(Projectile, Projectile.Center, TargetRange, TargetRange * 1.5f,
				n => n.Distance(owner.Center) < TargetRange * 1.5f);
			Vector2 goal;
			float speed;
			if (target != null) {
				goal = target.Center;
				speed = ChargeSpeed;
			}
			else {
				float bob = (float)Math.Sin(Main.GameUpdateCount * 0.06f + Projectile.minionPos) * 6f;
				goal = owner.Center + new Vector2(-owner.direction * (44f + 22f * Projectile.minionPos), -52f + bob);
				speed = IdleSpeed;
			}

			Vector2 toGoal = goal - Projectile.Center;
			float dist = toGoal.Length();
			if (dist > 1600f && Projectile.owner == Main.myPlayer) {
				Projectile.Center = owner.Center;
				Projectile.velocity = Vector2.Zero;
				Projectile.netUpdate = true;
			}
			float wanted = target != null ? speed : Math.Min(speed, dist * 0.12f);
			Projectile.velocity = (Projectile.velocity * (Inertia - 1f) + toGoal.SafeNormalize(Vector2.Zero) * wanted) / Inertia;

			Projectile.spriteDirection = Projectile.velocity.X >= 0f ? -1 : 1; // sprite faces left
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}
			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.3f, 0.45f, 0.55f);
			}
		}

		public override bool PreDraw(ref Color lightColor) =>
			CenteredDraw.Sprite(Projectile, Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
	}
}
