using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.NPCs.Storm
{
	public partial class GaleWisp
	{
		private const byte StateOrbit = 0;
		private const byte StateTelegraph = 1;
		private const byte StateRecover = 2;
		private const int TelegraphTicks = 36;

		private byte state;
		private int timer;
		private float gustAngle;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write((short)timer);
			writer.Write(gustAngle);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			timer = reader.ReadInt16();
			gustAngle = reader.ReadSingle();
		}

		public override void AI() {
			if (!NPC.HasValidTarget && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.TargetClosest(false);
				NPC.netUpdate = true;
			}
			if (!NPC.HasValidTarget) {
				NPC.velocity.Y -= 0.1f;
				NPC.EncourageDespawn(10);
				return;
			}
			Player player = Main.player[NPC.target];
			if (state == StateOrbit)
				RunOrbit(player);
			else if (state == StateTelegraph)
				RunTelegraph();
			else
				RunRecover();

			NPC.spriteDirection = player.Center.X < NPC.Center.X ? -1 : 1;
			Lighting.AddLight(NPC.Center, 0.22f, 0.35f, 0.42f);
		}

		private void RunOrbit(Player player) {
			Vector2 toMe = NPC.Center - player.Center;
			float dist = toMe.Length();
			float side = toMe.X < 0f ? -1f : 1f;
			Vector2 anchor = player.Center + new Vector2(side * 210f, -80f + MathF.Sin(Main.GameUpdateCount * 0.05f + NPC.whoAmI) * 45f);
			Vector2 desired = (anchor - NPC.Center).SafeNormalize(Vector2.UnitY) * 4.8f;
			if (dist < 130f)
				desired = toMe.SafeNormalize(Vector2.UnitX) * 5.8f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.08f);

			if (++timer >= 95 && dist < 440f && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateTelegraph;
				timer = 0;
				gustAngle = (player.Center - NPC.Center).ToRotation();
				NPC.netUpdate = true;
			}
		}

		private void RunTelegraph() {
			NPC.velocity *= 0.86f;
			if (timer == 0 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.DD2_BookStaffCast with { Pitch = 0.3f, Volume = 0.7f }, NPC.Center);
			if (!Main.dedServ && timer % 3 == 0) {
				Vector2 offset = Main.rand.NextVector2CircularEdge(36f, 36f);
				Dust d = Dust.NewDustPerfect(NPC.Center + offset, DustID.Cloud, -offset * 0.1f, 80, new Color(205, 242, 255), 1f);
				d.noGravity = true;
			}
			if (++timer < TelegraphTicks)
				return;

			Vector2 dir = gustAngle.ToRotationVector2();
			NPC.velocity = -dir * 3.5f;
			if (!Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item66 with { Pitch = 0.2f, Volume = 0.8f }, NPC.Center);
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + dir * 20f, dir * 7.5f,
					ModContent.ProjectileType<GaleGust>(), 0, 0f, Main.myPlayer);
				state = StateRecover;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunRecover() {
			NPC.velocity *= 0.94f;
			if (++timer >= 35 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateOrbit;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (state != StateTelegraph)
				return;
			float t = timer / (float)TelegraphTicks;
			VfxArt.Ring(spriteBatch, NPC.Center - screenPos, new Color(185, 238, 255),
				Main.GlobalTimeWrappedHourly * 6f, 34f * (1.1f - 0.55f * t), 0.7f * t);
		}
	}
}
