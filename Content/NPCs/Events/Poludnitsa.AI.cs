using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Systems.Events;

namespace Wispbound.Content.NPCs.Events;

public partial class Poludnitsa
{
	protected override void Act(Player target) {
		switch (State) {
			case Step:
				MirageStep(target);
				break;
			case Sickle:
				ThrowSickle(target);
				break;
			case Mirage:
				CastMirage(target);
				break;
			default:
				Ask();
				break;
		}
	}

	// Grounded desert pace punctuated by a heat-haze mirage blink to flank the player.
	private void MirageStep(Player target) {
		if (Timer < 26) {
			NPC.velocity *= 0.86f;
			NPC.alpha = (int)MathHelper.Lerp(0f, 210f, Timer / 26f);
			if (!Main.dedServ && Timer % 3 == 0)
				Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(16f, 26f), DustID.Sand, new Vector2(0f, -1.6f)).noGravity = true;
			return;
		}
		if (Timer == 25) PartVfx.Vanish(NPC.Center, VfxStyle.Shard, BossColors.Alkonost);
		if (Timer == 26 && Server) {
			float side = NPC.Center.X < target.Center.X ? 1f : -1f;
			Vector2 dest = EventWorld.Ground(target.Center.X + side * 260f, target.Center.Y - 120f) - new Vector2(0f, 34f);
			NPC.Center = dest;
			NPC.velocity = Vector2.Zero;
			NPC.netUpdate = true;
		}
		if (Timer == 27) {
			BossAudio.Play(BossAudio.PoludnitsaShimmer, NPC.Center);
			PartVfx.Appear(NPC.Center, VfxStyle.Shard, BossColors.Alkonost);
		}

		NPC.alpha = (int)MathHelper.Max(0f, NPC.alpha - 16f);
		Face(target.Center.X);
		NPC.velocity = new Vector2(NPC.direction * 1.6f, 0f);
		if (Timer >= (SecondPhase ? 46 : 58)) {
			NPC.alpha = 0;
			int next = (cycleStep++ % 3) switch {
				0 => Sickle,
				1 => Mirage,
				_ => Riddle,
			};
			if (next == Riddle && Server) {
				reverseRiddle = SecondPhase && !reverseRiddle;
				NPC.netUpdate = true;
			}
			Enter(next);
		}
	}
}
