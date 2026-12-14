using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Content.Projectiles.VanillaBoss;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// The charge and the hover, written over the boss's own movement for as long as they last.
	public abstract partial class BossPatternNPC
	{
		// Level charges line up beside the player and cross horizontally. Face turns an eye along the run; Spin whirls a skull.
		protected readonly record struct Dash(int Count, float Speed, int Aim = 34, int Run = 22, int Brake = 30,
			bool Level = false, bool Face = false, bool Spin = false)
		{
			public int Ticks => Count * (Aim + Run + Brake);
		}

		private Dash dash;
		private int dashesLeft, dashClock, hover;
		private Vector2 heading, hoverOffset;

		protected bool Dashing => dashesLeft > 0;

		protected void Charge(Dash plan) {
			dash = plan;
			dashesLeft = plan.Count;
			dashClock = 0;
		}

		// Holds a spot relative to the player, for attacks the boss makes while keeping its distance.
		protected void Hover(Vector2 offset, int ticks) {
			hoverOffset = offset;
			hover = ticks;
		}

		protected virtual void DuringDash(NPC npc, Player target, int tick) { }

		private void Drive(NPC npc, Player target) {
			if (hover > 0) {
				hover--;
				Vector2 wanted = ((target.Center + hoverOffset - npc.Center) * 0.07f);
				if (wanted.Length() > 16f) wanted = Vector2.Normalize(wanted) * 16f;
				npc.velocity = Vector2.Lerp(npc.velocity, wanted, 0.25f);
				npc.netUpdate |= hover % 4 == 0;
			}
			TickDash(npc, target);
			TickLeap(npc, target);
		}

		private void TickDash(NPC npc, Player target) {
			if (!Dashing) return;
			int t = dashClock++;
			Vector2 toward = Toward(npc.Center, target.Center);
			float side = npc.Center.X >= target.Center.X ? 1f : -1f;
			if (t < dash.Aim) {
				if (t == 0) Tell(npc, dash.Aim, BossTell.Kind.Aim);
				if (dash.Level) {
					Vector2 start = target.Center + new Vector2(side * 480f, 0f);
					npc.velocity = Vector2.Lerp(npc.velocity, (start - npc.Center) * 0.12f, 0.3f);
					heading = new Vector2(-side, 0f);
				}
				else {
					npc.velocity = Vector2.Lerp(npc.velocity, -toward * 3f, 0.12f);
					heading = Toward(npc.Center, target.Center + target.velocity * 8f);
				}
			}
			else if (t < dash.Aim + dash.Run) {
				if (t == dash.Aim) {
					Tell(npc, dash.Run, BossTell.Kind.Dash);
					SoundEngine.PlaySound(SoundID.ForceRoarPitched with { Pitch = 0.3f, Volume = 0.8f }, npc.Center);
				}
				npc.velocity = heading * dash.Speed;
				npc.netUpdate |= t % 2 == 0;
				DuringDash(npc, target, t - dash.Aim);
			}
			else {
				// it hangs spent after each run: the window to hit back
				npc.velocity *= 0.85f;
				if (t >= dash.Aim + dash.Run + dash.Brake) {
					dashesLeft--;
					dashClock = 0;
				}
			}
			if (dash.Level) npc.direction = npc.spriteDirection = MathF.Sign(heading.X) >= 0 ? 1 : -1;
			if (dash.Face) npc.rotation = (t < dash.Aim ? toward : heading).ToRotation() - MathHelper.PiOver2;
			if (dash.Spin) npc.rotation += 0.45f;
		}
	}
}
