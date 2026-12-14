using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Veil;

namespace Wispbound.Content.Projectiles.Veil
{
	public partial class ProcessionMarcher : ModProjectile, IMarkSource
	{
		internal const int Height = 28;
		private const float Spacing = 30f;
		private const float AttackRange = 380f;
		private const int AttackTicks = 64;
		public Mark Mark => Mark.Haunt;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = Height;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.ignoreWater = true;
		}

		public override bool? CanDamage() => false;
		public override bool? CanCutTiles() => false;
		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			int buff = ModContent.BuffType<ProcessionBuff>();
			if (!owner.active || owner.dead) {
				owner.ClearBuff(buff);
				Projectile.Kill();
				return;
			}

			if (Main.myPlayer == Projectile.owner && !owner.HasBuff(buff)) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;

			int ahead = 0;
			int behind = 0;
			foreach (Projectile other in Main.ActiveProjectiles) {
				if (other.type != Type || other.owner != Projectile.owner || other.whoAmI == Projectile.whoAmI)
					continue;

				if (other.ai[2] < Projectile.ai[2] || (other.ai[2] == Projectile.ai[2] && other.identity < Projectile.identity))
					ahead++;
				else
					behind++;
			}
			Vector2 goal = owner.Bottom - new Vector2((ahead + 1) * Spacing * owner.direction, Height * 0.5f);
			Follow(owner, goal);
			Attack(owner, behind);
			Animate(owner);
		}

		private void Attack(Player owner, int behind) {
			if (Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] < AttackTicks)
				return;

			NPC target = FindTarget(owner);
			if (target == null)
				return;

			Projectile.localAI[0] = 0f;
			Vector2 speed = Projectile.DirectionTo(target.Center) * 12f;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, speed,
				ModContent.ProjectileType<ProcessionSpear>(), Projectile.damage, Projectile.knockBack,
				Projectile.owner, ai0: behind);
		}

		private NPC FindTarget(Player owner) {
			if (owner.HasMinionAttackTargetNPC) {
				NPC focus = Main.npc[owner.MinionAttackTargetNPC];
				if (Vector2.DistanceSquared(focus.Center, Projectile.Center) <= AttackRange * AttackRange
					&& CanTarget(focus))
					return focus;
			}

			NPC target = null;
			float best = AttackRange * AttackRange;
			foreach (NPC npc in Main.ActiveNPCs) {
				float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);
				if (distance < best && CanTarget(npc)) {
					best = distance;
					target = npc;
				}
			}
			return target;
		}

		private bool CanTarget(NPC npc) =>
			npc.CanBeChasedBy(Projectile)
			&& Collision.CanHitLine(Projectile.Center, 1, 1, npc.position, npc.width, npc.height);

		private void Animate(Player owner) {
			Projectile.spriteDirection = Math.Abs(Projectile.velocity.X) > 0.4f
				? Math.Sign(Projectile.velocity.X) : owner.direction;
			if (Projectile.velocity.Y < -0.4f) {
				Projectile.frame = 2;
			}
			else if (Math.Abs(Projectile.velocity.X) < 0.4f) {
				Projectile.frame = 0;
				Projectile.frameCounter = 0;
			}
			else if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}

			if (!Main.dedServ)
				Lighting.AddLight(Projectile.Center, 0.14f, 0.26f, 0.34f);
		}
	}
}
