using System;
using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Boss
{
	// The lantern is the star of the fight. Every pose derives from the attack and its timer, so each client agrees
	// without extra sync; ElderLanternBody and ElderHand only read it.
	public partial class ElderWisp
	{
		private const float Chain = 150f, SpinSpeed = 0.16f;
		private const int SpinTicks = 100, ThrowTicks = 28, LandTicks = 24, ReturnTicks = 30;

		internal Vector2 LanternPos { get; private set; }
		internal Vector2 LanternVelocity { get; private set; }
		internal Vector2 Grip { get; private set; }
		internal float LanternRot { get; private set; }
		internal bool LanternDamaging { get; private set; }
		internal bool LanternChained { get; private set; }
		internal bool LanternDark => (SecondPhase || IsDying && Timer > DeathTicks * 0.4f) && Main.GameUpdateCount / 7 % 3 == 0;

		private Vector2 Carry => NPC.Center + new Vector2(84f, 64f + FallOffset);

		private static float Ease(float k) => MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(k, 0f, 1f));

		private void UpdateLantern(Player player) {
			float t = Timer - Windup;
			LanternRot = 0f;
			LanternDamaging = LanternChained = false;
			Vector2 raised = NPC.Center + new Vector2(84f, -70f);
			Vector2 pos = Carry;
			switch (Attack) {
				case Hide:
				case Hands:
					pos = Vector2.Lerp(Carry, lantern, Ease(Timer / 30f));
					break;
				case Swing:
					pos = SwingPose(t);
					break;
				case Skulls:
					pos = Timer < Windup ? Vector2.Lerp(Carry, raised, Ease(Timer / Windup)) : raised;
					pos = Vector2.Lerp(pos, Carry, Ease((t - SkullGap * Count - 10) / 30f));
					pos += t >= 0f ? Main.rand.NextVector2Circular(1.5f, 1.5f) : Vector2.Zero;
					break;
				case Rest:
					pos = Vector2.Lerp(lantern, Carry, Ease(Timer / 30f));
					break;
				case Breath:
					Vector2 aim = NPC.Center + new Vector2(84f, -20f);
					pos = Timer < Windup ? Vector2.Lerp(Carry, aim, Ease(Timer / Windup)) : aim;
					pos = Vector2.Lerp(pos, Carry, Ease((t - BreathGap * (SecondPhase ? 4 : 3) - 5) / 25f));
					LanternRot = 0.6f * Ease(Timer / Windup) * (player.Center.X < NPC.Center.X ? -1f : 1f);
					break;
				case Whirl:
					pos = WhirlPose(Timer - WhirlWarn);
					break;
				case Charge:
					// carried at the end of the arm, it trails behind the run
					pos = Vector2.Lerp(lantern, Carry - NPC.velocity * 1.6f, Ease(Timer / ChargeLead));
					LanternRot = MathHelper.Clamp(NPC.velocity.X * 0.03f, -0.9f, 0.9f);
					LanternDamaging = Dashing;
					break;
			}
			LanternVelocity = LanternPos == Vector2.Zero ? Vector2.Zero : pos - LanternPos;
			LanternPos = pos;
			// The hand closes on the ring at the top of the lantern; on its chain it holds the end instead.
			Grip = LanternChained ? NPC.Center + new Vector2(84f, 18f) : pos + new Vector2(0f, -28f).RotatedBy(LanternRot);
		}

		private Vector2 SwingPose(float t) {
			float baseAngle = MathF.Atan2(64f, 84f);
			Vector2 Orbit(float angle, float radius) => NPC.Center + angle.ToRotationVector2() * radius;
			if (t < 0f) {
				// picked up off the ground
				return Vector2.Lerp(lantern, Carry, Ease(Timer / Windup));
			}
			LanternChained = true;
			if (t < SpinTicks) {
				LanternDamaging = t > 14f;
				float angle = baseAngle + t * SpinSpeed;
				LanternRot = angle - MathHelper.PiOver2;
				return Orbit(angle, MathHelper.Lerp(105f, Chain, Ease(t / 14f)));
			}
			Vector2 from = Orbit(baseAngle + SpinTicks * SpinSpeed, Chain);
			float after = t - SpinTicks;
			if (after < ThrowTicks) {
				LanternDamaging = true;
				return Vector2.Lerp(from, mark, Ease(after / ThrowTicks));
			}
			after -= ThrowTicks;
			if (after < LandTicks) {
				return mark;
			}
			return Vector2.Lerp(mark, Carry, Ease((after - LandTicks) / ReturnTicks));
		}
	}
}
