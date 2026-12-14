using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Each attack belongs to a part of the wall: the eyes fire laser bursts, the mouth spits leeches,
	// or it tears loose a pack of the Hungry.
	public class WallOfFleshPatterns : BossPatternNPC
	{
		private const int Damage = 22;

		protected override int BossType => NPCID.WallofFlesh;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 290 : 360;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 3) {
				case 0: Perform(npc, StageAct.Mark, 110, (wall, _) => Eyes(wall)); break;
				case 1: Perform(npc, StageAct.Recoil, 100, (_, _) => Leeches()); break;
				default: Perform(npc, StageAct.Shake, 100, (_, _) => Hungry()); break;
			}
		}

		// One eye empties a burst, then the other.
		private void Eyes(NPC npc) {
			int order = 0;
			foreach (NPC eye in Main.ActiveNPCs) {
				if (eye.type != NPCID.WallofFleshEye) continue;
				int index = eye.whoAmI;
				Volley(Health(npc) < 0.5f ? 6 : 4, 1 + order++ * 45, 9, (wall, aim, _) => {
					NPC from = Main.npc[index];
					if (!from.active || from.type != NPCID.WallofFleshEye) return;
					Vector2 dir = Toward(from.Center, aim.Center);
					Shot(wall, ProjectileID.EyeLaser, from.Center + dir * 30f, dir * 10f, Damage);
				});
			}
		}

		private static Vector2 Mouth(NPC wall, Player target) =>
			wall.Center + new Vector2(target.Center.X >= wall.Center.X ? wall.width * 0.5f : -wall.width * 0.5f, 0f);

		private void Leeches() => Volley(3, 10, 28, (wall, aim, _) =>
			Minion(wall, NPCID.LeechHead, Mouth(wall, aim), Toward(Mouth(wall, aim), aim.Center) * 6f, 3));

		private void Hungry() => Volley(Main.expertMode ? 6 : 4, 5, 12, (wall, aim, _) =>
			Minion(wall, NPCID.TheHungryII, Mouth(wall, aim),
				Toward(Mouth(wall, aim), aim.Center).RotatedBy(Main.rand.NextFloat(-0.6f, 0.6f)) * 8f, 7));
	}
}
