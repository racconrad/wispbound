using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// A burrower that spits: vile spit from the mouth, rot shed along the body, and an ambush from straight below.
	public class EaterOfWorldsPatterns : BossPatternNPC
	{
		private const int Damage = 12, Dive = 70, Surface = 44;
		private int ambush;
		private Vector2 spot;

		protected override int BossType => NPCID.EaterofWorldsHead;

		// Once the worm splits every head is an instance: only the lowest one attacks.
		protected override bool CanAttack(NPC npc) {
			for (int i = 0; i < npc.whoAmI; i++)
				if (Main.npc[i].active && Main.npc[i].type == npc.type) return false;
			return true;
		}

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 260 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Recoil, 90, (_, _) => Spit()); break;
				case 1: Perform(npc, StageAct.Rise, Dive + Surface, (_, aim) => { ambush = 1; spot = aim.Center; }); break;
				default: Perform(npc, StageAct.Shake, 130, (_, _) => Shed()); break;
			}
		}

		private void Spit() => Volley(Main.expertMode ? 4 : 3, 5, 20, (head, aim, _) => {
			Vector2 dir = Toward(head.Center, aim.Center);
			Minion(head, NPCID.VileSpit, head.Center + dir * 30f, dir * 7f, 6);
		});

		// It digs under the player, the ground there warns, and it comes up through it.
		protected override void Watch(NPC npc, Player target) {
			if (ambush == 0) return;
			if (ambush < Dive - 25) spot = target.Center;
			if (ambush == Dive - 25)
				Line(npc, BossStyles.CorruptEruption, Ground(spot), -Vector2.UnitY, 2000f, 45, Damage);
			if (ambush < Dive) {
				Vector2 under = spot + new Vector2(0f, 520f) - npc.Center;
				npc.velocity = under.Length() > 20f ? Vector2.Normalize(under) * 20f : under;
			}
			else npc.velocity = new Vector2(npc.velocity.X * 0.9f, -22f);
			npc.netUpdate |= ambush % 3 == 0;
			if (++ambush > Dive + Surface) ambush = 0;
		}

		// Every third segment spits as the wave runs down the body.
		private void Shed() {
			List<int> segments = new();
			foreach (NPC other in Main.ActiveNPCs)
				if (other.type == NPCID.EaterofWorldsBody) segments.Add(other.whoAmI);
			for (int k = 0; k < segments.Count; k += 3) {
				int index = segments[k];
				Later(10 + k * 2, (head, aim) => {
					NPC segment = Main.npc[index];
					if (!segment.active || segment.type != NPCID.EaterofWorldsBody) return;
					Dart(head, BossStyles.CorruptSpit, segment.Center, Toward(segment.Center, aim.Center) * 5f, 0, Damage);
				});
			}
		}
	}
}
