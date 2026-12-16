using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Events;

// How a soldier's shot behaves once its warning ends.
public enum Flight : byte
{
	Straight, Arc, Homing, Boomerang, Bouncer, Ricochet, Mine, Plant, Gift, Pop, Cluster, Roller, Drift, Track, Wave, Chill, Warp, Big, Ember
}

// A shot of an event's soldiers: it waits where it appears, then moves its own way. No guide lines.
// ai[0]: the vanilla projectile it looks like, ai[1]: warning ticks, ai[2]: Flight.
public partial class FoeShot : ModProjectile
{
	private const int PopSize = 96, PopTicks = 12;

	private Flight Kind => (Flight)(int)Projectile.ai[2];
	private int Delay => (int)Projectile.ai[1];
	private bool Waiting => Projectile.localAI[0] <= Delay;
	private int Flying => (int)Projectile.localAI[0] - Delay;

	public override string Texture => "Terraria/Images/Extra_98";

	public static void Spawn(NPC npc, int sprite, Vector2 at, Vector2 velocity, int delay, Flight flight, int damage) =>
		Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<FoeShot>(),
			npc.GetAttackDamage_ForProjectiles_MultiLerp(damage, damage * 0.8f, damage * 0.65f), 0f, Main.myPlayer, sprite, delay, (int)flight);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 330;
	}

	public override bool ShouldUpdatePosition() => !Waiting && Kind != Flight.Pop;

	public override bool? CanDamage() => Waiting ? false : null;

	private Player Prey => Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];

	public override void AI() {
		Projectile.localAI[0]++;
		if (Waiting) {
			// Icicles follow their victim before they let go.
			if (Kind == Flight.Track) Projectile.Center = Vector2.Lerp(Projectile.Center, Prey.Center - new Vector2(0f, 260f), 0.08f);
			return;
		}
		Projectile.tileCollide = Kind is Flight.Bouncer or Flight.Ricochet or Flight.Plant or Flight.Gift or Flight.Cluster or Flight.Roller or Flight.Ember;
		switch (Kind) {
			case Flight.Arc or Flight.Bouncer or Flight.Plant or Flight.Gift or Flight.Cluster or Flight.Roller or Flight.Ember:
				Projectile.velocity.Y = Math.Min(14f, Projectile.velocity.Y + 0.2f);
				if (Kind == Flight.Roller && Projectile.scale < 2.6f) Grow(Projectile.scale + 0.012f);
				break;
			case Flight.Homing when Flying < 150:
				Vector2 wanted = (Prey.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 4.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, 0.04f);
				break;
			case Flight.Boomerang:
				if (Flying == 40) Projectile.velocity = -Projectile.velocity;
				else if (Flying < 40) Projectile.velocity *= 0.985f;
				else Projectile.velocity *= 1.015f;
				break;
			case Flight.Mine:
				Projectile.velocity *= 0.93f;
				break;
			case Flight.Drift:
				Projectile.velocity = new Vector2(MathF.Sin(Flying * 0.07f) * 2.4f, 1.3f);
				break;
			case Flight.Track when Flying == 1:
				Projectile.velocity = new Vector2(0f, 11f);
				break;
			case Flight.Wave:
				// Two of these leaving with opposite launch angles cross again and again.
				Projectile.position += Projectile.velocity.SafeNormalize(Vector2.Zero).RotatedBy(MathHelper.PiOver2)
					* MathF.Cos(Flying * 0.15f) * 4f * (Projectile.identity % 2 == 0 ? 1f : -1f);
				break;
			case Flight.Pop when Flying == 1:
				Projectile.Resize(PopSize, PopSize);
				Projectile.timeLeft = PopTicks;
				Burst(24, 7f);
				break;
			case Flight.Big when Flying == 1:
				Grow(2.4f);
				break;
		}
	}

	private void Grow(float scale) {
		Vector2 center = Projectile.Center;
		Projectile.scale = scale;
		Projectile.width = Projectile.height = (int)(18 * scale);
		Projectile.Center = center;
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		switch (Kind) {
			case Flight.Bouncer or Flight.Ricochet:
				if (++Projectile.localAI[1] > 4f) return true;
				if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
				if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -oldVelocity.Y * (Kind == Flight.Bouncer ? 0.85f : 1f);
				return false;
			case Flight.Plant or Flight.Gift:
				Projectile.velocity = Vector2.Zero;
				return false;
			case Flight.Roller:
				if (Projectile.velocity.X != oldVelocity.X) return true;
				Projectile.velocity.X = oldVelocity.X * 1.01f;
				return false;
			default:
				return true;
		}
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info) {
		if (Kind == Flight.Chill) target.AddBuff(BuffID.Chilled, 90);
		if (Kind == Flight.Warp) target.AddBuff(BuffID.VortexDebuff, 90);
	}

	public override void OnKill(int timeLeft) {
		if (Waiting) return;
		Burst(8, 4f);
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		// The anchor breaks into splinters; a present bursts when its time is up.
		if (Kind == Flight.Cluster) Scatter(ProjectileID.CannonballHostile, 4);
		if (Kind == Flight.Gift) Scatter(ProjectileID.BulletSnowman, 6);
		if (Kind == Flight.Ember) Scatter(ProjectileID.Fireball, 4);
	}

	private void Scatter(int sprite, int count) {
		for (int i = 0; i < count; i++) {
			Vector2 way = new(MathHelper.Lerp(-5f, 5f, i / (float)(count - 1)), -5f - i % 2 * 2f);
			Projectile.NewProjectile(Projectile.GetSource_Death(), Projectile.Center - new Vector2(0f, 20f), way, Type,
				Projectile.damage, 0f, Main.myPlayer, sprite, 0f, (int)Flight.Arc);
		}
	}

	private void Burst(int count, float speed) {
		if (Main.dedServ) return;
		for (int i = 0; i < count; i++)
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(speed, speed), 0, default, 1.5f).noGravity = true;
	}
}
