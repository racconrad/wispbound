using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Content.Projectiles.Caverns;

namespace Wispbound.Content.NPCs.Caverns;

// Punches whoever is within reach; from farther away it rips a rock out of the floor and lobs it.
public partial class Knocker
{
	private enum Attack : byte { None, Punch, Throw }

	private const int FrameTicks = 8;
	private const int AttackTicks = FrameTicks * 6;
	private const int SlamTick = FrameTicks * 3;     // frames 3-4: the fist comes down
	private const int ReleaseTick = FrameTicks * 4;  // frame 4: the hand is empty
	private const int Reach = 32;
	private const float RockFlightSpeed = 8f;

	private Attack attack;
	private int timer;
	private int cooldown;

	public override bool PreAI() {
		if (attack == Attack.None) {
			// Three knocks every five seconds, offset so a group does not knock in unison.
			if ((Main.GameUpdateCount + (uint)NPC.whoAmI * 37) % 300 is 0 or 14 or 28)
				AudioLayers.Play(CreatureAudio.KnockerKnock, NPC.Center);
			if (cooldown > 0)
				cooldown--;
			else if (Main.netMode != NetmodeID.MultiplayerClient)
				TryAttack();
			return attack == Attack.None;
		}

		NPC.velocity.X *= 0.7f;
		timer++;
		if (timer == 1 && attack == Attack.Punch)
			AudioLayers.Play(CreatureAudio.KnockerWindUp, NPC.Center);
		if (timer == FrameTicks && attack == Attack.Throw)
			AudioLayers.Play(CreatureAudio.KnockerRip, NPC.Center);
		if (timer == SlamTick && attack == Attack.Punch) {
			AudioLayers.Play(CreatureAudio.KnockerSlam, NPC.Center);
			if (!Main.dedServ)
				BoneAndFire(NPC.Center + new Vector2(NPC.direction * 28f - 8f, 10f), 16, 10, 5, NPC.direction);
		}
		if (timer == ReleaseTick && attack == Attack.Throw)
			ThrowRock();
		if (timer >= AttackTicks) {
			cooldown = attack == Attack.Punch ? 40 : 150;
			attack = Attack.None;
			timer = 0;
			NPC.netUpdate = true;
		}
		return false;
	}

	private void TryAttack() {
		if (NPC.velocity.Y != 0f)
			return;
		NPC.TargetClosest(false);
		if (!NPC.HasValidTarget)
			return;
		Player player = Main.player[NPC.target];
		Vector2 gap = player.Center - NPC.Center;
		bool near = Math.Abs(gap.X) < 56f && Math.Abs(gap.Y) < 40f;
		bool far = gap.Length() is > 112f and < 480f;
		if (!near && !far || !Collision.CanHitLine(NPC.position, NPC.width, NPC.height,
			player.position, player.width, player.height))
			return;

		NPC.direction = gap.X < 0f ? -1 : 1;
		attack = near ? Attack.Punch : Attack.Throw;
		timer = 0;
		NPC.netUpdate = true;
	}

	private void ThrowRock() {
		AudioLayers.Play(CreatureAudio.KnockerThrow, NPC.Center);
		if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.HasValidTarget)
			return;
		Vector2 hand = NPC.Center + new Vector2(NPC.direction * 18f, -20f);
		Vector2 gap = Main.player[NPC.target].Center - hand;
		float ticks = Math.Max(20f, gap.Length() / RockFlightSpeed);
		// Cancels the fall over the flight, so the arc ends on the player.
		Vector2 velocity = gap / ticks - new Vector2(0f, KnockerRock.Gravity * (ticks + 1f) / 2f);
		Projectile.NewProjectile(NPC.GetSource_FromAI(), hand, velocity,
			ModContent.ProjectileType<KnockerRock>(), 14, 3f, Main.myPlayer);
	}

	public override bool ModifyCollisionData(Rectangle victimHitbox, ref int immunityCooldownSlot,
		ref MultipliableFloat damageMultiplier, ref Rectangle npcHitbox) {
		if (attack == Attack.Punch && timer >= SlamTick && timer < SlamTick + FrameTicks * 2) {
			npcHitbox.Width += Reach;
			if (NPC.direction < 0)
				npcHitbox.X -= Reach;
			damageMultiplier *= 1.5f;
		}
		return true;
	}

	public override void SendExtraAI(BinaryWriter writer) {
		writer.Write((byte)attack);
		writer.Write((byte)timer);
		writer.Write((sbyte)NPC.direction);
	}

	public override void ReceiveExtraAI(BinaryReader reader) {
		attack = (Attack)reader.ReadByte();
		timer = reader.ReadByte();
		NPC.direction = reader.ReadSByte();
	}
}
