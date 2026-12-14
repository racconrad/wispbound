using Microsoft.Xna.Framework;
using Terraria;

namespace Wispbound.Content.NPCs.Boss
{
	// The fire that goes with each attack: it gathers before the strike, rides it and bursts where it lands.
	public partial class ElderWisp
	{
		private void AttackFx(Player player) {
			if (Main.dedServ) return;
			bool second = SecondPhase;
			float t = Timer - Windup;
			Vector2 lamp = LanternPos;
			// the open lantern always burns: a standing flame and sparks over it
			ElderFx.Burn(lamp + new Vector2(0f, -22f).RotatedBy(LanternRot), new Vector2(0f, -1f), second, 1.5f, 1, 7f, 1.4f);
			ElderFx.Glow(lamp, second, LanternDamaging ? 2f : 1.1f);
			switch (Attack) {
				case Hide:
					int step = second ? 60 : 70;
					if (Hidden && t >= -20f && t < step * Count && t % step >= step - 20) ElderFx.Inhale(lamp, 70f, 2, second);
					if (Hidden && t >= 0f && t < step * Count && t % step == step - 1) ElderFx.Blast(lamp + new Vector2(0f, -30f), second, 0.8f);
					break;
				case Swing:
					if (LanternDamaging) ElderFx.Trail(lamp, LanternVelocity, second, 3);
					// a pyre grows where the lantern will come down
					if (t > SpinTicks - 28 && t < SpinTicks + ThrowTicks)
						ElderFx.Burn(mark + new Vector2(0f, 6f), Vector2.Zero, second, 1.8f, 2, 30f, 2.4f);
					if (t == SpinTicks + ThrowTicks) ElderFx.Blast(mark, second, 1.7f);
					if (t > SpinTicks + ThrowTicks && t < SpinTicks + ThrowTicks + LandTicks)
						ElderFx.Burn(mark, Vector2.Zero, second, 1.8f, 3, 50f, 2f);
					break;
				case Skulls:
					if (Timer < Windup) ElderFx.Burn(lamp, Vector2.Zero, second, 1.8f, 2, 16f, 2f);
					if (t >= 0f && t < SkullGap * Count) {
						if (t % SkullGap > SkullGap - 26) ElderFx.Inhale(lamp, 90f, 2, second);
						if (t % SkullGap == 0f) ElderFx.Blast(lamp, second, 1f);
					}
					break;
				case Breath:
					if (t > -40f && t < 0f) ElderFx.Inhale(lamp, 110f, 3, second);
					int volleys = second ? 4 : 3;
					if (t >= 0f && t < BreathGap * volleys) {
						Vector2 aim = lamp.DirectionTo(player.Center);
						if (t % BreathGap < 16f) ElderFx.Cone(lamp, aim, 0.7f, 6, 9f, second);
						if (t % BreathGap == 0f) ElderFx.Blast(lamp, second, 0.9f);
					}
					break;
				case Hands:
					if (Timer % 120 >= 80 && Timer % 120 < 120) ElderFx.Inhale(lamp, 100f, 2, second);
					if (Timer % 120 == 119) ElderFx.Blast(lamp, second, 1.4f);
					break;
				case Rest:
					// idle, the fire settles and breathes
					if (Timer % 4 == 0) ElderFx.Burn(NPC.Center + new Vector2(Main.rand.NextFloat(-30f, 30f), 50f), Vector2.Zero, second, 1.4f, 1, 10f, 1.1f);
					break;
			}
		}
	}
}
