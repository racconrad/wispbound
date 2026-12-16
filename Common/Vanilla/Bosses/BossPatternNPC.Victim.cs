using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Common.Vanilla.Bosses
{
	// In multiplayer each attack may go for a different player, not always the one the boss is watching.
	public abstract partial class BossPatternNPC
	{
		private int victim = -1;

		protected Player Victim(NPC npc) {
			if (victim >= 0 && Near(npc, Main.player[victim])) return Main.player[victim];
			return npc.HasValidTarget ? Main.player[npc.target] : null;
		}

		protected void NextVictim(NPC npc) {
			List<int> near = new();
			foreach (Player player in Main.ActivePlayers)
				if (Near(npc, player)) near.Add(player.whoAmI);
			victim = near.Count > 0 ? near[Main.rand.Next(near.Count)] : -1;
		}

		private static bool Near(NPC npc, Player player) =>
			player.active && !player.dead && !player.ghost && Vector2.DistanceSquared(npc.Center, player.Center) < 2000f * 2000f;
	}
}
