using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Projectiles
{
	public class StormCloud : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Static;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 36;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 2;
		}

		public override bool? CanCutTiles() => false;
		public override bool? CanDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead) {
				owner.ClearBuff(ModContent.BuffType<StormCloudBuff>());
				Projectile.Kill();
				return;
			}
			if (!owner.HasBuff(ModContent.BuffType<StormCloudBuff>()))
				return;
			Projectile.timeLeft = 2;
			Vector2 goal = owner.Center + new Vector2((Projectile.minionPos - 0.5f) * 40f, -100f);
			Vector2 offset = goal - Projectile.Center;
			if (offset.LengthSquared() > 1800f * 1800f && Projectile.owner == Main.myPlayer) {
				Projectile.Center = goal;
				Projectile.velocity = Vector2.Zero;
				Projectile.netUpdate = true;
				offset = Vector2.Zero;
			}
			Vector2 desired = offset.SafeNormalize(Vector2.Zero) * MathHelper.Min(8f, offset.Length() * 0.12f);
			Projectile.velocity = (Projectile.velocity * 14f + desired) / 15f;
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}
			if (Projectile.owner != Main.myPlayer)
				return;
			NPC target = FindTarget(owner);
			if (target == null) {
				Projectile.ai[0] = 0f;
				return;
			}
			if (++Projectile.ai[0] >= 45f) {
				Projectile.ai[0] = 0f;
				Vector2 origin = Projectile.Center + new Vector2(0f, 14f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), origin,
					(target.Center - origin).SafeNormalize(Vector2.UnitY) * 9f,
					ModContent.ProjectileType<StaticBoltSummon>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
			}
		}

		private NPC FindTarget(Player owner) {
			NPC marked = owner.HasMinionAttackTargetNPC ? Main.npc[owner.MinionAttackTargetNPC] : null;
			if (CanTarget(marked, owner, 900f))
				return marked;
			NPC best = null;
			float range = 650f;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!CanTarget(npc, owner, range))
					continue;
				range = Vector2.Distance(npc.Center, Projectile.Center);
				best = npc;
			}
			return best;
		}

		private bool CanTarget(NPC npc, Player owner, float range) => npc != null && npc.CanBeChasedBy(this) &&
			Vector2.DistanceSquared(npc.Center, Projectile.Center) < range * range &&
			Vector2.DistanceSquared(npc.Center, owner.Center) < 900f * 900f &&
			Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height);
	}
}
