using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Sky;

namespace Wispbound.Content.Projectiles.Sky;

/// <summary>Alternating Alkonost (gold) and Sirin (storm) songbird minions that sing Duet Notes at foes.</summary>
public class SongbirdDuo : ModProjectile, IMarkSource
{
	private const int SingCooldown = 44;
	private const float SearchRange = 600f;
	private ref float Timer => ref Projectile.localAI[0];
	public Mark Mark => Mark.Static;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 2;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.minion = true;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.timeLeft = 2;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
	}

	public override bool? CanDamage() => false;
	public override bool? CanCutTiles() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(ModContent.BuffType<SongbirdDuoBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff(ModContent.BuffType<SongbirdDuoBuff>()))
			Projectile.timeLeft = 2;

		NPC target = FindTarget(owner);
		float angle = Main.GameUpdateCount * 0.055f + Projectile.minionPos * 1.6f;
		Vector2 goal = target == null
			? owner.Center + new Vector2((float)Math.Cos(angle) * 52f, -46f + (float)Math.Sin(angle) * 14f)
			: target.Center + new Vector2((float)Math.Cos(angle) * 140f, -88f + (float)Math.Sin(angle) * 24f);

		Vector2 reach = goal - Projectile.Center;
		if (reach.Length() > 1600f)
			Projectile.Center = owner.Center;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, reach.SafeNormalize(Vector2.Zero) * Math.Min(11f, reach.Length() * 0.12f), 0.12f);

		Timer++;
		if (target != null && Timer >= SingCooldown && Main.myPlayer == Projectile.owner) {
			Timer = 0f;
			Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 11f;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
				ModContent.ProjectileType<DuetNote>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
			SoundEngine.PlaySound(SoundID.Item26 with { Pitch = Projectile.minionPos % 2 == 0 ? 0.45f : -0.15f, Volume = 0.45f }, Projectile.Center);
			Projectile.netUpdate = true;
		}

		// Even minion slots show Alkonost (gold), odd slots show Sirin (storm).
		Projectile.frame = Projectile.minionPos % 2;
		float facing = target != null ? target.Center.X - Projectile.Center.X : owner.direction;
		Projectile.spriteDirection = facing >= 0f ? -1 : 1;
		Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.6f);
	}

	private NPC FindTarget(Player owner) {
		NPC marked = Projectile.OwnerMinionAttackTargetNPC;
		if (marked != null && marked.CanBeChasedBy(Projectile) && marked.Distance(owner.Center) < SearchRange * 1.4f)
			return marked;
		NPC best = null;
		float bestDist = SearchRange;
		foreach (NPC npc in Main.ActiveNPCs) {
			float d = npc.Distance(owner.Center);
			if (d < bestDist && npc.CanBeChasedBy(Projectile)) {
				bestDist = d;
				best = npc;
			}
		}
		return best;
	}
}
