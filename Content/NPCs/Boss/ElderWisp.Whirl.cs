using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Boss
{
	// Phase 2 only: the specter stops, raises the lantern and whirls it around itself, spraying spiral arms of fire.
	// The arms turn at a fixed rate with wide gaps between them, so the player can step through the rotation.
	public partial class ElderWisp
	{
		private const int Whirl = 9;
		private const int WhirlWarn = 60, WhirlSpin = 200, WhirlGap = 9, WhirlArms = 3;

		private bool Whirling(Player player) {
			float t = Timer - WhirlWarn;
			if (t < 0f) {
				Follow(player, new Vector2(0f, -200f), 0.05f);
				if (!Main.dedServ) ElderFx.Inhale(NPC.Center, 170f, 2, true);
				if (Timer == 1f) SoundEngine.PlaySound(SoundID.Item117 with { Pitch = -0.5f }, NPC.Center);
				if (!Main.dedServ && Timer % 15 == 0)
					new RingParticle(NPC.Center, BossColors.ElderViolet, 160f, 10f, 18).Emit();
				return false;
			}
			NPC.velocity *= 0.9f;
			if (t < WhirlSpin && t % WhirlGap == 0) {
				SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f + t / WhirlSpin * 0.5f, Volume = 0.6f }, LanternPos);
				if (Authority) {
					float spin = WhirlAngle(t);
					// speed grows over the attack, the visible "progression"
					float speed = MathHelper.Lerp(4f, 6.5f, t / WhirlSpin);
					for (int i = 0; i < WhirlArms; i++) {
						Vector2 dir = (spin + MathHelper.TwoPi * i / WhirlArms).ToRotationVector2();
						Spawn<WhirlFlame>(LanternPos, velocity: dir * speed);
					}
				}
			}
			return t >= WhirlSpin + 40;
		}

		// eased spin: slow start, fast finish
		private static float WhirlAngle(float t) => 0.02f * t + 0.00012f * t * t;

		private Vector2 WhirlPose(float t) {
			if (t < 0f) return Vector2.Lerp(Carry, NPC.Center + new Vector2(0f, -90f), Ease(Timer / WhirlWarn));
			LanternChained = true;
			LanternDamaging = t < WhirlSpin;
			float radius = MathHelper.Lerp(90f, 120f, Ease(t / 30f)) * (t > WhirlSpin ? 1f - Ease((t - WhirlSpin) / 40f) : 1f);
			float angle = WhirlAngle(Math.Min(t, WhirlSpin)) * 3f - MathHelper.PiOver2;
			LanternRot = angle - MathHelper.PiOver2;
			return Vector2.Lerp(NPC.Center + angle.ToRotationVector2() * radius, Carry, t > WhirlSpin ? Ease((t - WhirlSpin) / 40f) : 0f);
		}

		private void WhirlFx() {
			if (Attack != Whirl || Main.dedServ || Timer < WhirlWarn) return;
			// fire pours off the whole lantern, not just its tip, and ribbons trace the circle
			ElderFx.Burn(LanternPos, LanternVelocity * 0.3f, true, 1.8f, 2, 16f, 0.4f);
			if (Main.GameUpdateCount % 3 == 0)
				new RibbonParticle(LanternPos, -LanternVelocity * 0.2f, BossColors.ElderViolet, 9f, 26, 0.06f).Emit();
			ElderFx.Glow(LanternPos, true, 1.5f);
		}
	}
}
