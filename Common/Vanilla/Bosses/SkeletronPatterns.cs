using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// It fights with its hands and its spinning head: a slam, a sweep and a clap while it has them; as they
	// fall it spits skulls, and with none left it spins at you. The hand moves live in SkeletronPatterns.Hands.cs.
	public partial class SkeletronPatterns : BossPatternNPC
	{
		private const int Damage = 14;
		private static readonly Dash Ram = new(3, 18f, Aim: 40, Run: 26, Brake: 36, Spin: true);

		protected override int BossType => NPCID.SkeletronHead;

		// ai[1] of 2 or more is the daytime rage and despawn, which stay vanilla.
		protected override bool CanAttack(NPC npc) => npc.ai[1] < 2f;

		// Never on top of its own spin.
		protected override bool Calm(NPC npc) => npc.ai[1] == 0f && move == Move.None && !Dashing;

		protected override int Interval(NPC npc) => HandCount(npc) switch { 2 => 330, 1 => 290, _ => 260 };

		protected override void Watch(NPC npc, Player target) => TickHands(npc, target);

		protected override void Attack(NPC npc, Player target, int step) {
			switch (HandCount(npc)) {
				case 2:
					if (step % 3 == 0) Gesture(npc, StageAct.Recoil, 100, Slam);
					else if (step % 3 == 1) Gesture(npc, StageAct.Shake, 100, Sweep);
					else Gesture(npc, StageAct.Rise, 130, Clap);
					break;
				case 1:
					if (step % 3 == 0) Gesture(npc, StageAct.Recoil, 100, Slam);
					else if (step % 3 == 1) Gesture(npc, StageAct.Shake, 100, Sweep);
					else Gesture(npc, StageAct.Mark, 110, (_, _) => SpitSkulls());
					break;
				default:
					if (step % 2 == 0) Gesture(npc, StageAct.Spin, Ram.Ticks, (boss, _) => { Charge(Ram); Tell(boss, Ram.Ticks, BossTell.Kind.Glint); });
					else Gesture(npc, StageAct.Mark, 110, (_, _) => SpitSkulls());
					break;
			}
		}

		private void SpitSkulls() => Volley(Main.expertMode ? 6 : 4, 5, 16, (head, aim, _) =>
			Shot(head, ProjectileID.Skull, head.Center, Toward(head.Center, aim.Center) * 4.5f, Damage, -1f));
	}
}
