using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Items.Fae.Unseelie;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

public abstract partial class UnseelieFaeBase : ModNPC
{
	protected abstract Color GlowColor { get; }
	protected abstract int AccessoryDropType { get; }
	protected virtual float HoverSpeed => 3.8f;
	protected virtual float ChargeSpeed => 6.8f;
	protected virtual bool EmitLightAndDust => true;
	// What sets each fairy's attack apart: how far it waits, whether it rushes in, and how many times.
	protected virtual float HoverDistance => 110f;
	protected virtual bool Charges => true;
	protected virtual int Lunges => 1;
	// Called once when the wind-up ends.
	protected virtual void Strike(Player target) { }

	public override void SetStaticDefaults() => Main.npcFrameCount[Type] = 4;

	public override void SetDefaults() {
		NPC.CloneDefaults(NPCID.Pixie);
		NPC.aiStyle = -1;
		AIType = 0;
		AnimationType = 0;
		NPC.width = 28;
		NPC.height = 28;
		NPC.noGravity = true;
		NPC.HitSound = SoundID.NPCHit5;
		NPC.DeathSound = SoundID.NPCDeath7;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot) {
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FaeDust>(), 1, 1, 3));
		npcLoot.Add(ItemDropRule.Common(AccessoryDropType, 50));
	}

	public override void AI() {
		NPC.TargetClosest(true);
		NPC.localAI[0] += 0.09f;

		if (EmitLightAndDust) {
			Lighting.AddLight(NPC.Center, GlowColor.ToVector3() * 0.65f);
			if (Main.netMode != NetmodeID.Server) Sparkle();
		}

		if (!NPC.HasValidTarget) {
			NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(NPC.direction * 1.4f, -0.6f), 0.05f);
			NPC.EncourageDespawn(10);
			return;
		}

		Player target = Main.player[NPC.target];
		Vector2 toTarget = target.Center - NPC.Center;
		float dist = toTarget.Length();
		NPC.ai[0]++;

		// Hover cycle (0..120), brief windup (120..144), swift charge (144..186).
		if (NPC.ai[0] < 120f) {
			Vector2 hoverGoal = target.Center + new Vector2(toTarget.X < 0f ? HoverDistance : -HoverDistance, -56f + MathF.Sin(NPC.localAI[0]) * 28f);
			Vector2 desired = (hoverGoal - NPC.Center).SafeNormalize(Vector2.Zero) * HoverSpeed;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
		}
		else if (NPC.ai[0] < 144f) {
			NPC.velocity *= 0.88f;
			if (NPC.ai[0] == 143f && Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 dir = dist > 1f ? toTarget / dist : Vector2.UnitX * NPC.direction;
				NPC.ai[1] = dir.X;
				NPC.ai[2] = dir.Y;
				NPC.netUpdate = true;
			}
		}
		else if (NPC.ai[0] < 186f && !Charges) {
			if (NPC.ai[0] == 144f) Strike(target);
			NPC.velocity *= 0.92f;
		}
		else if (NPC.ai[0] < 186f) {
			if (NPC.ai[0] == 144f) Strike(target);
			Vector2 chargeDir = new(NPC.ai[1], NPC.ai[2]);
			if (chargeDir.LengthSquared() < 0.01f)
				chargeDir = toTarget.SafeNormalize(Vector2.UnitX);
			NPC.velocity = Vector2.Lerp(NPC.velocity, chargeDir * ChargeSpeed, 0.14f);
		}
		// Further lunges go straight back to the wind-up, aiming again.
		else if (++NPC.localAI[1] < Lunges) {
			NPC.ai[0] = 128f;
		}
		else {
			NPC.localAI[1] = 0f;
			NPC.ai[0] = 0f;
		}

		if (!NPC.noTileCollide) {
			if (NPC.collideX) NPC.velocity.X = -NPC.velocity.X * 0.7f;
			if (NPC.collideY) NPC.velocity.Y = -NPC.velocity.Y * 0.7f;
		}

		if (MathF.Abs(NPC.velocity.X) > 0.2f)
			NPC.direction = NPC.velocity.X > 0f ? 1 : -1;
		NPC.rotation = MathHelper.Clamp(NPC.velocity.X * 0.04f, -0.35f, 0.35f);
		PostUnseelieAI(target);
	}

	protected virtual void PostUnseelieAI(Player target) { }

	public override void FindFrame(int frameHeight) {
		NPC.spriteDirection = NPC.direction;
		NPC.frameCounter += NPC.ai[0] >= 120f ? 1.6 : 1.0;
		if (NPC.frameCounter >= 5.0) {
			NPC.frameCounter = 0.0;
			NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * 4);
		}
	}
}
