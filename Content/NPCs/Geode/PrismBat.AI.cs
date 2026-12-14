using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;

namespace Wispbound.Content.NPCs.Geode
{
	public partial class PrismBat
	{
		private const byte StateSeek = 0;
		private const byte StateHang = 1;
		private const byte StateTelegraph = 2;
		private const byte StateReposition = 3;
		private const int TelegraphTicks = 42;

		private byte state;
		private byte shotsFired;
		private int timer;
		private float aimAngle;
		private Vector2 perchPos;
		private bool hasPerch;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write(shotsFired);
			writer.Write((short)timer);
			writer.Write(aimAngle);
			writer.Write(hasPerch);
			writer.WriteVector2(perchPos);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			shotsFired = reader.ReadByte();
			timer = reader.ReadInt16();
			aimAngle = reader.ReadSingle();
			hasPerch = reader.ReadBoolean();
			perchPos = reader.ReadVector2();
		}

		public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone) => KnockLoose();
		public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone) => KnockLoose();

		private void KnockLoose() {
			if (state != StateHang && state != StateTelegraph)
				return;
			state = StateReposition;
			timer = 0;
			hasPerch = false;
			NPC.rotation = 0f;
			if (Main.netMode != NetmodeID.MultiplayerClient)
				NPC.netUpdate = true;
		}

		public override bool PreAI() {
			if (!NPC.HasValidTarget)
				NPC.TargetClosest(false);
			if (state == StateReposition) {
				NPC.rotation = 0f;
				if (++timer >= 85 && Main.netMode != NetmodeID.MultiplayerClient) {
					state = StateSeek;
					shotsFired = 0;
					timer = 0;
					NPC.netUpdate = true;
				}
				return true;
			}
			if (state == StateSeek)
				return RunSeek();
			if (state == StateHang)
				RunHang();
			else
				RunTelegraph();
			return false;
		}

		private bool RunSeek() {
			NPC.rotation = 0f;
			if (!hasPerch && Main.netMode != NetmodeID.MultiplayerClient && ++timer >= 15) {
				timer = 0;
				if (NPC.HasValidTarget && TryFindCeiling(Main.player[NPC.target].Center, out perchPos)) {
					hasPerch = true;
					NPC.netUpdate = true;
				}
			}
			if (!hasPerch)
				return true;
			Vector2 delta = perchPos - NPC.Center;
			if (delta.Length() < 18f) {
				NPC.Center = perchPos;
				NPC.velocity = Vector2.Zero;
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					state = StateHang;
					timer = 0;
					NPC.netUpdate = true;
				}
				return false;
			}
			NPC.velocity = Vector2.Lerp(NPC.velocity, delta.SafeNormalize(-Vector2.UnitY) * 5.2f, 0.12f);
			NPC.direction = NPC.velocity.X >= 0f ? 1 : -1;
			return false;
		}

		private void RunHang() {
			NPC.velocity = Vector2.Zero;
			NPC.rotation = MathHelper.Pi;
			if (!CeilingIntact() || !NPC.HasValidTarget || NPC.Distance(Main.player[NPC.target].Center) > 560f) {
				KnockLoose();
				return;
			}
			Player player = Main.player[NPC.target];
			NPC.direction = player.Center.X >= NPC.Center.X ? 1 : -1;
			if (++timer >= 45 && Main.netMode != NetmodeID.MultiplayerClient) {
				aimAngle = (player.Center - NPC.Center).ToRotation();
				state = StateTelegraph;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunTelegraph() {
			NPC.velocity = Vector2.Zero;
			NPC.rotation = MathHelper.Pi;
			if (!CeilingIntact()) {
				KnockLoose();
				return;
			}
			if (timer == 0 && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.35f, Volume = 0.65f }, NPC.Center);
			if (++timer < TelegraphTicks)
				return;
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 vel = aimAngle.ToRotationVector2() * 9.5f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
					ModContent.ProjectileType<PrismBounceBeam>(), Main.hardMode ? 28 : 14, 0f, Main.myPlayer);
				shotsFired++;
				state = shotsFired >= 2 ? StateReposition : StateHang;
				if (state == StateReposition)
					hasPerch = false;
				timer = 0;
				NPC.netUpdate = true;
			}
		}
	}
}
