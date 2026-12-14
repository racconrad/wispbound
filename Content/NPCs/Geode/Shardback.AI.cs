using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Geode
{
	public partial class Shardback
	{
		private const byte StateWalk = 0;
		private const byte StateCurl = 1;
		private const byte StateRoll = 2;
		private const byte StateDizzy = 3;
		private const int CurlTicks = 38;
		private const int DizzyTicks = 150;

		private byte state;
		private byte bouncesLeft;
		private sbyte rollDir = 1;
		private int timer;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write(bouncesLeft);
			writer.Write(rollDir);
			writer.Write((short)timer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			bouncesLeft = reader.ReadByte();
			rollDir = reader.ReadSByte();
			timer = reader.ReadInt16();
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) => state != StateDizzy;

		public override bool PreAI() {
			NPC.dontTakeDamage = state != StateDizzy;
			NPC.damage = state == StateDizzy ? 0 : NPC.defDamage;
			if (state == StateWalk) {
				NPC.rotation = 0f;
				return true;
			}
			if (state == StateCurl)
				RunCurl();
			else if (state == StateRoll)
				RunRoll();
			else
				RunDizzy();
			return false;
		}

		public override void PostAI() {
			if (state != StateWalk || NPC.velocity.Y != 0f || !NPC.HasValidTarget)
				return;
			Player player = Main.player[NPC.target];
			if (++timer >= 30 && NPC.Distance(player.Center) <= 460f && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateCurl;
				timer = 0;
				rollDir = player.Center.X >= NPC.Center.X ? (sbyte)1 : (sbyte)-1;
				NPC.direction = rollDir;
				NPC.netUpdate = true;
			}
		}

		private void RunCurl() {
			NPC.velocity.X *= 0.8f;
			NPC.rotation = MathF.Sin(timer * 0.7f) * 0.25f;
			if (timer == 0 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.2f }, NPC.Center);
			if (!Main.dedServ && timer % 5 == 0)
				VfxArt.DustBurst(NPC.Center, new Color(175, 225, 255), 3, 14f, 2f, 0.9f);
			if (++timer >= CurlTicks && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateRoll;
				bouncesLeft = 3;
				timer = 0;
				NPC.velocity = new Vector2(rollDir * 10.5f, -2.5f);
				NPC.netUpdate = true;
			}
		}

		private void RunRoll() {
			timer++;
			NPC.direction = rollDir;
			NPC.rotation += rollDir * 0.34f;
			NPC.velocity.X = rollDir * 10.5f;
			float stepSpeed = 1f;
			Collision.StepUp(ref NPC.position, ref NPC.velocity, NPC.width, NPC.height, ref stepSpeed, ref NPC.gfxOffY);

			if (NPC.collideX) {
				rollDir = (sbyte)-rollDir;
				NPC.velocity = new Vector2(rollDir * 10.5f, -4.5f);
				if (bouncesLeft > 0)
					bouncesLeft--;
				if (!Main.dedServ) {
					SoundEngine.PlaySound(SoundID.Item10 with { Pitch = -0.1f }, NPC.Center);
					VfxArt.DustBurst(NPC.Center, new Color(185, 230, 255), 10, 10f, 3.2f, 1.05f);
				}
				if (Main.netMode != NetmodeID.MultiplayerClient)
					NPC.netUpdate = true;
			}

			if ((bouncesLeft == 0 || timer >= 145) && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateDizzy;
				timer = 0;
				NPC.velocity.X *= 0.35f;
				NPC.netUpdate = true;
			}
		}

		private void RunDizzy() {
			NPC.velocity.X *= 0.85f;
			NPC.rotation = MathHelper.Lerp(NPC.rotation, MathF.Sin(timer * 0.22f) * 0.14f, 0.2f);
			if (++timer >= DizzyTicks && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateWalk;
				timer = 0;
				NPC.rotation = 0f;
				NPC.netUpdate = true;
			}
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (state == StateDizzy) {
				for (int i = 0; i < 3; i++) {
					float a = Main.GlobalTimeWrappedHourly * 6f + i * MathHelper.TwoPi / 3f;
					Vector2 pt = NPC.Top + new Vector2(MathF.Cos(a) * 18f, MathF.Sin(a) * 5f - 8f) - screenPos;
					VfxArt.Flare(spriteBatch, pt, new Color(255, 235, 130), a, new Vector2(14f), 0.9f);
				}
			}
			else if (state == StateRoll) {
				VfxArt.Ring(spriteBatch, NPC.Center - screenPos, new Color(165, 225, 255), NPC.rotation, 24f, 0.55f);
			}
		}
	}
}
