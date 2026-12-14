using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs.VanillaBosses;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.VanillaEvents.Eternia;

public partial class EterniaFoes
{
	private const int Windup = 30, Dive = 30, SplitAt = 36;

	private enum Move { None, Leap, Bombs, Javelin, Dive, Blast, Drop, Split, Mines, Wither, Bone }

	private static Move MoveOf(int type) => type switch {
		NPCID.DD2GoblinT1 or NPCID.DD2GoblinT2 or NPCID.DD2GoblinT3 => Move.Leap,
		NPCID.DD2GoblinBomberT1 or NPCID.DD2GoblinBomberT2 or NPCID.DD2GoblinBomberT3 => Move.Bombs,
		NPCID.DD2JavelinstT1 or NPCID.DD2JavelinstT2 or NPCID.DD2JavelinstT3 => Move.Javelin,
		NPCID.DD2WyvernT1 or NPCID.DD2WyvernT2 or NPCID.DD2WyvernT3 => Move.Dive,
		NPCID.DD2KoboldWalkerT2 or NPCID.DD2KoboldWalkerT3 => Move.Blast,
		NPCID.DD2KoboldFlyerT2 or NPCID.DD2KoboldFlyerT3 => Move.Drop,
		NPCID.DD2DrakinT2 or NPCID.DD2DrakinT3 => Move.Split,
		NPCID.DD2LightningBugT3 => Move.Mines,
		NPCID.DD2WitherBeastT2 or NPCID.DD2WitherBeastT3 => Move.Wither,
		NPCID.DD2SkeletonT1 or NPCID.DD2SkeletonT3 => Move.Bone,
		_ => Move.None,
	};

	protected override bool Begin(NPC npc, Player target) {
		Move move = MoveOf(npc.type);
		Vector2 toward = Toward(npc.Center, target.Center);
		float away = Math.Abs(target.Center.X - npc.Center.X);
		switch (move) {
			case Move.Leap:
				if (away is < 60f or > 320f || npc.velocity.Y != 0f) return false;
				Announce(npc, Windup);
				Mark = new Vector2(Math.Sign(toward.X) * 9f, -7f);
				Left = Windup;
				Clock = 300;
				break;
			case Move.Bombs:
				for (int i = -1; i <= 1; i++)
					Shot(npc, ProjectileID.DD2GoblinBomb, npc.Center, Lob(npc.Center, target.Center + new Vector2(i * 90f, 0f), 60f), 30, Flight.Arc);
				if (DD2Event.OngoingDifficulty >= 2)
					for (int i = -1; i <= 1; i += 2)
						Fire(npc, npc.Center, Lob(npc.Center, target.Bottom + new Vector2(i * 50f, 0f), 60f));
				Clock = 360;
				break;
			case Move.Javelin:
				// One javelin thrown high, to come down on whoever stands still.
				Shot(npc, ProjectileID.DD2JavelinHostile, npc.Center, Lob(npc.Center, target.Center, 80f), 35, Flight.Arc);
				Clock = 330;
				break;
			case Move.Dive:
				Announce(npc, Windup);
				Left = Windup + Dive;
				Mark = toward * 12f;
				Clock = 420;
				break;
			case Move.Drop:
				if (away > 200f || npc.Center.Y > target.Center.Y - 40f) return false;
				Shot(npc, ProjectileID.DD2GoblinBomb, npc.Bottom, new Vector2(0f, 2f), 20, Flight.Arc);
				Clock = 90;
				break;
			case Move.Split:
				Shot(npc, ProjectileID.DD2BetsyFireball, npc.Center, toward * 7f, Windup);
				Mark = npc.Center + toward * 7f * SplitAt;
				Left = Windup + SplitAt;
				Clock = 420;
				break;
			case Move.Mines:
				// Charged motes left floating where it flew.
				for (int i = 0; i < 6; i++)
					Shot(npc, ProjectileID.Electrosphere, npc.Center, (i * MathHelper.TwoPi / 6f).ToRotationVector2() * 7f, 20, Flight.Mine);
				Clock = 480;
				break;
			case Move.Wither:
				Announce(npc, 45, BossTell.Kind.Call);
				Left = 45;
				Clock = 420;
				break;
			case Move.Bone:
				Shot(npc, ProjectileID.SkeletonBone, npc.Center, toward * 8f, 30, Flight.Boomerang);
				Clock = 300;
				break;
			default:
				return false;
		}
		return true;
	}

	// The moves that unfold over time; `ticks` is what remains after this one.
	protected override void Carry(NPC npc, int ticks) {
		switch (MoveOf(npc.type)) {
			case Move.Leap when ticks == 0:
				npc.velocity = Mark;
				npc.netUpdate = true;
				break;
			case Move.Dive when ticks < Dive:
				npc.velocity = Mark;
				npc.netUpdate |= ticks % 3 == 0;
				if (ticks % 8 == 0) Fire(npc, npc.Center, Vector2.Zero);
				break;
			case Move.Split when ticks == 0:
				// Where the fireball has got to, it throws off two more.
				Vector2 way = Toward(npc.Center, Mark);
				for (int i = -1; i <= 1; i += 2)
					Shot(npc, ProjectileID.DD2BetsyFireball, Mark, way.RotatedBy(i * 0.5f) * 7f, 0);
				break;
			case Move.Wither when ticks == 0:
				State = 20;
				npc.netUpdate = true;
				foreach (Player player in Main.ActivePlayers) {
					if (player.dead || player.Distance(npc.Center) > 260f) continue;
					if (Main.netMode == NetmodeID.SinglePlayer) player.AddBuff(BuffID.Slow, 120);
					else NetMessage.SendData(MessageID.AddPlayerBuff, player.whoAmI, -1, null, player.whoAmI, BuffID.Slow, 120);
				}
				break;
		}
	}

	// The withering pulse, seen as a ring of rot running outward.
	protected override void Show(NPC npc) {
		if (MoveOf(npc.type) != Move.Wither || State <= 0 || Main.dedServ) return;
		float radius = 260f * (1f - State / 20f);
		for (int i = 0; i < 24; i++)
			Dust.NewDustPerfect(npc.Center + (i * MathHelper.TwoPi / 24f).ToRotationVector2() * radius, DustID.CursedTorch, Vector2.Zero, 0, default, 1.6f).noGravity = true;
	}
}

// The army's own shots hit as much harder as its bodies do.
public class EterniaFoeShots : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) => projectile.type is
		ProjectileID.DD2JavelinHostile or ProjectileID.DD2JavelinHostileT3 or ProjectileID.DD2GoblinBomb
		or ProjectileID.DD2DrakinShot or ProjectileID.DD2LightningBugZap or ProjectileID.DD2OgreSpit
		or ProjectileID.DD2OgreStomp or ProjectileID.DD2OgreSmash or ProjectileID.DD2BetsyFireball
		or ProjectileID.DD2BetsyFlameBreath or ProjectileID.DD2DarkMageBolt;

	public override void ModifyHitPlayer(Projectile projectile, Player target, ref Player.HurtModifiers modifiers) =>
		modifiers.SourceDamage *= EterniaCreatures.Toughness;

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		if (projectile.hostile) modifiers.SourceDamage *= EterniaCreatures.Toughness;
	}
}
