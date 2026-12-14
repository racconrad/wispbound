using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Underworld;

namespace Wispbound.Content.Projectiles.Underworld;

public class ZmeyBrood : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;
	private int Heads => Math.Clamp((int)Projectile.ai[0], 1, 3);

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 3;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 40;
		Projectile.height = 30;
		DrawOffsetX = -2;
		DrawOriginOffsetY = -3;
		Projectile.friendly = Projectile.minion = true;
		Projectile.minionSlots = 1f;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.netImportant = true;
		Projectile.timeLeft = 2;
	}

	public override bool? CanDamage() => false;
	public override bool? CanCutTiles() => false;

	public override void AI() {
		Player player = Main.player[Projectile.owner];
		if (player.dead || !player.active) player.ClearBuff(ModContent.BuffType<ZmeyBroodBuff>());
		if (player.HasBuff(ModContent.BuffType<ZmeyBroodBuff>())) Projectile.timeLeft = 2;
		Projectile.minionSlots = Heads;
		Projectile.frame = Heads - 1;
		bool owner = Main.myPlayer == Projectile.owner;
		if (owner && Heads > player.maxMinions) {
			if (player.maxMinions < 1) { Projectile.Kill(); return; }
			Projectile.ai[0] = player.maxMinions;
			Projectile.netUpdate = true;
		}

		Vector2 idle = player.Center + new Vector2(-player.direction * 54f, -50f);
		if (owner && Projectile.DistanceSQ(idle) > 1500f * 1500f) {
			Projectile.Center = idle;
			Projectile.velocity = Vector2.Zero;
			Projectile.netUpdate = true;
		}
		if (owner) {
			int targetIndex = -1;
			Projectile.Minion_FindTargetInRange(580, ref targetIndex, true);
			if (targetIndex >= 0 && Main.npc[targetIndex].DistanceSQ(player.Center) > 750f * 750f) targetIndex = -1;
			if (Projectile.ai[1] != targetIndex + 1) {
				Projectile.ai[1] = targetIndex + 1;
				Projectile.netUpdate = true;
			}
		}

		int index = (int)Projectile.ai[1] - 1;
		NPC target = (uint)index < Main.maxNPCs && Main.npc[index].CanBeChasedBy(Projectile) ? Main.npc[index] : null;
		Vector2 hover = target == null ? idle : target.Center - new Vector2(0f, 105f);
		Vector2 offset = hover - Projectile.Center;
		Projectile.velocity = Vector2.Lerp(Projectile.velocity, offset.SafeNormalize(Vector2.Zero) * Math.Min(9f, offset.Length()), 0.12f);
		int facing = (target?.Center.X ?? player.Center.X) >= Projectile.Center.X ? -1 : 1;
		Projectile.spriteDirection = facing;
		if (!owner || target == null) return;

		for (int head = 0; head < Heads; head++) {
			Vector2 mouth = Projectile.Center + new Vector2(-facing * (head == 0 ? 14f : 8f), 3f - 6f * head);
			if (Projectile.localAI[head] < 58f) Projectile.localAI[head]++;
			if (Projectile.localAI[head] < 58f || !Collision.CanHitLine(mouth, 1, 1, target.Center, 1, 1)) continue;
			Projectile.localAI[head] = -head * 2f;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), mouth, mouth.DirectionTo(target.Center) * 9f,
				ModContent.ProjectileType<BroodFlame>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}
}
