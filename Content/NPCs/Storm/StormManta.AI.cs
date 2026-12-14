using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.NPCs.Storm
{
	public partial class StormManta
	{
		private const byte StatePosition = 0;
		private const byte StateTelegraph = 1;
		private const byte StateStrafe = 2;
		private const byte StatePullUp = 3;
		private const int TelegraphTicks = 38;

		private byte state;
		private byte nodesDropped;
		private sbyte strafeDir = 1;
		private int timer;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write(nodesDropped);
			writer.Write(strafeDir);
			writer.Write((short)timer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			nodesDropped = reader.ReadByte();
			strafeDir = reader.ReadSByte();
			timer = reader.ReadInt16();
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
			switch (state) {
				case StatePosition: RunPosition(player); break;
				case StateTelegraph: RunTelegraph(); break;
				case StateStrafe: RunStrafe(); break;
				default: RunPullUp(); break;
			}
			NPC.spriteDirection = state == StateTelegraph || state == StateStrafe
				? strafeDir
				: (NPC.velocity.X < 0f ? -1 : 1);
			Lighting.AddLight(NPC.Center, 0.25f, 0.42f, 0.55f);
		}

		private void RunPosition(Player player) {
			float side = NPC.Center.X < player.Center.X ? -1f : 1f;
			Vector2 targetPos = player.Center + new Vector2(side * 270f, -155f);
			Vector2 delta = targetPos - NPC.Center;
			Vector2 desired = delta.LengthSquared() < 32f * 32f ? delta * 0.12f : delta.SafeNormalize(Vector2.UnitY) * 6.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.08f);

			if ((++timer >= 95 || (timer >= 45 && delta.Length() < 75f)) && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateTelegraph;
				timer = 0;
				nodesDropped = 0;
				strafeDir = player.Center.X >= NPC.Center.X ? (sbyte)1 : (sbyte)-1;
				NPC.netUpdate = true;
			}
		}

		private void RunTelegraph() {
			NPC.velocity *= 0.85f;
			if (timer == 0 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item93 with { Pitch = 0.2f, Volume = 0.7f }, NPC.Center);
			if (!Main.dedServ && timer % 3 == 0) {
				VfxArt.SpawnDust(NPC.Center + Main.rand.NextVector2Circular(24f, 12f), new Vector2(strafeDir * 2.5f, 0f), DustID.TintableDustLighted, BossColors.Storm, 1f);
			}
			if (++timer >= TelegraphTicks && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateStrafe;
				timer = 0;
				NPC.velocity = new Vector2(strafeDir * 9.5f, 0f);
				NPC.netUpdate = true;
			}
		}

		private void RunStrafe() {
			NPC.velocity = new Vector2(strafeDir * 9.5f, 0f);
			if (!Main.dedServ && timer % 2 == 0)
				VfxArt.SpawnDust(NPC.Center, -NPC.velocity * 0.1f, DustID.TintableDustLighted, BossColors.Storm, 0.9f);

			if (timer >= 8 && (timer - 8) % 12 == 0 && nodesDropped < 5) {
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int delay = 36 + nodesDropped * 14;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
						ModContent.ProjectileType<StormChargeNode>(), 15, 0f, Main.myPlayer, delay, 0f);
				}
				if (!Main.dedServ)
					VfxArt.DustBurst(NPC.Center, new Color(150, 230, 255), 6, 10f, 2f, 0.95f);
				nodesDropped++;
			}

			if (++timer >= 64 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StatePullUp;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunPullUp() {
			NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(strafeDir * 2.5f, -3.2f), 0.08f);
			if (++timer >= 42 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StatePosition;
				timer = 0;
				NPC.netUpdate = true;
			}
		}
	}
}
