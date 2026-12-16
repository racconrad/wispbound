using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// The head's spinning ram, a ring of bombs that closes on the player, and its blades flung in turns.
	public class SkeletronPrimePatterns : BossPatternNPC
	{
		private const int Damage = 24, Aim = 40, Run = 20, Rest = 20;
		private static readonly Dash Ram = new(3, 20f, Aim: 40, Run: 28, Brake: 32, Spin: true);

		protected override int BossType => NPCID.SkeletronPrime;

		protected override bool CanAttack(NPC npc) => !Main.dayTime;

		// Its spinning charges are fast; hover speeds stay below this.
		protected override bool Calm(NPC npc) => npc.velocity.LengthSquared() < 81f;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 270 : 330;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Spin, Ram.Ticks, (_, _) => Charge(Ram)); break;
				case 2 when Blades(npc).Count > 0: Perform(npc, StageAct.Recoil, 200, (_, _) => Fling()); break;
				default: Perform(npc, StageAct.Mark, 140, (_, _) => BombRings(Health(npc) < 0.5f ? 3 : 2)); break;
			}
		}

		protected override void DuringDash(NPC npc, Player target, int tick) {
			if (tick == 0) Trail(npc, MechTrail.Look.Prime, Ram.Run);
		}

		private static List<NPC> Blades(NPC head) {
			List<NPC> blades = new();
			foreach (NPC part in Main.ActiveNPCs)
				if (part.type is NPCID.PrimeSaw or NPCID.PrimeVice && (int)part.ai[1] == head.whoAmI) blades.Add(part);
			return blades;
		}

		// Each ring leaves a gap to slip through, turned from the last one.
		private void BombRings(int rings) => Volley(rings, 1, 45, (npc, target, wave) => {
			const int Count = 16;
			int gap = (wave * 6 + 2) % Count;
			for (int i = 0; i < Count; i++) {
				if ((i - gap + Count) % Count < 3) continue;
				Vector2 out_ = (i * MathHelper.TwoPi / Count).ToRotationVector2();
				Dart(npc, BossStyles.PrimeRing, target.Center + out_ * 380f, -out_ * 5f, 40, Damage);
			}
		});

		private void Fling() => Volley(4, 1, 40, (npc, target, turn) => {
			List<NPC> blades = Blades(npc);
			if (blades.Count == 0) return;
			NPC blade = blades[turn % blades.Count];
			Carry(npc, blade, Toward(blade.Center, target.Center) * 34f, Aim, Run, Aim + Run + Rest, Damage);
		});
	}
}
