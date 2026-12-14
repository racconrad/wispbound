using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Guardians;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// A will-o'-wisp holding the three elements. It circles its owner, strikes with all three at once
// and every fourth volley brings them together on the target.
public partial class TrinityWisp : GuardianShot
{
	private const int VolleyTicks = 55;
	private const float Range = 480f;

	protected virtual int BurstEvery => 4;

	public override void SetStaticDefaults() {
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Friendly(28, DamageClass.Summon, 2, -1);
		Projectile.minion = true;
		Projectile.minionSlots = 3f;
		Projectile.tileCollide = false;
		Projectile.netImportant = true;
	}

	public override bool? CanCutTiles() => false;

	public override bool? CanDamage() => false;

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) return;
		if (owner.HasBuff(ModContent.BuffType<TrinityBuff>())) Projectile.timeLeft = 2;

		float angle = Main.GameUpdateCount * 0.035f + Projectile.minionPos * 2.1f;
		Vector2 goal = owner.MountedCenter + new Vector2(MathF.Cos(angle) * 86f, MathF.Sin(angle) * 52f - 10f);
		if (Projectile.DistanceSQ(goal) > 1400f * 1400f) Projectile.Center = goal;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, (goal - Projectile.Center) * 0.2f, 0.2f);
		Lighting.AddLight(Projectile.Center, 0.7f, 0.8f, 0.9f);
		Burn();

		if (++Projectile.localAI[0] < VolleyTicks || Projectile.owner != Main.myPlayer) return;
		NPC prey = owner.HasMinionAttackTargetNPC ? Main.npc[owner.MinionAttackTargetNPC] : Closest(Range);
		if (prey == null || Projectile.DistanceSQ(prey.Center) > Range * Range
			|| !Collision.CanHitLine(Projectile.Center, 1, 1, prey.Center, 1, 1)) return;
		Projectile.localAI[0] = 0f;
		SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);
		if (++Projectile.localAI[1] % BurstEvery == 0) {
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), prey.Center, Vector2.Zero,
				ModContent.ProjectileType<TrinityBurst>(), (int)(Projectile.damage * 2.5f), Projectile.knockBack,
				Projectile.owner, prey.whoAmI);
			return;
		}
		Volley(prey);
	}

	protected virtual void Volley(NPC prey) {
		int[] shots = {
			ModContent.ProjectileType<LeafDart>(),
			ModContent.ProjectileType<TideBubble>(),
			ModContent.ProjectileType<SeekingEmber>()
		};
		for (int i = 0; i < shots.Length; i++) {
			Vector2 aim = Projectile.DirectionTo(prey.Center).RotatedBy((i - 1) * 0.35f);
			int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, aim * 11f, shots[i],
				Projectile.damage, Projectile.knockBack, Projectile.owner);
			Main.projectile[index].DamageType = DamageClass.Summon;
		}
	}
}
