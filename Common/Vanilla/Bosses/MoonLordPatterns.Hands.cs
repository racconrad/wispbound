using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.Vanilla.Bosses
{
	public partial class MoonLordPatterns
	{
		// A destroyed hand stays as a socket, in a negative state, and stays silent.
		private static List<NPC> Hands(NPC core) {
			List<NPC> hands = new();
			foreach (NPC part in Main.ActiveNPCs)
				if (part.type == NPCID.MoonLordHand && (int)part.ai[3] == core.whoAmI && part.ai[0] >= 0f) hands.Add(part);
			return hands;
		}

		// The palms take turns, each opening a fan of three beams at where the player is.
		private void HandBeams() => Volley(4, 1, 45, (npc, target, turn) => {
			List<NPC> hands = Hands(npc);
			if (hands.Count == 0) return;
			Vector2 palm = hands[turn % hands.Count].Center;
			for (int i = -1; i <= 1; i++)
				Line(npc, BossStyles.PhantasmLine, palm, Toward(palm, target.Center).RotatedBy(i * 0.28f), 3000f, 45, LineDamage);
		});
	}
}
