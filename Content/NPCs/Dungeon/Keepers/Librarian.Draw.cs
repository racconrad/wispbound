using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Content.Projectiles.Boss.Keepers;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

public partial class Librarian
{
	// Rows of 6 frames: 0 idle, 1 vanish/reappear, 2 shelves, 3 seal stamp, 4 volley, 5 phase-two idle, 6 death.
	public override void FindFrame(int frameHeight) {
		int t = (int)Timer;
		bool posing = t < Length(Action) - Recover;
		int idle = (int)(Main.GameUpdateCount / 10 % 6);
		(int row, int frame) = Action switch {
			Act.Step => (1, t < 18 ? t / 6 : Math.Min(3 + (t - 18) / 6, 5)),
			Act.Shelf when posing => (2, Math.Min(t / 8, 5)),
			Act.Seal or Act.Index when posing => (3, Math.Min(t / 8, 5)),
			Act.Volley when posing => (4, t < VolleyAt + OrbitBook.Windup ? Math.Min(t / 18, 4) : 5),
			Act.Death => (6, Math.Min(t * 6 / DeathTicks, 5)),
			_ => (Phase >= 2 ? 5 : 0, idle),
		};
		NPC.frame.Y = (row * 6 + frame) * frameHeight;
	}

	// Pages scatter while it vanishes, reappears and collapses.
	private void Pages() {
		if (Action != Act.Death && !(Action == Act.Step && Timer < 34f)) return;
		for (int i = 0; i < 2; i++) {
			Dust page = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Bone, 0f, -1.2f);
			page.noGravity = true;
			page.velocity += Main.rand.NextVector2Circular(1.5f, 1.5f);
		}
	}
}
