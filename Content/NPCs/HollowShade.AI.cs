using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.NPCs
{
	public partial class HollowShade
	{
		private const byte StateDrift = 0;
		private const byte StateDive = 1;
		private const byte StateTravel = 2;
		private const byte StateTelegraph = 3;
		private const byte StateErupt = 4;
		private const byte StateRecover = 5;

		private byte state;
		private int timer;
		private Vector2 diveTarget;
		private Vector2 eruptPos;
		private Vector2 eruptDir;

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(state);
			writer.Write((short)timer);
			writer.WriteVector2(diveTarget);
			writer.WriteVector2(eruptPos);
			writer.WriteVector2(eruptDir);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			state = reader.ReadByte();
			timer = reader.ReadInt16();
			diveTarget = reader.ReadVector2();
			eruptPos = reader.ReadVector2();
			eruptDir = reader.ReadVector2();
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) => state != StateTravel && state != StateTelegraph;

		public override void AI() {
			if (!NPC.HasValidTarget)
				NPC.TargetClosest(false);
			if (!NPC.HasValidTarget) {
				NPC.dontTakeDamage = false;
				NPC.velocity *= 0.94f;
				NPC.EncourageDespawn(10);
				return;
			}
			Player player = Main.player[NPC.target];
			NPC.dontTakeDamage = state == StateTravel;

			switch (state) {
				case StateDrift: RunDrift(player); break;
				case StateDive: RunDive(player); break;
				case StateTravel: RunTravel(player); break;
				case StateTelegraph: RunTelegraph(); break;
				case StateErupt: RunErupt(); break;
				default: RunRecover(); break;
			}
			float vis = 1f - NPC.alpha / 255f;
			Lighting.AddLight(NPC.Center, 0.22f * vis, 0.1f * vis, 0.35f * vis);
		}

		private void RunDrift(Player player) {
			NPC.alpha = (int)MathHelper.Max(NPC.alpha - 12, 20);
			Vector2 desired = (player.Center + new Vector2(0f, -64f) - NPC.Center).SafeNormalize(Vector2.UnitY) * 3.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
			NPC.direction = player.Center.X >= NPC.Center.X ? 1 : -1;
			if (++timer >= 95 && Main.netMode != NetmodeID.MultiplayerClient
				&& TryFindSolidNear(NPC.Center, 11, out Vector2 sink) && TryFindEruptSurface(player, out _, out _)) {
				diveTarget = sink;
				state = StateDive;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunDive(Player player) {
			Vector2 toSink = diveTarget - NPC.Center;
			NPC.velocity = toSink.SafeNormalize(Vector2.UnitY) * 7.2f;
			NPC.alpha = (int)MathHelper.Min(NPC.alpha + 14, 245);
			if (!Main.dedServ && Main.rand.NextBool(2))
				Dust.NewDustPerfect(NPC.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.1f).noGravity = true;
			if ((toSink.Length() < 20f || ++timer >= 38) && Main.netMode != NetmodeID.MultiplayerClient) {
				state = TryFindEruptSurface(player, out eruptPos, out eruptDir) ? StateTravel : StateDrift;
				timer = 0;
				NPC.netUpdate = true;
			}
		}

		private void RunRecover() {
			NPC.velocity *= 0.9f;
			if (++timer >= 36 && Main.netMode != NetmodeID.MultiplayerClient) {
				state = StateDrift;
				timer = 0;
				NPC.netUpdate = true;
			}
		}
	}
}
