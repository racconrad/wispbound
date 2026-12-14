using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.Temple;

namespace Wispbound.Common.GlobalNPCs.Temple;

/// <summary>
/// One move for each temple creature: the lizard leaps over its prey and throws fire from its hand, the crawler
/// spits venom, the serpent coils and lunges.
/// </summary>
public class TempleAttacks : GlobalNPC
{
	private const int Windup = 34, Damage = 28;
	// Counts up through the move; 0 while resting. The server starts it and clients follow.
	private int clock, rest = 120;
	private Vector2 aim;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => TempleHunters.Hunts(npc.type);

	internal bool Busy => clock > 0;

	private static int Length(int type) => type switch {
		NPCID.Lihzahrd => Windup + 55, NPCID.FlyingSnake => Windup + 36, _ => Windup + 14,
	};

	public override void PostAI(NPC npc) {
		if (!npc.HasValidTarget) {
			clock = 0;
			return;
		}
		Player target = Main.player[npc.target];
		if (clock == 0) {
			Consider(npc, target);
			return;
		}
		switch (npc.type) {
			case NPCID.Lihzahrd: Leap(npc, target); break;
			case NPCID.LihzahrdCrawler: Spit(npc, target); break;
			default: Lunge(npc, target); break;
		}
		if (++clock > Length(npc.type)) {
			clock = 0;
			rest = 200;
			npc.netUpdate = true;
		}
	}

	private void Consider(NPC npc, Player target) {
		if (rest > 0) rest--;
		if (rest > 0 || Main.netMode == NetmodeID.MultiplayerClient || !TempleHunters.InTemple(npc)) return;
		if (npc.type != NPCID.FlyingSnake && npc.velocity.Y != 0f) return;
		if (Vector2.Distance(npc.Center, target.Center) > 400f
			|| !Collision.CanHitLine(npc.position, npc.width, npc.height, target.position, target.width, target.height))
			return;
		rest = Main.rand.Next(40);
		clock = 1;
		npc.netUpdate = true;
	}

	private void Leap(NPC npc, Player target) {
		Vector2 hand = npc.Center + new Vector2(npc.direction * 12f, -6f);
		if (clock < Windup) {
			npc.velocity.X = 0f;
			Glint(hand, DustID.Torch);
			return;
		}
		if (clock == Windup) {
			// Up and past the prey, landing on its far side.
			Vector2 over = target.Center + new Vector2(npc.direction * 90f, 0f);
			aim = BossPatternNPC.Lob(npc.Center, over, 50f, 0.3f);
			npc.velocity = aim;
			SoundEngine.PlaySound(SoundID.Zombie37, npc.Center);
		}
		if (clock > Windup && !npc.collideX) npc.velocity.X = aim.X;
		if (clock < Windup + 26) Glint(hand, DustID.Torch);
		if (clock != Windup + 26) return;
		SoundEngine.PlaySound(SoundID.Item20, hand);
		if (Main.netMode != NetmodeID.MultiplayerClient)
			Projectile.NewProjectile(npc.GetSource_FromAI(), hand, hand.DirectionTo(target.Center) * 8f,
				ProjectileID.Fireball, Damage, 2f, Main.myPlayer);
	}

	private void Spit(NPC npc, Player target) {
		npc.velocity.X = 0f;
		Vector2 mouth = npc.Center + new Vector2(npc.direction * 14f, -6f);
		if (clock < Windup) Glint(mouth, DustID.Venom);
		if (clock != Windup) return;
		SoundEngine.PlaySound(SoundID.Item17, mouth);
		if (Main.netMode != NetmodeID.MultiplayerClient)
			Projectile.NewProjectile(npc.GetSource_FromAI(), mouth, BossPatternNPC.Lob(mouth, target.Center, 40f, TempleVenom.Gravity),
				ModContent.ProjectileType<TempleVenom>(), Damage, 2f, Main.myPlayer);
	}

	private void Lunge(NPC npc, Player target) {
		if (clock < Windup) {
			// Winds itself into a tight circle before it goes.
			npc.velocity = (clock * 0.42f).ToRotationVector2() * 3f;
			Glint(npc.Center + (clock * 0.42f).ToRotationVector2() * 20f, DustID.Venom);
			return;
		}
		if (clock == Windup) {
			aim = npc.DirectionTo(target.Center) * 11f;
			SoundEngine.PlaySound(SoundID.Item24, npc.Center);
		}
		npc.velocity = aim;
		npc.direction = npc.spriteDirection = aim.X < 0f ? -1 : 1;
	}

	private static void Glint(Vector2 at, int dust) {
		if (Main.dedServ) return;
		Dust spark = Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(6f, 6f), dust, Vector2.Zero, 0, default, 1.4f);
		spark.noGravity = true;
	}

	public override void SendExtraAI(NPC npc, BitWriter bits, BinaryWriter writer) {
		writer.Write((short)clock);
		writer.WriteVector2(aim);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bits, BinaryReader reader) {
		clock = reader.ReadInt16();
		aim = reader.ReadVector2();
	}
}
