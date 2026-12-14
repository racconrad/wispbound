using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs;

namespace Wispbound.Content.Projectiles.Moon;

// A night owl that hovers by its master and, near an enemy, looses moon shards at it. ai[1]: ticks left of a dive.
public class MoonOwlMinion : ModProjectile
{
	private const int Frames = 5, Dive = 22;
	private const float Sight = 700f, Spread = 0.3f;
	private int volleys;

	protected virtual int Shots => 1;
	// Every how many volleys the owl dives through its prey instead; 0 never.
	protected virtual int DiveEvery => 0;
	protected virtual int Buff => ModContent.BuffType<MoonOwlBuff>();
	protected virtual int Cooldown => 30;
	protected virtual int Flapping => Frames;
	protected virtual Color Trail => new(255, 215, 140);

	private bool Diving => Projectile.ai[1] > 0f;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = Frames;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 28;
		Projectile.tileCollide = false;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.minionSlots = 1f;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool? CanCutTiles() => false;

	public override bool? CanDamage() => Diving ? null : false;

	public override bool MinionContactDamage() => Diving;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(Buff);
			return;
		}
		if (owner.HasBuff(Buff)) Projectile.timeLeft = 2;
		if (++Projectile.frameCounter >= 5) {
			Projectile.frameCounter = 0;
			Projectile.frame = (Projectile.frame + 1) % Flapping;
		}
		if (Diving) {
			Projectile.ai[1]--;
			// A bird with a spare frame folds its wings to dive.
			if (Flapping < Frames) Projectile.frame = Flapping;
			Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
			if (Main.rand.NextBool(2))
				new SparkParticle(Projectile.Center, -Projectile.velocity * 0.15f, Trail, 1.1f, 18, 0.92f).Emit();
			if (!Diving) MoonPixels.Burst(Projectile.Center, Trail, 40f);
			return;
		}
		NPC target = Target(owner);
		float side = (Projectile.minionPos % 2 == 0 ? -1 : 1) * (60f + 26f * Projectile.minionPos);
		Vector2 goal = target != null ? target.Center + new Vector2(side, -110f)
			: owner.Center + new Vector2(-owner.direction * (40f + 30f * Projectile.minionPos), -60f);
		goal.Y += MathF.Sin(Main.GameUpdateCount * 0.06f + Projectile.minionPos) * 6f;
		Vector2 to = goal - Projectile.Center;
		if (to.Length() > 1600f) Projectile.Center = owner.Center;
		Projectile.velocity = (Projectile.velocity * 15f + to.SafeNormalize(Vector2.Zero) * Math.Min(12f, to.Length() * 0.1f)) / 16f;
		Projectile.spriteDirection = (target != null ? target.Center.X - Projectile.Center.X : Projectile.velocity.X) >= 0f ? 1 : -1;
		if (target == null || Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] < Cooldown) return;
		Projectile.localAI[0] = 0f;
		Vector2 aim = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
		if (DiveEvery > 0 && ++volleys % DiveEvery == 0) {
			Projectile.velocity = aim * 16f;
			Projectile.ai[1] = Dive;
			Projectile.netUpdate = true;
			return;
		}
		for (int i = 0; i < Shots; i++)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (aim * 11f).RotatedBy((i - (Shots - 1) / 2f) * Spread),
				ModContent.ProjectileType<MoonOwlShot>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
	}

	private NPC Target(Player owner) {
		if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC].CanBeChasedBy()) return Main.npc[owner.MinionAttackTargetNPC];
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(owner.Center) < Sight
				&& (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		return best;
	}
}
