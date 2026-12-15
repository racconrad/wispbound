using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Net;

namespace Wispbound.Common.Resonance
{
	public static class ResonanceNet
	{
		public static void SendApplyMark(NPC npc, ResonanceHit hit) {
			if (Main.netMode != NetmodeID.MultiplayerClient) return;
			ModPacket p = Packets.Begin(PacketType.ApplyMark);
			p.Write((short)npc.whoAmI); p.Write((byte)hit.Mark); p.Write((byte)hit.HitClass); p.Write(hit.Damage);
			p.Write(new BitsByte(hit.IsCrit, hit.IsWhip, hit.IsMinion, hit.IsCloseMelee));
			p.Write(hit.ItemType);
			p.Send();
		}

		public static void BroadcastReactionVisual(NPC npc, ReactionId id, HitClass triggerClass,
			ClassFinisher finisher, int concordClasses, int owner, Color color, int[] chainTargets, int tier) {
			if (Main.netMode != NetmodeID.Server) return;
			ModPacket p = Packets.Begin(PacketType.ReactionVisual);
			p.Write((short)npc.whoAmI); p.Write((byte)id); p.Write((byte)triggerClass);
			p.Write((byte)finisher); p.Write((byte)concordClasses); p.Write((byte)owner);
			p.Write(color.PackedValue);
			p.Write((byte)tier);
			byte count = (byte)(chainTargets?.Length ?? 0);
			p.Write(count);
			for (int i = 0; i < count; i++) p.Write((short)chainTargets[i]);
			p.Send();
		}

		internal static void SendChaosRoll(int owner, int roll) {
			ModPacket p = Packets.Begin(PacketType.ChaosRoll);
			p.Write((sbyte)roll); p.Send(owner);
		}

		internal static void SendBolt(int source, int owner, Vector2 position, Vector2 velocity, int damage, int mode, float hue) {
			ModPacket p = Packets.Begin(PacketType.ReactionBolt);
			p.Write((short)source); p.WriteVector2(position); p.WriteVector2(velocity);
			p.Write(damage); p.Write((byte)mode); p.Write(hue); p.Send(owner);
		}

		internal static void ReadChaosRoll(BinaryReader r) =>
			Main.LocalPlayer.GetModPlayer<ResonancePlayer>().ReceiveChaosRoll(r.ReadSByte());

		internal static void ReadApplyMark(BinaryReader r, int whoAmI) {
			int npcIdx = r.ReadInt16(); Mark mark = (Mark)r.ReadByte(); HitClass cls = (HitClass)r.ReadByte();
			int dmg = r.ReadInt32(); BitsByte flags = r.ReadByte(); int item = r.ReadInt32();
			if ((uint)whoAmI >= Main.maxPlayers || (uint)npcIdx >= Main.maxNPCs || dmg <= 0 ||
				mark is < Mark.Haunt or > Mark.Void || cls > HitClass.Summon) return;
			NPC npc = Main.npc[npcIdx];
			if (!Resonance.CanMark(npc)) return;
			Resonance.ResolveAuthoritative(npc, new ResonanceHit {
				Mark = mark, HitClass = cls, Owner = whoAmI, Damage = dmg,
				IsCrit = flags[0], IsWhip = flags[1], IsMinion = flags[2], IsCloseMelee = flags[3], ItemType = item
			});
		}

		internal static void ReadReactionVisual(BinaryReader r) {
			int npcIdx = r.ReadInt16(); ReactionId id = (ReactionId)r.ReadByte(); HitClass cls = (HitClass)r.ReadByte();
			ClassFinisher fin = (ClassFinisher)r.ReadByte(); int concord = r.ReadByte(); int owner = r.ReadByte();
			Color color = new() { PackedValue = r.ReadUInt32() };
			int tier = r.ReadByte();
			int count = r.ReadByte();
			int[] chain = count == 0 ? System.Array.Empty<int>() : new int[count];
			for (int i = 0; i < count; i++) chain[i] = r.ReadInt16();
			if ((uint)npcIdx >= Main.maxNPCs || id is ReactionId.None or > ReactionId.ResonantSurge) return;
			foreach (int index in chain) if ((uint)index >= Main.maxNPCs) return;
			NPC npc = Main.npc[npcIdx];
			ReactionEffects.PlayVisualsLocal(npc.Center, id, fin, color, concord, owner, chain, tier);
			if (owner == Main.myPlayer && Main.LocalPlayer.active) ReactionEffects.ApplyClientRewards(Main.LocalPlayer, id, cls, fin, npc.Center);
		}

		internal static void ReadBolt(BinaryReader r) {
			int source = r.ReadInt16(); Vector2 position = r.ReadVector2(), velocity = r.ReadVector2();
			int damage = r.ReadInt32(), mode = r.ReadByte(); float hue = r.ReadSingle();
			if ((uint)source < Main.maxNPCs && Main.LocalPlayer.active && !Main.LocalPlayer.dead)
				ReactionEffects.SpawnBolt(Main.npc[source], position, velocity, Main.myPlayer, damage, mode, hue);
		}
	}
}
