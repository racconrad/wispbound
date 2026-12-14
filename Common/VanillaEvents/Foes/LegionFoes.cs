using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// The Frost Legion's mobsters: cold shots, a flurry of stabs and a snowball that grows as it rolls.
public class LegionFoes : FoeMoves
{
	private const float Toughness = 1.2f;
	private const int Stabs = 3, Beat = 20;

	protected override bool Fighting => Main.invasionType == InvasionID.SnowLegion && Main.invasionSize > 0;

	protected override bool Knows(int type) => type is NPCID.SnowmanGangsta or NPCID.MisterStabby or NPCID.SnowBalla;

	protected override int Damage(NPC npc) => 30;

	public override void SetDefaults(NPC npc) {
		npc.lifeMax = (int)(npc.lifeMax * Toughness);
		npc.damage = (int)(npc.damage * Toughness);
	}

	protected override bool Begin(NPC npc, Player target) {
		Vector2 toward = Toward(npc.Center, target.Center);
		switch (npc.type) {
			case NPCID.SnowmanGangsta:
				Shot(npc, ProjectileID.SnowBallHostile, npc.Center, toward * 8f, 30, Flight.Chill);
				Clock = 300;
				return true;
			case NPCID.MisterStabby:
				if (Math.Abs(target.Center.X - npc.Center.X) > 320f) return false;
				Announce(npc, 30);
				Mark = target.Center;
				Left = 30 + Stabs * Beat;
				Clock = 360;
				return true;
			case NPCID.SnowBalla:
				Shot(npc, ProjectileID.SnowBallHostile, npc.Center, new Vector2(Math.Sign(toward.X) * 4f, -2f), 30, Flight.Roller);
				Clock = 360;
				return true;
			default:
				return false;
		}
	}

	// Each stab turns to where the victim is by then.
	protected override void Carry(NPC npc, int ticks) {
		if (ticks >= Stabs * Beat || ticks % Beat != 0) return;
		Player target = Main.player[Player.FindClosest(npc.position, npc.width, npc.height)];
		npc.velocity = new Vector2(Math.Sign(target.Center.X - npc.Center.X) * 10f, -3f);
		npc.netUpdate = true;
	}
}
