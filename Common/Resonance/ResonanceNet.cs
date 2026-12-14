using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Common.Resonance
{
	public enum ResonancePacket : byte { ApplyMark = 1, ReactionVisual = 3, ChaosRoll = 5, ReactionBolt = 6, IriySummon = 7, GearGift = 8, EventRequest = 9, ManaTake = 10, MoonPurchases = 11, WorldTravel = 12, ManaGive = 13, SanctumOpen = 14 }

	public static class ResonanceNet
	{
		private static ModPacket BeginPacket(ResonancePacket type) {
			ModPacket p = ModContent.GetInstance<Wispbound>().GetPacket();
			p.Write((byte)type);
			return p;
		}

		public static void SendApplyMark(NPC npc, ResonanceHit hit) {
			if (Main.netMode != NetmodeID.MultiplayerClient) return;
			ModPacket p = BeginPacket(ResonancePacket.ApplyMark);
			p.Write((short)npc.whoAmI); p.Write((byte)hit.Mark); p.Write((byte)hit.HitClass); p.Write(hit.Damage);
			p.Write(new BitsByte(hit.IsCrit, hit.IsWhip, hit.IsMinion, hit.IsCloseMelee));
			p.Send();
		}

		public static void BroadcastReactionVisual(NPC npc, ReactionId id, HitClass triggerClass,
			ClassFinisher finisher, int concordClasses, int owner, Color color, int[] chainTargets) {
			if (Main.netMode != NetmodeID.Server) return;
			ModPacket p = BeginPacket(ResonancePacket.ReactionVisual);
			p.Write((short)npc.whoAmI); p.Write((byte)id); p.Write((byte)triggerClass);
			p.Write((byte)finisher); p.Write((byte)concordClasses); p.Write((byte)owner);
			p.Write(color.PackedValue);
			byte count = (byte)(chainTargets?.Length ?? 0);
			p.Write(count);
			for (int i = 0; i < count; i++) p.Write((short)chainTargets[i]);
			p.Send();
		}

		internal static void SendChaosRoll(int owner, int roll) {
			ModPacket p = BeginPacket(ResonancePacket.ChaosRoll);
			p.Write((sbyte)roll); p.Send(owner);
		}

		internal static void SendBolt(int source, int owner, Vector2 position, Vector2 velocity, int damage, int mode, float hue) {
			ModPacket p = BeginPacket(ResonancePacket.ReactionBolt);
			p.Write((short)source); p.WriteVector2(position); p.WriteVector2(velocity);
			p.Write(damage); p.Write((byte)mode); p.Write(hue); p.Send(owner);
		}

		public static void HandlePacket(BinaryReader reader, int whoAmI) {
			switch ((ResonancePacket)reader.ReadByte()) {
                case ResonancePacket.IriySummon when Main.netMode == NetmodeID.Server: IriySummonNet.Read(reader, whoAmI); break;
				case ResonancePacket.EventRequest when Main.netMode == NetmodeID.Server: VanillaEvents.EventRequests.Read(reader); break;
				case ResonancePacket.ManaTake when Main.netMode == NetmodeID.Server: Content.Items.Eternia.ManaCofferEntity.Read(ResonancePacket.ManaTake, reader, whoAmI); break;
				case ResonancePacket.ManaGive when Main.netMode == NetmodeID.Server: Content.Items.Eternia.ManaCofferEntity.Read(ResonancePacket.ManaGive, reader, whoAmI); break;
				case ResonancePacket.MoonPurchases when Main.netMode == NetmodeID.Server: Moon.MoonPurchases.Read(reader, whoAmI); break;
				case ResonancePacket.WorldTravel when Main.netMode == NetmodeID.Server: Moon.WorldTravelPlayer.Read(reader, whoAmI); break;
				case ResonancePacket.SanctumOpen when Main.netMode == NetmodeID.Server: Systems.Temple.TempleSeal.Read(reader, whoAmI); break;
				case ResonancePacket.GearGift: GearGiftPlayer.Read(reader, whoAmI); break;
				case ResonancePacket.ApplyMark when Main.netMode == NetmodeID.Server: ReadApplyMark(reader, whoAmI); break;
				case ResonancePacket.ReactionVisual when Main.netMode == NetmodeID.MultiplayerClient: ReadReactionVisual(reader); break;
				case ResonancePacket.ChaosRoll when Main.netMode == NetmodeID.MultiplayerClient:
					Main.LocalPlayer.GetModPlayer<ResonancePlayer>().ReceiveChaosRoll(reader.ReadSByte()); break;
				case ResonancePacket.ReactionBolt when Main.netMode == NetmodeID.MultiplayerClient:
					ReadBolt(reader); break;
			}
		}

		private static void ReadApplyMark(BinaryReader r, int whoAmI) {
			int npcIdx = r.ReadInt16(); Mark mark = (Mark)r.ReadByte(); HitClass cls = (HitClass)r.ReadByte();
			int dmg = r.ReadInt32(); BitsByte flags = r.ReadByte();
			if ((uint)whoAmI >= Main.maxPlayers || (uint)npcIdx >= Main.maxNPCs || dmg <= 0 ||
				mark is < Mark.Haunt or > Mark.Void || cls > HitClass.Summon) return;
			NPC npc = Main.npc[npcIdx];
			if (!Resonance.CanMark(npc)) return;
			Resonance.ResolveAuthoritative(npc, new ResonanceHit {
				Mark = mark, HitClass = cls, Owner = whoAmI, Damage = dmg,
				IsCrit = flags[0], IsWhip = flags[1], IsMinion = flags[2], IsCloseMelee = flags[3]
			});
		}

		private static void ReadReactionVisual(BinaryReader r) {
			int npcIdx = r.ReadInt16(); ReactionId id = (ReactionId)r.ReadByte(); HitClass cls = (HitClass)r.ReadByte();
			ClassFinisher fin = (ClassFinisher)r.ReadByte(); int concord = r.ReadByte(); int owner = r.ReadByte();
			Color color = new() { PackedValue = r.ReadUInt32() };
			int count = r.ReadByte();
			int[] chain = count == 0 ? System.Array.Empty<int>() : new int[count];
			for (int i = 0; i < count; i++) chain[i] = r.ReadInt16();
			if ((uint)npcIdx >= Main.maxNPCs || id is ReactionId.None or > ReactionId.ResonantSurge) return;
			foreach (int index in chain) if ((uint)index >= Main.maxNPCs) return;
			NPC npc = Main.npc[npcIdx];
			ReactionEffects.PlayVisualsLocal(npc.Center, id, fin, color, concord, owner, chain);
			if (owner == Main.myPlayer && Main.LocalPlayer.active) ReactionEffects.ApplyClientRewards(Main.LocalPlayer, id, cls, fin, npc.Center);
		}

		private static void ReadBolt(BinaryReader r) {
			int source = r.ReadInt16(); Vector2 position = r.ReadVector2(), velocity = r.ReadVector2();
			int damage = r.ReadInt32(), mode = r.ReadByte(); float hue = r.ReadSingle();
			if ((uint)source < Main.maxNPCs && Main.LocalPlayer.active && !Main.LocalPlayer.dead)
				ReactionEffects.SpawnBolt(Main.npc[source], position, velocity, Main.myPlayer, damage, mode, hue);
		}
	}
}
