using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.Buffs.Caverns;

namespace Wispbound.Content.Projectiles.Caverns;

public class KnockerCrewMiner : ModProjectile, IMarkSource
{
	private const int SwingTick = 12;
	private const int SwingDuration = 38;
	private const float Range = 480f;
	public Mark Mark => Mark.Shard;
	private int TargetIndex => (int)Projectile.ai[0] - 1;
	private bool CanControl => Projectile.owner == Main.myPlayer;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = 4;
		Main.projPet[Type] = true;
		ProjectileID.Sets.MinionSacrificable[Type] = true;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 16;
		DrawOffsetX = -12;
		DrawOriginOffsetY = -2;
		Projectile.height = 24;
		Projectile.friendly = true;
		Projectile.minion = true;
		Projectile.minionSlots = 1f;
		Projectile.netImportant = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = SwingDuration;
	}

	public override bool MinionContactDamage() => true;
	public override bool? CanDamage() => Projectile.ai[1] == SwingTick ? null : false;
	public override bool? CanHitNPC(NPC target) => target.whoAmI == TargetIndex ? null : false;
	public override bool? CanCutTiles() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Rectangle pick = new((int)Projectile.ai[2] > 0 ? projHitbox.Center.X : projHitbox.Center.X - 28,
			projHitbox.Top - 3, 28, projHitbox.Height + 6);
		Vector2 edge = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
		return pick.Intersects(targetHitbox) && Collision.CanHitLine(Projectile.Center, 1, 1, edge, 1, 1)
			&& !Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);
	}

	public override void AI() {
		Player owner = Main.player[Projectile.owner];
		if (!owner.active || owner.dead) {
			owner.ClearBuff(ModContent.BuffType<KnockerCrewBuff>());
			Projectile.Kill();
			return;
		}
		if (owner.HasBuff<KnockerCrewBuff>())
			Projectile.timeLeft = 2;
		Vector2 idle = owner.Center - new Vector2(owner.direction * (36 + Projectile.minionPos * 18), 12);
		if (CanControl && Projectile.DistanceSQ(owner.Center) > 1050f * 1050f) {
			Projectile.Center = idle;
			Projectile.ai[0] = Projectile.ai[1] = 0f;
			Projectile.netUpdate = true;
		}

		if (Projectile.ai[1] > 0f) {
			Projectile.velocity = Vector2.Zero;
			Projectile.direction = Projectile.spriteDirection = (int)Projectile.ai[2];
			if (++Projectile.ai[1] == SwingTick && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item1, Projectile.Center);
			Projectile.frame = Projectile.ai[1] < SwingTick ? 2 : 3;
			if (Projectile.ai[1] > SwingDuration) {
				Projectile.ai[1] = 0f;
				if (CanControl)
					Projectile.netUpdate = true;
			}
			return;
		}

		Vector2 goal = idle;
		NPC target = FindTarget(owner, out Vector2 perch);
		if (target != null)
			goal = perch;
		Vector2 offset = goal - Projectile.Center;
		Projectile.velocity = offset.SafeNormalize(Vector2.Zero) * Math.Min(10f, offset.Length());
		if (Math.Abs(offset.X) > 1f)
			Projectile.spriteDirection = Math.Sign(offset.X);
		Projectile.frame = Projectile.velocity.LengthSquared() > 1f ? (int)(Main.GameUpdateCount / 7 % 2) : 0;

		if (CanControl && target != null && offset.LengthSquared() < 9f) {
			Projectile.Center = goal;
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0] = target.whoAmI + 1;
			Projectile.ai[1] = 1f;
			Projectile.ai[2] = target.Center.X >= goal.X ? 1f : -1f;
			Projectile.netUpdate = true;
		}
	}

	public override bool PreDraw(ref Color lightColor) =>
		!Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);

	private NPC FindTarget(Player owner, out Vector2 perch) {
		if (owner.HasMinionAttackTargetNPC) {
			NPC focus = Main.npc[owner.MinionAttackTargetNPC];
			if (focus.CanBeChasedBy(Projectile) && focus.DistanceSQ(owner.Center) <= Range * Range && FindPerch(focus, out perch))
				return focus;
		}

		NPC target = null;
		perch = Vector2.Zero;
		float best = Range * Range;
		foreach (NPC npc in Main.ActiveNPCs) {
			float distance = npc.DistanceSQ(Projectile.Center);
			if (distance < best && npc.DistanceSQ(owner.Center) <= Range * Range
				&& npc.CanBeChasedBy(Projectile) && FindPerch(npc, out Vector2 spot)) {
				best = distance;
				perch = spot;
				target = npc;
			}
		}
		return target;
	}

	private bool FindPerch(NPC npc, out Vector2 perch) {
		int side = Projectile.Center.X <= npc.Center.X ? -1 : 1;
		for (int i = 0; i < 2; i++, side = -side) {
			float edge = side < 0 ? npc.Left.X : npc.Right.X;
			Vector2 spot = new(edge + side * 11f, npc.Bottom.Y - Math.Min(Projectile.height / 2f, npc.height / 2f));
			if (!Collision.SolidCollision(spot - Projectile.Size / 2f, Projectile.width, Projectile.height)) {
				perch = spot;
				return true;
			}
		}
		perch = Vector2.Zero;
		return false;
	}
}
