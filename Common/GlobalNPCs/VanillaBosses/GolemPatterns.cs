using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.GlobalNPCs.Golem;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// It leaps, and its head burns: a crushing jump with fire thrown out of the floor, a volley of temple
	// fireballs, and bursts from its eyes.
	public class GolemPatterns : BossPatternNPC
	{
		private const int Damage = 34;

		protected override int BossType => NPCID.Golem;

		private static bool Enraged(NPC npc) => Health(npc) < 0.5f;

		// Outside the temple the Golem is already enraged by vanilla.
		protected override bool CanAttack(NPC npc) => npc.timeLeft > 60 && Main.player[npc.target].ZoneLihzhardTemple;

		protected override bool Calm(NPC npc) => npc.velocity.Y == 0f && !Leaping;

		protected override int Interval(NPC npc) => Enraged(npc) ? 240 : 300;

		protected override void Attack(NPC npc, Player target, int step) {
			// Without its head the body fights with its fists, its weight and the roof.
			bool headless = GolemPhases.HeadFree;
			switch (step % 6) {
				case 0: Perform(npc, StageAct.Shake, LeapTicks, (boss, _) => Leap(boss)); break;
				case 1: Perform(npc, StageAct.Mark, 120, (_, _) => Fists()); break;
				case 2: Perform(npc, StageAct.Recoil, 110, (_, _) => { if (headless) Rubble(); else Fireballs(); }); break;
				case 3: Perform(npc, StageAct.Shake, 130, (_, _) => Rubble()); break;
				case 4: Perform(npc, StageAct.Mark, 110, (_, _) => { if (headless) Fists(); else Eyes(); }); break;
				default: Perform(npc, StageAct.Recoil, 100, (_, _) => Pulse()); break;
			}
		}

		protected override void Landed(NPC npc, Player target) {
			for (int i = 1; i <= (Enraged(npc) ? 4 : 3); i++)
				for (int side = -1; side <= 1; side += 2)
					Shot(npc, ProjectileID.Fireball, npc.Bottom + new Vector2(side * npc.width * 0.5f, -24f),
						new Vector2(side * (2f + i * 1.8f), -5f - i), Damage);
		}

		// Thrown from one shoulder, then the other.
		private void Fists() => Volley(Main.expertMode ? 5 : 4, 1, 20, (boss, aim, k) => {
			Vector2 shoulder = boss.Center + new Vector2((k % 2 == 0 ? -0.5f : 0.5f) * boss.width, -20f);
			var spot = new Vector2(aim.Center.X + Main.rand.NextFloat(-90f, 90f), 0f);
			spot.Y = Ground(new Vector2(spot.X, aim.Center.Y)).Y;
			Shot(boss, ModContent.ProjectileType<TempleFist>(), shoulder, Lob(shoulder, spot, 70f, TempleFist.Gravity),
				Damage, spot.X, spot.Y);
		});

		private void Rubble() => Volley(Main.expertMode ? 12 : 9, 1, 8, (boss, aim, _) => {
			float x = aim.Center.X + Main.rand.NextFloat(-520f, 520f);
			Shot(boss, ModContent.ProjectileType<TempleRubble>(), new Vector2(x, TempleRubble.Roof(x, aim.Center.Y)),
				Vector2.Zero, Damage, Ground(new Vector2(x, aim.Center.Y)).Y, Main.rand.Next(35, 70));
		});

		// A ring of light with one gap to stand in.
		private void Pulse() => Volley(2, 1, 40, (boss, _, _) => {
			int gap = Main.rand.Next(18);
			for (int i = 0; i < 18; i++)
				if ((i - gap + 18) % 18 > 2)
					Shot(boss, ProjectileID.EyeBeam, boss.Center, (i * MathHelper.TwoPi / 18f).ToRotationVector2() * 6.5f, Damage);
		});

		private static Vector2 Head(NPC body) => body.Center + new Vector2(0f, -body.height * 0.5f - 20f);

		private void Fireballs() => Volley(Main.expertMode ? 7 : 5, 5, 15, (boss, aim, _) =>
			Shot(boss, ProjectileID.Fireball, Head(boss), Lob(Head(boss), aim.Center, 45f, 0.2f), Damage));

		private void Eyes() => Volley(Main.expertMode ? 5 : 4, 10, 22, (boss, aim, _) => {
			for (int side = -1; side <= 1; side += 2) {
				Vector2 eye = Head(boss) + new Vector2(side * 22f, 0f);
				Shot(boss, ProjectileID.EyeBeam, eye, Toward(eye, aim.Center) * 9f, Damage);
			}
		});
	}
}
