using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs
{
	public partial class SpiritCadejo
	{
		private const byte StateStalk = 0;
		private const byte StateHowl = 1;
		private const byte StatePounce = 2;
		private const byte StateRecover = 3;
		private const int HowlTicks = 45;

		private byte state;
		private int timer;
		private Vector2 pounceTarget;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write((short)timer);
			writer.WriteVector2(pounceTarget);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			timer = reader.ReadInt16();
			pounceTarget = reader.ReadVector2();
		}

		public override void AI() {
			if (!NPC.HasValidTarget)
				NPC.TargetClosest(false);
			if (!NPC.HasValidTarget) {
				NPC.velocity.X *= 0.9f;
				NPC.EncourageDespawn(10);
				return;
			}

			Player player = Main.player[NPC.target];
			if (state == StateStalk)
				RunStalk(player);
			else if (state == StateHowl)
				RunHowl(player);
			else if (state == StatePounce)
				RunPounce();
			else
				RunRecover();

			float stepSpeed = 1f;
			Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref stepSpeed, ref NPC.gfxOffY);
		}

		private void RunStalk(Player player) {
			float dx = player.Center.X - NPC.Center.X;
			float absDx = MathF.Abs(dx);
			int toPlayer = dx >= 0f ? 1 : -1;
			bool playerFacesMe = (player.direction == 1 && dx < 0f) || (player.direction == -1 && dx > 0f);
			NPC.direction = toPlayer;

			float desiredSpeed = 0f;
			if (playerFacesMe && absDx < 430f) {
				desiredSpeed = -toPlayer * 3.8f;
				timer = Math.Max(0, timer - 2);
				if (!Main.dedServ && Main.rand.NextBool(8))
					Dust.NewDustPerfect(NPC.Bottom, DustID.IceTorch, new Vector2(-toPlayer, -0.5f), 0, default, 0.8f).noGravity = true;
			}
			else if (absDx > 470f) {
				desiredSpeed = toPlayer * 4.2f;
			}
			else if (absDx < 300f) {
				desiredSpeed = -toPlayer * 3.1f;
			}
			else {
				desiredSpeed = MathF.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 2.1f;
			}

			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, desiredSpeed, 0.14f);
			if (NPC.collideX && NPC.velocity.Y == 0f)
				NPC.velocity.Y = -6.8f;

			if (!playerFacesMe || absDx >= 390f)
				timer++;

			if (timer >= 85 && NPC.velocity.Y == 0f && absDx >= 220f && absDx <= 560f
				&& Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateHowl;
				timer = 0;
				pounceTarget = player.Center;
				NPC.netUpdate = true;
			}
		}

		private void RunHowl(Player player) {
			NPC.velocity.X *= 0.8f;
			NPC.direction = player.Center.X >= NPC.Center.X ? 1 : -1;
			timer++;

			if (timer == 1 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Zombie53 with { Pitch = 0.2f, Volume = 0.85f }, NPC.Center);
			if (timer < 32)
				pounceTarget = player.Center + player.velocity * 10f;
			if (!Main.dedServ && timer % 5 == 0) {
				Vector2 snout = NPC.Center + new Vector2(NPC.direction * 18f, -10f);
				VfxArt.DustBurst(snout, new Color(115, 220, 255), 3, 6f, 2.2f, 0.95f, 1.4f);
			}
			if (timer >= HowlTicks && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StatePounce;
				timer = 0;
				Vector2 delta = pounceTarget - NPC.Center;
				float vx = MathHelper.Clamp(delta.X / 44f, -9.5f, 9.5f);
				float vy = MathHelper.Clamp(-10.5f + delta.Y * 0.015f, -12.5f, -8.5f);
				NPC.velocity = new Vector2(vx, vy);
				NPC.direction = vx >= 0f ? 1 : -1;
				NPC.netUpdate = true;
			}
		}

		private void RunPounce() {
			timer++;
			if (!Main.dedServ && Main.rand.NextBool(2)) {
				Dust d = Dust.NewDustPerfect(NPC.Center, DustID.IceTorch, -NPC.velocity * 0.15f, 0, new Color(110, 215, 255), 1.15f);
				d.noGravity = true;
			}
			if ((timer > 12 && (NPC.velocity.Y == 0f || NPC.collideX)) || timer > 85) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					state = StateRecover;
					timer = 0;
					NPC.netUpdate = true;
				}
			}
		}

		private void RunRecover() {
			NPC.velocity.X *= 0.85f;
			if (++timer >= 36 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateStalk;
				timer = 0;
				NPC.netUpdate = true;
			}
		}
	}
}
