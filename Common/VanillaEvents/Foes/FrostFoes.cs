using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// The Frost Moon's three lords: the tree keeps the others alive, Santa drops presents, the queen drops ice.
public class FrostFoes : FoeMoves
{
	protected override bool Fighting => Main.snowMoon;

	protected override bool Knows(int type) => type is NPCID.Everscream or NPCID.SantaNK1 or NPCID.IceQueen;

	protected override int Damage(NPC npc) => 65;

	protected override float Sight => 1200f;

	protected override bool Begin(NPC npc, Player target) {
		switch (npc.type) {
			case NPCID.Everscream:
				Announce(npc, 45);
				Left = 45;
				Clock = 600;
				return true;
			case NPCID.SantaNK1:
				// One at each side: they land, wait and burst.
				for (int side = -1; side <= 1; side += 2)
					Shot(npc, ProjectileID.Present, target.Center + new Vector2(side * 170f, -300f), Vector2.UnitY, 30, Flight.Gift);
				Clock = 420;
				return true;
			case NPCID.IceQueen:
				for (int i = 0; i < 5; i++)
					Shot(npc, ProjectileID.IceSpike, target.Center + new Vector2((i - 2) * 60f, -260f), Vector2.Zero, 50 + i * 18, Flight.Track);
				Clock = 390;
				return true;
			default:
				return false;
		}
	}

	// The tree lights up and everything near it recovers.
	protected override void Carry(NPC npc, int ticks) {
		if (ticks != 0) return;
		foreach (NPC ally in Main.ActiveNPCs) {
			if (ally.friendly || ally.lifeMax <= 5 || ally.life >= ally.lifeMax || ally.Distance(npc.Center) > 600f) continue;
			int heal = Math.Min(ally.lifeMax - ally.life, ally.lifeMax * 6 / 100);
			ally.life += heal;
			ally.HealEffect(heal);
			ally.netUpdate = true;
		}
	}
}
