using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Events;

public partial class HuntMaster
{
	protected override void Act(Player target) {
		switch (State) {
			case Ready:
				LineUp(target);
				break;
			case Gallop:
				Charge(target);
				break;
			case Volley:
				CallVolley(target);
				break;
			default:
				CallPack(target);
				break;
		}
	}

	// Mounted high-altitude canter sweeping across the sky instead of hovering in place.
	private void CanterOverhead(Player target, float height) {
		float phase = Timer * 0.055f;
		Vector2 goal = target.Center + new Vector2(MathF.Cos(phase) * 340f * heading, -height + MathF.Sin(phase * 2f) * 45f);
		Vector2 delta = goal - NPC.Center;
		NPC.velocity = Vector2.Lerp(NPC.velocity, delta.SafeNormalize(Vector2.UnitX) * 10.5f, 0.08f);
		Face(NPC.Center.X + NPC.velocity.X);
	}

	private void NextCycle() {
		int next = (cycleStep++ % 3) switch {
			0 => Pack,
			1 => Volley,
			_ => Ready,
		};
		Enter(next);
	}
}
