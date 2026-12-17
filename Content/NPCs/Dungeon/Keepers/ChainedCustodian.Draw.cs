using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Kit = Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Dungeon.Keepers;

public partial class ChainedCustodian
{
	// Client only: where this client last saw the boss land, so the impact plays once even if a sync repeats a tick.
	private bool landed;

	// Rows of 4 frames: 0 idle, 1 chain yank, 2 bell toll, 3 leap, 4 slam, 5 call prisoners, 6 chains snap, 7 death.
	public override void FindFrame(int frameHeight) {
		int t = (int)Timer;
		(int row, int frame) = (0, (int)(Main.GameUpdateCount / 9 % 4));
		if (Scene) (row, frame) = (6, Math.Min(t / 22, 3));
		else switch (Action) {
			case Act.Yank or Act.Shackle or Act.Arc when t < 70: (row, frame) = (1, Math.Min(t / 14, 3)); break;
			case Act.Toll when t < 60: (row, frame) = (2, Math.Min(t / 9, 3)); break;
			case Act.Call or Act.CallToll when t < 80: (row, frame) = (5, Math.Min(t / 12, 3)); break;
			case Act.Leap: (row, frame) = LeapFrame(t); break;
			case Act.Death: (row, frame) = (7, Math.Min(t / 12, 3)); break;
		}
		NPC.frame.Y = (row * 4 + frame) * frameHeight;
	}

	private static (int, int) LeapFrame(int t) {
		if (t < Crouch) return (3, 0);
		if (t < ImpactAt) return (3, t - Crouch < 6 ? 1 : t - Crouch < Leap ? 2 : 3);
		int after = t - ImpactAt;
		return (4, after < 8 ? 0 : after < 18 ? 1 : after < 30 ? 2 : 3);
	}

	private void Effects() {
		bool down = Action == Act.Leap && Timer >= ImpactAt;
		if (down && !landed) {
			SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
			Kit.VfxShake.At(NPC.Center, 4f, 0.25f, 1600f);
			for (int i = 0; i < 14; i++) Dust.NewDustDirect(NPC.BottomLeft, NPC.width, 4, DustID.Stone, Main.rand.NextFloat(-3f, 3f), -2f);
		}
		landed = down;
		if (Scene && (int)Timer == FlareAt) {
			SoundEngine.PlaySound(SoundID.Item149, NPC.Center);
			for (int i = 0; i < 30; i++) Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.BlueTorch, 0f, -2f).noGravity = true;
		}
	}
}
