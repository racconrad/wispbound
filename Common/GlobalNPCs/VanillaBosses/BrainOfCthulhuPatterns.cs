using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// First its creepers swoop in a volley. Exposed, it does what it is known for: it vanishes, reappears beside you
	// and lunges, or surrounds you with copies of itself.
	public class BrainOfCthulhuPatterns : BossPatternNPC
	{
		private const int Damage = 12, Mark = 45;
		private static readonly Dash Lunge = new(1, 17f, Aim: 22, Run: 30);

		protected override int BossType => NPCID.BrainofCthulhu;

		// Its illusions are the same type, so only the lowest index attacks.
		protected override bool CanAttack(NPC npc) {
			for (int i = 0; i < npc.whoAmI; i++)
				if (Main.npc[i].active && Main.npc[i].type == npc.type) return false;
			return true;
		}

		// It fades out and in around its teleports.
		protected override bool Calm(NPC npc) => npc.alpha < 30;

		protected override int Interval(NPC npc) => Health(npc) < 0.4f ? 260 : 320;

		protected override void Attack(NPC npc, Player target, int step) {
			if (NPC.AnyNPCs(NPCID.Creeper)) Perform(npc, StageAct.Shake, 130, (_, _) => Swoop());
			else if (step % 2 == 0) {
				int blinks = Health(npc) < 0.4f ? 3 : 2, each = Mark + Lunge.Ticks;
				Perform(npc, StageAct.Spin, blinks * each, (_, _) => Volley(blinks, 1, each, (boss, aim, _) => Blink(boss, aim)));
			}
			else Perform(npc, StageAct.Mark, 130, Mirage);
		}

		private void Swoop() {
			int order = 0;
			foreach (NPC creeper in Main.ActiveNPCs) {
				if (creeper.type != NPCID.Creeper || order >= 10) continue;
				int index = creeper.whoAmI;
				Later(1 + order++ * 10, (_, aim) => {
					NPC one = Main.npc[index];
					if (!one.active || one.type != NPCID.Creeper) return;
					one.ai[0] = 1f;
					one.velocity = Toward(one.Center, aim.Center) * 9f;
					one.netUpdate = true;
				});
			}
		}

		private void Blink(NPC npc, Player target) {
			Vector2 at = target.Center + new Vector2(Main.rand.NextBool() ? 340f : -340f, Main.rand.NextFloat(-180f, 60f));
			Ghost(npc, at, Vector2.Zero, Mark);
			Later(Mark, (boss, _) => {
				boss.Center = at;
				boss.velocity = Vector2.Zero;
				boss.netUpdate = true;
				Charge(Lunge);
			});
		}

		// Four copies on the diagonals, which fly through where you stand.
		private static void Mirage(NPC npc, Player target) {
			for (int i = 0; i < 4; i++) {
				Vector2 at = target.Center + (MathHelper.PiOver4 + i * MathHelper.PiOver2).ToRotationVector2() * 420f;
				Ghost(npc, at, Toward(at, target.Center) * 8f, 55 + i * 14);
			}
		}

		private static void Ghost(NPC npc, Vector2 at, Vector2 velocity, int hang) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, ModContent.ProjectileType<BossGhost>(),
				npc.GetAttackDamage_ForProjectiles_MultiLerp(Damage, Damage * 0.8f, Damage * 0.65f), 0f, Main.myPlayer, npc.type, hang);
	}
}
