using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// The fire twin: burning globs, cursed geysers under the player, and a long chain of charges that leave fire.
	// It opens later and waits longer than Retinazer so the twins take turns.
	public class SpazmatismPatterns : BossPatternNPC
	{
		private const int Damage = 22;
		private static readonly Dash Lunges = new(5, 25f, Aim: 20, Run: 18, Brake: 18, Face: true);
		private int age;

		protected override int BossType => NPCID.Spazmatism;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		protected override void Watch(NPC npc, Player target) => age++;

		protected override bool Calm(NPC npc) => age > 300 && npc.velocity.LengthSquared() < 81f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 300 : 360;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Shake, 180, (_, _) => Globs(Health(npc) < 0.5f ? 9 : 6)); break;
				case 1: Perform(npc, StageAct.Recoil, 170, (_, _) => Geysers(Health(npc) < 0.5f ? 5 : 3)); break;
				default: Perform(npc, StageAct.Spin, Lunges.Ticks, (_, _) => Charge(Lunges)); break;
			}
		}

		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (tick == 0) Trail(npc, MechTrail.Look.Spazmatism, Lunges.Run);
			if (tick % 5 == 2) Hazard(npc, MechCharge.Kind.Glob, npc.Center, Vector2.Zero, 0, 20, Damage);
		}

		private void Globs(int count) => Volley(count, 1, 10, (boss, aim, _) => {
			Vector2 dir = Toward(boss.Center, aim.Center);
			boss.rotation = dir.ToRotation() - MathHelper.PiOver2;
			Vector2 from = boss.Center + dir * 80f;
			Vector2 to = aim.Center + new Vector2(Main.rand.NextFloat(-260f, 260f), Main.rand.NextFloat(-60f, 60f));
			Hazard(boss, MechCharge.Kind.Glob, from, Lob(from, to, 55f, 0.25f), 55, 0, Damage);
		});

		// Three rows of columns, each centred where the player has run to.
		private void Geysers(int count) => Volley(3, 1, 45, (boss, aim, _) => {
			for (int i = 0; i < count; i++)
				Hazard(boss, MechCharge.Kind.Geyser, Ground(aim.Center + new Vector2((i - count / 2) * 170f, 0f)), Vector2.Zero, 0, 45, Damage);
		});
	}
}
