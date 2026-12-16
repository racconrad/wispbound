using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public abstract partial class BossPatternNPC
	{
		// The game's own projectile, so the move looks and sounds like the boss's.
		internal static void Shot(NPC npc, int type, Vector2 at, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f) {
			int index = Projectile.NewProjectile(npc.GetSource_FromAI(), at, velocity, type, Scaled(npc, damage), 0f, Main.myPlayer, ai0, ai1);
			if (index >= Main.maxProjectiles) return;
			Main.projectile[index].hostile = true;
			Main.projectile[index].friendly = false;
		}

		protected static void Minion(NPC npc, int type, Vector2 at, Vector2 velocity, int cap) {
			if (NPC.CountNPCS(type) >= cap) return;
			int index = NPC.NewNPC(npc.GetSource_FromAI(), (int)at.X, (int)at.Y, type);
			if (index >= Main.maxNPCs) return;
			Main.npc[index].velocity = velocity;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: index);
		}

		// A summon that shows where it will come out a moment before it does.
		protected void Hatch(NPC npc, int type, Vector2 at, Vector2 velocity, int cap) {
			if (NPC.CountNPCS(type) >= cap) return;
			TellAt(npc, at, 26, BossTell.Kind.Sprout);
			Later(22, (boss, _) => Minion(boss, type, at, velocity, cap));
		}

		internal static Vector2 Toward(Vector2 from, Vector2 to) => (to - from).SafeNormalize(Vector2.UnitY);

		// A thrown object: reaches `to` after `ticks` under the given gravity.
		internal static Vector2 Lob(Vector2 from, Vector2 to, float ticks, float gravity) {
			Vector2 d = to - from;
			return new Vector2(d.X / ticks, (d.Y - 0.5f * gravity * ticks * ticks) / ticks);
		}

		// Runs the same shot several times, a beat apart; each one aims when it fires.
		protected void Volley(int count, int first, int gap, System.Action<NPC, Player, int> shot) {
			for (int i = 0; i < count; i++) {
				int k = i;
				Later(first + i * gap, (boss, target) => shot(boss, target, k));
			}
		}
	}
}
