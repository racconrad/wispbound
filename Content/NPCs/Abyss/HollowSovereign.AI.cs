using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss
{
	public partial class HollowSovereign
	{
		private bool HasTarget() => NPC.target >= 0 && NPC.target < Main.maxPlayers &&
			Main.player[NPC.target].active && !Main.player[NPC.target].dead;

		public override void AI() {
			bool authority = Main.netMode != NetmodeID.MultiplayerClient;
			if (!HasTarget()) {
				NPC.TargetClosest();
				if (authority) {
					NPC.netUpdate = true;
				}
			}
			if (!HasTarget()) {
				NPC.velocity.X *= 0.98f;
				NPC.velocity.Y -= 0.2f;
				NPC.EncourageDespawn(10);
				return;
			}

			Player player = Main.player[NPC.target];
			if (authority && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				NPC.ai[1] = -1f;
				NPC.ai[2] = 0f;
				SpawnPieces();
				NPC.netUpdate = true;
			}
			CountPieces();
			NPC.ai[2]++;
			// The chest is armoured by its limbs: break them to hurt it properly.
			NPC.takenDamageMultiplier = limbsWhole > 0 ? 0.4f : 1f;
			Lighting.AddLight(NPC.Center, 0.2f, 0.55f, 0.7f);
			Announce();

			if (Assembling) {
				Assemble(authority, player);
				return;
			}

			Hover(player);
			flash *= 0.88f;
			NPC.dontTakeDamage = false;
			NPC.Opacity = 1f;
			if (authority) {
				Lock(step.Hand, ref markHand, player);
				Lock(step.Sword, ref markSword, player);
				Lock(step.Body, ref markBody, player);
				if (Timer >= step.Ticks) {
					Begin(Counter + 1, player);
				}
			}
			if (step.Core) {
				CoreMove(player);
			}
		}

		// The chest rebuilds first, slowly, out of gathering fragments; the pieces follow and the eyes light last.
		private void Assemble(bool authority, Player player) {
			NPC.dontTakeDamage = true;
			NPC.velocity *= 0.9f;
			float t = SovereignRules.ChestArrival(Timer);
			NPC.Opacity = t <= 0f ? 0f : Math.Clamp(t * 1.5f, 0f, 1f) * (t < 1f ? 0.8f + 0.2f * MathF.Sin(Timer * 0.6f) : 1f);
			if (!Main.dedServ && t > 0f && t < 1f && Timer % 2 == 0) {
				SovereignFx.Gather(NPC.Center, Main.rand.NextFloat(80f, 240f) * (1.2f - t), SovereignFx.Pale);
			}
			if (Timer == SovereignRules.ChestForm && !Main.dedServ) {
				BossAudio.Play(BossAudio.SovereignAssemble, NPC.Center);
				VfxShake.Cue(NPC.Center);
				SovereignFx.Cue(NPC.Center, 160f);
			}
			if (Timer == SovereignRules.EyesTick) {
				Ignite();
			}
			if (authority && Timer >= SovereignRules.AssemblyTicks) {
				Begin(0, player);
			}
		}

		private void Ignite() {
			if (Main.dedServ) {
				return;
			}
			BossAudio.Play(BossAudio.SovereignIgnite, NPC.Center);
			new RingParticle(NPC.Center, SovereignFx.Cyan, 30f, 560f, 44).Emit();
			new RingParticle(NPC.Center, SovereignFx.Pale, 14f, 320f, 30).Emit();
			for (int i = 0; i < 28; i++) {
				new SparkParticle(NPC.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(5f, 14f),
					SovereignFx.Pale, 1f, 40, 0.94f).Emit();
			}
		}

		// Stays above the player and leans into whatever its pieces are doing: the body goes with the attack.
		private void Hover(Player player) {
			Vector2 want = Vector2.Zero;
			int active = 0;
			if (handAlive && step.Hand != Move.Rest) {
				want += handPos - NPC.Center;
				active++;
			}
			if (swordAlive && step.Sword != Move.Rest) {
				want += swordPos - NPC.Center;
				active++;
			}
			Vector2 target = active > 0 ? Vector2.Clamp(want / active * 0.22f, new Vector2(-120f, -50f), new Vector2(120f, 150f)) : Vector2.Zero;
			lean = Vector2.Lerp(lean, target, 0.04f);

			Vector2 desired = player.Center + new Vector2(120f * MathF.Sin(Timer * 0.02f), -260f + 14f * MathF.Sin(Timer * 0.045f)) + lean;
			Vector2 pull = (desired - NPC.Center) * 0.035f;
			if (pull.LengthSquared() > 49f) {
				pull = pull.SafeNormalize(Vector2.Zero) * 7f;
			}
			NPC.velocity = Vector2.Lerp(NPC.velocity, pull, 0.06f);
			tilt = MathHelper.Lerp(tilt, MathHelper.Clamp(NPC.velocity.X * 0.02f + lean.X * 0.0012f, -0.22f, 0.22f), 0.06f);
		}

		private void Announce() {
			if (NPC.localAI[2] == 0f) {
				NPC.localAI[2] = 1f;
				BossAudio.Play(BossAudio.HollowSovereignIntro, NPC.Center);
			}
			if (Stage > (int)NPC.localAI[1]) {
				NPC.localAI[1] = Stage;
				BossAudio.Play(BossAudio.HollowSovereignIntro with { Pitch = -0.1f * Stage }, NPC.Center);
			}
		}

		// The tick a move chooses where it will strike: the target's position at that moment.
		private void Lock(Move move, ref Vector2 mark, Player player) {
			if (move != Move.Rest && Timer == SovereignRules.LockTick(move, step.Ticks)) {
				mark = player.Center;
				NPC.netUpdate = true;
			}
		}
	}
}
