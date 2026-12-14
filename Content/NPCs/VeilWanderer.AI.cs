using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Audio;

namespace Wispbound.Content.NPCs
{
	// ai[0]: state, ai[1]: ticks in it, ai[2]: 1 once it has blinked away in this escape.
	public partial class VeilWanderer
	{
		private const int Float = 0, Flee = 1, Vanish = 2, Watch = 3;
		// Pixels: it notices a player at Notice, watches from Comfort and bolts inside Startle.
		private const float Notice = 400f, Comfort = 210f, Startle = 120f, Safe = 460f;
		private const float RushSpeed = 4.5f;
		private const int PatienceTicks = 240;

		private int State => (int)NPC.ai[0];

		public override void AI() {
			Lighting.AddLight(NPC.Center, 0.12f, 0.4f, 0.38f);
			NPC.TargetClosest(false);
			Player player = Main.player[NPC.target];
			float distance = NPC.HasValidTarget ? NPC.Distance(player.Center) : float.MaxValue;
			int side = player.Center.X >= NPC.Center.X ? 1 : -1;
			NPC.ai[1]++;
			float bob = MathF.Sin(Main.GameUpdateCount * 0.06f + NPC.whoAmI) * 0.5f;

			if (State == Vanish) {
				FadeOut();
				return;
			}
			if (Main.dayTime) {
				Disappear();
				return;
			}
			if (Main.rand.NextBool(360))
				AudioLayers.Play(CreatureAudio.WandererHum, NPC.Center);

			if (NPC.justHit && NPC.ai[2] == 0f)
				Blink(side);
			// Rushing at it frightens it from twice as far as walking up.
			bool threatened = NPC.justHit || distance < Startle
				|| distance < Startle * 2f && player.velocity.Length() > RushSpeed;
			if (State != Flee && threatened) {
				AudioLayers.Play(CreatureAudio.WandererStartle, NPC.Center);
				Enter(Flee);
			}

			if (State == Flee)
				Escape(distance, side, bob);
			else if (State == Watch)
				Observe(player, distance, side, bob);
			else
				Wander(player, distance, bob);
		}

		// Drifts about, changing its mind every few seconds, until it sees somebody.
		private void Wander(Player player, float distance, float bob) {
			if (NPC.direction == 0 || NPC.ai[1] % 240 == 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.direction = Main.rand.NextBool() ? 1 : -1;
				NPC.netUpdate = true;
			}
			NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(NPC.direction * 0.7f, Lift(0f) + bob), 0.05f);
			if (distance < Notice && Collision.CanHitLine(NPC.position, NPC.width, NPC.height,
				player.position, player.width, player.height)) {
				AudioLayers.Play(CreatureAudio.WandererCurious, NPC.Center);
				Enter(Watch);
			}
		}

		// Curious: follows a calm player and peeks from a little above, never too close.
		private void Observe(Player player, float distance, int side, float bob) {
			NPC.direction = side;
			Vector2 wanted = (player.Center + new Vector2(-side * Comfort, -48f) - NPC.Center) * 0.015f;
			if (wanted.Length() > 1.4f)
				wanted = Vector2.Normalize(wanted) * 1.4f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, wanted + new Vector2(0f, bob), 0.05f);
			if (distance > Notice * 1.3f)
				Enter(Float);
		}

		// Keeps looking at whoever scared it while drifting away backwards; gives up on the world if chased too long.
		private void Escape(float distance, int side, float bob) {
			NPC.direction = side;
			NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(-side * 3.2f, Lift(-1.2f) + bob), 0.07f);
			if (distance > Safe)
				Enter(Float);
			else if (NPC.ai[1] >= PatienceTicks)
				Disappear();
		}

		private void Blink(int side) {
			NPC.ai[2] = 1f;
			AudioLayers.Play(CreatureAudio.WandererBlink, NPC.Center);
			Sparkle(14);
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.position += new Vector2(-side * 160f, -48f);
			Sparkle(14);
			NPC.netUpdate = true;
		}

		private void Disappear() {
			AudioLayers.Play(CreatureAudio.WandererVanish, NPC.Center);
			Enter(Vanish);
		}

		private void FadeOut() {
			NPC.velocity *= 0.9f;
			NPC.dontTakeDamage = true;
			if (Main.rand.NextBool(3))
				Sparkle(1);
			if (NPC.ai[1] >= FrameTicks * 8 && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.active = false;
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
			}
		}

		private void Sparkle(int count) {
			if (Main.dedServ)
				return;
			for (int i = 0; i < count; i++)
				Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(10f, 12f), DustID.GemEmerald, new Vector2(0f, -1f)).noGravity = true;
		}

		// Stays a few tiles above the ground; with nothing below it sinks slowly.
		private float Lift(float otherwise) {
			Point tile = NPC.Bottom.ToTileCoordinates();
			for (int down = 0; down < 7; down++)
				if (WorldGen.InWorld(tile.X, tile.Y + down, 5) && WorldGen.SolidTile(tile.X, tile.Y + down))
					return down < 4 ? -0.9f : otherwise;
			return otherwise == 0f ? 0.5f : otherwise;
		}

		private void Enter(int state) {
			NPC.ai[0] = state;
			NPC.ai[1] = 0f;
			if (state == Float)
				NPC.ai[2] = 0f;
			NPC.netUpdate = true;
		}
	}
}
