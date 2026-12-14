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

namespace Wispbound.Content.NPCs
{
	public partial class SpiritFairy
	{
		private const byte StateSolo = 0;
		private const byte StatePaired = 1;
		private const byte StateStunned = 2;
		private const int StunTicks = 150;
		private const float PairRange = 360f;

		private byte state;
		private int partnerId = -1;
		private int timer;
		private int beamProj = -1;

		internal bool IsStunned => state == StateStunned;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write((short)partnerId);
			writer.Write((short)timer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			partnerId = reader.ReadInt16();
			timer = reader.ReadInt16();
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) => !IsStunned;

		public override bool PreAI() {
			if (state != StateStunned)
				return true;
			NPC.damage = 0;
			NPC.velocity *= 0.92f;
			NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + 0.05f, -2f, 1.4f);
			NPC.rotation = MathF.Sin(timer * 0.35f) * 0.35f;
			if (--timer <= 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateSolo;
				NPC.damage = NPC.defDamage;
				NPC.rotation = 0f;
				NPC.netUpdate = true;
			}
			return false;
		}

		public override void PostAI() {
			Lighting.AddLight(NPC.Center, IsStunned ? 0.15f : 0.4f, 0.25f, 0.5f);
			if (state == StateStunned)
				return;
			NPC.damage = NPC.defDamage;
			NPC.rotation = 0f;
			if (state == StatePaired) {
				UpdatePaired();
			}
			else if (Main.netMode != NetmodeID.MultiplayerClient && ++timer >= 30) {
				timer = 0;
				TryPair();
			}
		}

		private void UpdatePaired() {
			if (!TryGetPartner(out NPC mate)) {
				EnterStun();
				return;
			}
			if (NPC.HasValidTarget) {
				Player target = Main.player[NPC.target];
				float side = NPC.whoAmI < partnerId ? -1f : 1f;
				Vector2 desired = target.Center + new Vector2(side * 125f, -55f + MathF.Sin(Main.GameUpdateCount * 0.04f + side) * 40f);
				NPC.velocity = Vector2.Lerp(NPC.velocity, (desired - NPC.Center).SafeNormalize(Vector2.Zero) * 4.2f, 0.08f);
			}
			if (NPC.whoAmI >= partnerId || Main.netMode == NetmodeID.MultiplayerClient)
				return;
			bool beamAlive = beamProj >= 0 && beamProj < Main.maxProjectiles && Main.projectile[beamProj].active
				&& Main.projectile[beamProj].type == ModContent.ProjectileType<FairyTetherBeam>();
			if (beamAlive) {
				timer = 0;
				return;
			}
			if (++timer >= 55 && NPC.Distance(mate.Center) <= PairRange) {
				timer = 0;
				beamProj = Projectile.NewProjectile(NPC.GetSource_FromAI(), (NPC.Center + mate.Center) * 0.5f, Vector2.Zero,
					ModContent.ProjectileType<FairyTetherBeam>(), 11, 0f, Main.myPlayer, NPC.whoAmI, partnerId);
				NPC.netUpdate = true;
			}
		}

		private void TryPair() {
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI == NPC.whoAmI || other.type != Type || other.ModNPC is not SpiritFairy mate)
					continue;
				if (mate.state != StateSolo || NPC.Distance(other.Center) > PairRange)
					continue;
				partnerId = other.whoAmI;
				mate.partnerId = NPC.whoAmI;
				state = mate.state = StatePaired;
				timer = 35;
				NPC.netUpdate = other.netUpdate = true;
				return;
			}
		}

		private void EnterStun() {
			partnerId = beamProj = -1;
			state = StateStunned;
			timer = StunTicks;
			NPC.damage = 0;
			if (!Main.dedServ) {
				SoundEngine.PlaySound(SoundID.NPCHit5 with { Pitch = -0.35f }, NPC.Center);
				VfxArt.DustBurst(NPC.Center, new Color(255, 225, 130), 12, 12f, 2.8f, 1.05f);
			}
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.netUpdate = true;
		}

		private bool TryGetPartner(out NPC mate) {
			mate = partnerId >= 0 && partnerId < Main.maxNPCs ? Main.npc[partnerId] : null;
			return mate is { active: true } && mate.type == Type && mate.ModNPC is SpiritFairy other && !other.IsStunned;
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (!IsStunned)
				return;
			for (int i = 0; i < 3; i++) {
				float a = Main.GlobalTimeWrappedHourly * 6f + i * MathHelper.TwoPi / 3f;
				Vector2 pt = NPC.Top + new Vector2(MathF.Cos(a) * 14f, MathF.Sin(a) * 4f - 6f) - screenPos;
				VfxArt.Flare(spriteBatch, pt, new Color(255, 235, 135), a, new Vector2(12f), 0.85f);
			}
		}
	}
}
