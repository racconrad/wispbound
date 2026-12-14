using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs
{
	internal partial class SpiritSerpentHead
	{
		private const byte StateApproach = 0;
		private const byte StateTelegraph = 1;
		private const byte StateCoil = 2;
		private const byte StateBroken = 3;

		private byte coilState;
		private float orbitAngle;
		private float orbitRadius = 235f;
		private sbyte orbitDir = 1;
		private int timer;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(coilState);
			writer.Write(orbitAngle);
			writer.Write(orbitRadius);
			writer.Write(orbitDir);
			writer.Write((short)timer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			coilState = reader.ReadByte();
			orbitAngle = reader.ReadSingle();
			orbitRadius = reader.ReadSingle();
			orbitDir = reader.ReadSByte();
			timer = reader.ReadInt16();
		}

		public override void AI() {
			if (!NPC.HasValidTarget) {
				ForcedTargetPosition = null;
				return;
			}
			Player player = Main.player[NPC.target];
			switch (coilState) {
				case StateApproach: RunApproach(player); break;
				case StateTelegraph: RunTelegraph(player); break;
				case StateCoil: RunCoil(player); break;
				default: RunBroken(player); break;
			}
			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(NPC.Center, 0.25f, 0.45f, 0.6f);
		}

		private void RunApproach(Player player) {
			Vector2 offset = NPC.Center - player.Center;
			float angle = offset.LengthSquared() < 1f ? 0f : offset.ToRotation();
			Vector2 entry = player.Center + angle.ToRotationVector2() * 235f;
			ForcedTargetPosition = entry;
			if (NPC.Distance(entry) < 75f && Main.netMode != NetmodeID.MultiplayerClient) {
				coilState = StateTelegraph;
				orbitAngle = angle;
				orbitRadius = 235f;
				orbitDir = Main.rand.NextBool() ? (sbyte)1 : (sbyte)-1;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunTelegraph(Player player) {
			if (++timer == 1 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.15f }, NPC.Center);
			SteerOrbit(player, 0.036f, 6.4f);
			if (!Main.dedServ && timer % 3 == 0)
				VfxArt.DustBurst(NPC.Center, new Color(155, 240, 255), 2, 6f, 1.5f, 0.9f);
			if (timer >= 36 && Main.netMode != NetmodeID.MultiplayerClient) {
				coilState = StateCoil;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunCoil(Player player) {
			timer++;
			orbitRadius = MathF.Max(60f, orbitRadius - 0.8f);
			float angStep = MathHelper.Clamp(7.2f / MathF.Max(orbitRadius, 60f), 0.035f, 0.115f);
			SteerOrbit(player, angStep, 7.6f);
			if (((orbitRadius <= 62f && timer >= 245) || NPC.Distance(player.Center) > 420f)
				&& Main.netMode != NetmodeID.MultiplayerClient) {
				coilState = StateBroken;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunBroken(Player player) {
			Vector2 away = (NPC.Center - player.Center).SafeNormalize(Vector2.UnitY);
			ForcedTargetPosition = player.Center + away * 330f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, away * 6.5f, 0.08f);
			if (++timer >= 105 && Main.netMode != NetmodeID.MultiplayerClient) {
				coilState = StateApproach;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void SteerOrbit(Player player, float angularStep, float speed) {
			orbitAngle += orbitDir * angularStep;
			Vector2 slot = player.Center + orbitAngle.ToRotationVector2() * orbitRadius;
			ForcedTargetPosition = slot;
			NPC.velocity = Vector2.Lerp(NPC.velocity, (slot - NPC.Center).SafeNormalize(Vector2.UnitX) * speed, 0.22f);
		}

		public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => BreakCoil();
		public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => BreakCoil();

		private void BreakCoil() {
			if (coilState != StateTelegraph && coilState != StateCoil)
				return;
			coilState = StateBroken;
			timer = 0;
			if (NPC.HasValidTarget)
				NPC.velocity = (NPC.Center - Main.player[NPC.target].Center).SafeNormalize(Vector2.UnitY) * 8.5f;
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.Item27 with { Pitch = 0.2f }, NPC.Center);
				VfxArt.DustBurst(NPC.Center, new Color(180, 245, 255), 16, 14f, 4f, 1.15f);
			}
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.netUpdate = true;
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (coilState != StateTelegraph && coilState != StateCoil)
				return;
			float pulse = 0.55f + 0.35f * MathF.Sin(Main.GlobalTimeWrappedHourly * 14f);
			VfxArt.Ring(spriteBatch, NPC.Center - screenPos, new Color(145, 235, 255), Main.GlobalTimeWrappedHourly * 3f, 22f, pulse);
		}
	}
}
