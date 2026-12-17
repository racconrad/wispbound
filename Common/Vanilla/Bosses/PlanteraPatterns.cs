using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	// Closed bulb: seed bursts and bouncing thorn balls. Once it opens it hunts: spores and lunges.
	public class PlanteraPatterns : BossPatternNPC
	{
		private const int Damage = 30;
		private static readonly Dash Lunges = new(3, 17f, Aim: 36, Run: 26, Brake: 30);

		protected override int BossType => NPCID.Plantera;

		private static bool Open(NPC npc) => Health(npc) < 0.5f;

		protected override bool CanAttack(NPC npc) => npc.timeLeft > 60;

		// Plantera charges fast; hovering and drifting stay well below this speed.
		protected override bool Calm(NPC npc) => npc.velocity.LengthSquared() < 8f * 8f;

		protected override int Interval(NPC npc) => Open(npc) ? 260 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (step % 2 == 0) {
				if (Open(npc)) Gesture(npc, StageAct.Recoil, Lunges.Ticks, (_, _) => Charge(Lunges));
				else Plain(npc, StageAct.Shake, 130, (_, _) => Seeds());
			}
			else if (Open(npc)) Summon(npc, StageAct.Spin, 110, (_, _) => Spores());
			else Plain(npc, StageAct.Rise, 150, (_, _) => Flowers());
		}

		// Three bursts of seeds, the poison ones in the middle.
		private void Seeds() => Volley(12, 5, 10, (boss, aim, i) => {
			Vector2 dir = Toward(boss.Center, aim.Center).RotatedBy((i % 4 - 1.5f) * 0.14f);
			Shot(boss, i % 4 is 1 or 2 ? ProjectileID.PoisonSeedPlantera : ProjectileID.SeedPlantera, boss.Center + dir * 50f, dir * 11f, Damage);
		});

		// Flowers open around the player and shed petals that sway down.
		private void Flowers() => Volley(4, 1, 28, (boss, aim, _) => {
			Vector2 heart = aim.Center + new Vector2(Main.rand.NextFloat(-360f, 360f), Main.rand.NextFloat(-320f, -180f));
			TellAt(boss, heart, 26, BossTell.Kind.Sprout);
			for (int i = 0; i < 7; i++) {
				Vector2 petal = heart + (i * MathHelper.TwoPi / 7f).ToRotationVector2() * 46f;
				Shot(boss, ModContent.ProjectileType<FallingPetal>(), petal, Vector2.Zero, Damage, i);
			}
		});

		private void Spores() => Volley(10, 5, 9, (boss, _, i) => {
			Vector2 dir = (i * MathHelper.TwoPi / 10f).ToRotationVector2();
			Hatch(boss, NPCID.Spore, boss.Center + dir * 60f, dir * 5f, 12);
		});
	}
}
