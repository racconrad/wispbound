using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.VanillaBoss;
using static Wispbound.Content.Projectiles.VanillaBoss.CultistSigil;

namespace Wispbound.Common.Vanilla.Bosses
{
	// His own spells, each cast through pentagrams: fire from the points of his star, ice through three gates,
	// lightning gathered in a seal, and illusions of him trapped around the player.
	public class LunaticCultistPatterns : BossPatternNPC
	{
		private const int Damage = 45;

		protected override int BossType => NPCID.CultistBoss;

		protected override Player Pick(NPC npc) => Victim(npc);

		// Held through the ritual (its circle is a projectile) and while illusions or dragon heads are out.
		protected override bool Calm(NPC npc) => !npc.dontTakeDamage && !Active(npc);

		protected override int Interval(NPC npc) => Health(npc) < 0.33f ? 180 : Health(npc) < 0.66f ? 220 : 260;

		protected override void Attack(NPC npc, Player target, int step) {
			NextVictim(npc);
			Spell spell = (Spell)(step % 4);
			int shots = Main.expertMode ? 10 : 8;
			// His own star stays up while he winds up, and for fire until the last point has spoken.
			Sigil(npc, npc.Center, spell, BossStage.Windup + (spell == Spell.Fire ? shots * 10 + 15 : 20), npc.whoAmI + 1);
			switch (spell) {
				case Spell.Fire: Perform(npc, StageAct.Shake, 140, (_, _) => Fireballs(shots)); break;
				case Spell.Ice: Perform(npc, StageAct.Mark, 150, (_, _) => IceGates(npc)); break;
				case Spell.Storm: Perform(npc, StageAct.Rise, 220, (boss, _) => Lightning(boss)); break;
				default: Perform(npc, StageAct.Spin, 170, (_, _) => Illusions()); break;
			}
		}

		// Each ball leaves from the next point of the turning star.
		private void Fireballs(int count) => Volley(count, 5, 10, (boss, aim, i) => {
			Vector2 from = Point(boss.Center, BossStage.Windup + 5 + i * 10, i % 5, SelfRadius);
			Shot(boss, ProjectileID.CultistBossFireBall, from, Toward(from, aim.Center) * 7f, Damage);
		});

		// Three gates open around him, and each lets its mist through in turn.
		private void IceGates(NPC npc) {
			Vector2[] gates = { new(-220f, 20f), new(0f, -180f), new(220f, 20f) };
			for (int i = 0; i < gates.Length; i++) {
				Vector2 at = npc.Center + gates[i];
				Sigil(npc, at, Spell.Ice, 45 + i * 35, Gate);
				Later(30 + i * 35, (boss, aim) => Shot(boss, ProjectileID.CultistBossIceMist, at, Toward(at, aim.Center) * 4f, Damage, 0f, 1f));
			}
		}

		private static void Lightning(NPC npc) {
			Vector2 at = npc.Center + new Vector2(0f, -110f);
			Sigil(npc, at, Spell.Storm, 120, Gate);
			Shot(npc, ProjectileID.CultistBossLightningOrb, at, Vector2.Zero, Damage);
		}

		// Three waves of illusions in pentagrams around the player; the middle is always clear.
		private void Illusions() => Volley(3, 1, 50, (boss, aim, wave) => {
			float start = Main.rand.NextFloat(MathHelper.TwoPi);
			int count = Health(boss) < 0.5f ? 4 : 3;
			for (int i = 0; i < count; i++)
				Sigil(boss, aim.Center + (start + i * MathHelper.TwoPi / count).ToRotationVector2() * 210f, Spell.Illusion, 60, Trap);
		});

		private static void Sigil(NPC npc, Vector2 at, Spell spell, int ticks, int mode) =>
			Projectile.NewProjectile(npc.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<CultistSigil>(),
				npc.GetAttackDamage_ForProjectiles_MultiLerp(Damage, Damage * 0.8f, Damage * 0.65f), 0f, Main.myPlayer, (int)spell, ticks, mode);

		private static bool Active(NPC npc) {
			foreach (Projectile projectile in Main.ActiveProjectiles)
				if (projectile.type == ProjectileID.CultistRitual) return true;
			foreach (NPC other in Main.ActiveNPCs)
				if (other.type == NPCID.CultistBossClone || other.type == NPCID.CultistDragonHead) return true;
			return false;
		}
	}
}
