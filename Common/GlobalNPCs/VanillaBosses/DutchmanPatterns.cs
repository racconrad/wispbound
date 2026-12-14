using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Events;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The Flying Dutchman: its guns firing in turn, cannonballs from the rigging, an anchor that splinters, and a
	// boarding party once half its guns are gone. The hull cannot be hurt; its four cannons are its life.
	public class DutchmanPatterns : ArmyBossPatterns
	{
		private const int Damage = 30, Boarders = 8;
		private bool boarded;

		protected override int BossType => NPCID.PirateShip;

		protected override int Interval(NPC npc) => boarded ? 240 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (!boarded && NPC.CountNPCS(NPCID.PirateShipCannon) <= 2) {
				boarded = true;
				Perform(npc, StageAct.Shake, 60, Board);
				return;
			}
			if (step % 3 == 0) Perform(npc, StageAct.Shake, 100, (_, _) => Volley(6, 0, 14, Fire));
			else if (step % 3 == 1) Perform(npc, StageAct.Rise, 130, (_, _) => Volley(8, 0, 12, Bombard));
			else Perform(npc, StageAct.Rise, 120, Anchor);
		}

		private static void Ball(NPC ship, int sprite, Vector2 at, Vector2 velocity, int delay, Flight flight) =>
			FoeShot.Spawn(ship, sprite, at, velocity, delay, flight, Damage);

		// One gun at a time, each aimed where the player is as it fires.
		private static void Fire(NPC ship, Player aim, int i) {
			Vector2 muzzle = ship.Center + new Vector2(Main.rand.NextFloat(-160f, 160f), 40f);
			Ball(ship, ProjectileID.CannonballHostile, muzzle, Toward(muzzle, aim.Center) * 9f, 20, Flight.Straight);
		}

		// Each ball hangs over the spot it will fall on.
		private static void Bombard(NPC ship, Player aim, int i) => Ball(ship, ProjectileID.CannonballHostile,
			aim.Center + new Vector2(Main.rand.NextFloat(-280f, 280f), -420f), new Vector2(0f, 3f), 40, Flight.Arc);

		private static void Anchor(NPC ship, Player aim) =>
			Ball(ship, ProjectileID.Anchor, aim.Center - new Vector2(0f, 420f), new Vector2(0f, 4f), 40, Flight.Cluster);

		private static void Board(NPC ship, Player aim) {
			for (int side = -1; side <= 1; side += 2) {
				Vector2 deck = aim.Center + new Vector2(side * 260f, -240f);
				Minion(ship, NPCID.PirateCorsair, deck, Vector2.Zero, Boarders);
				Minion(ship, NPCID.PirateDeckhand, deck + new Vector2(side * 40f, 0f), Vector2.Zero, Boarders);
			}
		}
	}
}
