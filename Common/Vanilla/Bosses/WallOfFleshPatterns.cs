using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// Everything it throws is its own flesh: chunks from the mouth, veins from the floor, eyes torn loose and bile.
	public class WallOfFleshPatterns : BossPatternNPC
	{
		private const int Damage = 22;

		protected override int BossType => NPCID.WallofFlesh;

		protected override int Interval(NPC npc) => Health(npc) < 0.5f ? 290 : 360;

		protected override void Attack(NPC npc, Player target, int step) {
			switch (step % 4) {
				case 0: Gesture(npc, StageAct.Recoil, 110, (wall, _) => Vomit(wall)); break;
				case 1: Plain(npc, StageAct.Shake, 120, Veins); break;
				case 2: Plain(npc, StageAct.Mark, 130, (wall, _) => LooseEyes(wall)); break;
				default: Gesture(npc, StageAct.Recoil, 100, (_, _) => Bile()); break;
			}
		}

		private static Vector2 Mouth(NPC wall, Player target) =>
			wall.Center + new Vector2(target.Center.X >= wall.Center.X ? wall.width * 0.5f : -wall.width * 0.5f, 0f);

		private void Spit(NPC wall, WallGore.Kind kind, Vector2 at, Vector2 velocity) =>
			Projectile.NewProjectile(wall.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<WallGore>(),
				Scaled(wall, Damage), 0f, Main.myPlayer, (int)kind);

		// Chunks in arcs, each falling a step further along than the last.
		private void Vomit(NPC npc) => Volley(Health(npc) < 0.5f ? 8 : 5, 1, 9, (wall, aim, i) => {
			Vector2 mouth = Mouth(wall, aim), to = aim.Center + new Vector2((i - 3) * 70f, 0f);
			Spit(wall, WallGore.Kind.Chunk, mouth, Lob(mouth, to, 55f, WallGore.Weight));
			SoundEngine.PlaySound(SoundID.NPCDeath13, mouth);
		});

		// Veins break out of the floor under and around the player, one after another.
		private void Veins(NPC wall, Player target) {
			float centre = target.Center.X;
			Volley(5, 1, 10, (boss, aim, i) => {
				float side = (i + 1) / 2 * (i % 2 == 0 ? -1f : 1f);
				Spit(boss, WallGore.Kind.Vein, Ground(new Vector2(centre + side * 110f, aim.Center.Y)), Vector2.Zero);
			});
		}

		// Eyes tear loose, hang, look and ram.
		private void LooseEyes(NPC wall) => Volley(Main.expertMode ? 4 : 3, 1, 16, (boss, aim, i) => {
			Vector2 from = Mouth(boss, aim) + new Vector2(0f, (i - 1.5f) * 130f);
			Spit(boss, WallGore.Kind.Eye, from, Toward(from, aim.Center).RotatedByRandom(0.8f) * 8f);
		});

		private void Bile() => Volley(3, 1, 18, (wall, aim, i) => {
			Vector2 mouth = Mouth(wall, aim);
			Spit(wall, WallGore.Kind.Bile, mouth, Lob(mouth, aim.Center + new Vector2((i - 1) * 190f, 40f), 60f, WallGore.Weight));
			SoundEngine.PlaySound(SoundID.Item85, mouth);
		});
	}
}
