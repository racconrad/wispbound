using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Cutscenes.Shows;

// The answer from the sky: a column lands on each pillar, and the far ones are seen streaking away.
internal sealed class ArriveShow(int pillar) : CutsceneShow
{
	protected override int Life => 60;

	public override void Update() {
		Color color = Pillars.All[pillar].Color;
		if (Age == 0) {
			// From the player's sky toward the pillar, for those too far to see it land.
			Vector2 from = Main.LocalPlayer.Center - new Vector2(0f, 420f);
			Vector2 way = (At - from).SafeNormalize(Vector2.UnitY);
			BeamParticle.Spawn(from, from + way * 900f, color, 40);
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.5f, Volume = 0.5f }, Main.LocalPlayer.Center);
		}
		if (Age % 6 == 0) BeamParticle.Spawn(At - new Vector2(Main.rand.NextFloat(-24f, 24f), 1600f), At, color, 16);
		if (Age % 15 == 0) {
			new RingParticle(At, color, 20f, 260f, 30).Emit();
			VfxShake.At(At, 6f);
		}
	}
}
