using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;

namespace Wispbound.Common.VanillaEvents;

// The pirates' officers and their birds; the ship's own moves are in DutchmanPatterns.
public class PirateFoes : FoeMoves
{
	protected override bool Fighting => Main.invasionType == InvasionID.PirateInvasion && Main.invasionSize > 0;

	protected override bool Knows(int type) => type is NPCID.PirateCaptain or NPCID.PirateDeadeye or NPCID.Parrot;

	protected override int Damage(NPC npc) => 25;

	protected override bool Begin(NPC npc, Player target) {
		Vector2 toward = Toward(npc.Center, target.Center);
		switch (npc.type) {
			case NPCID.PirateCaptain:
				// A loose cannonball that keeps bouncing across the deck.
				Shot(npc, ProjectileID.CannonballHostile, npc.Center, new Vector2(toward.X * 6f, -5f), 30, Flight.Bouncer);
				Clock = 300;
				return true;
			case NPCID.PirateDeadeye:
				// A long aim and one very fast ball: move once the ring closes.
				Announce(npc, 60);
				Shot(npc, ProjectileID.BulletDeadeye, npc.Center, toward * 18f, 60);
				Clock = 300;
				return true;
			case NPCID.Parrot:
				for (int i = 0; i < 3; i++)
					Shot(npc, ProjectileID.HarpyFeather, target.Center + new Vector2((i - 1) * 90f + Main.rand.NextFloat(-30f, 30f), -300f),
						Vector2.UnitY, 30 + i * 12, Flight.Drift);
				Clock = 330;
				return true;
			default:
				return false;
		}
	}
}
