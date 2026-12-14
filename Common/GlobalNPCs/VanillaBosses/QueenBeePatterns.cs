using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Her three moves, each pushed further: level charges, a swarm from her abdomen, and stingers fired from above.
	public class QueenBeePatterns : BossPatternNPC
	{
		private const int Damage = 13;

		protected override int BossType => NPCID.QueenBee;

		// Out of the jungle she is enraged, which stays vanilla.
		protected override bool CanAttack(NPC npc) => Main.player[npc.target].ZoneJungle;

		// Her charges are fast; hovering and the stinger volley are slow.
		protected override bool Calm(NPC npc) => npc.velocity.Length() < 10f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: {
					Dash run = new(Health(npc) < 0.5f ? 4 : 3, 20f, Aim: 36, Run: 48, Level: true);
					Perform(npc, StageAct.Shake, run.Ticks, (_, _) => Charge(run));
					break;
				}
				case 1: Perform(npc, StageAct.Spin, 100, (_, _) => Swarm()); break;
				default: Perform(npc, StageAct.Rise, 190, (_, _) => Barrage()); break;
			}
		}

		private static Vector2 Abdomen(NPC npc) => npc.Center + new Vector2(-npc.direction * npc.width * 0.3f, npc.height * 0.25f);

		private void Swarm() => Volley(Main.expertMode ? 12 : 9, 5, 7, (queen, aim, i) =>
			Minion(queen, i % 2 == 0 ? NPCID.Bee : NPCID.BeeSmall, Abdomen(queen), Toward(Abdomen(queen), aim.Center) * 5f, 14));

		// She settles high above and fires bursts of three, each aimed where you are by then.
		private void Barrage() {
			Hover(new Vector2(0f, -270f), 180);
			Volley(5, 40, 30, (queen, aim, _) => {
				Vector2 from = Abdomen(queen), dir = Toward(from, aim.Center);
				for (int i = -1; i <= 1; i++)
					Dart(queen, BossStyles.Stinger, from + dir * 20f, dir.RotatedBy(i * 0.2f) * 9f, 0, Damage);
			});
		}
	}
}
