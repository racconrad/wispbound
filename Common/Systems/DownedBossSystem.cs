using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Systems
{
	public class DownedBossSystem : ModSystem
	{
		public static bool downedElderWisp;
		public static bool downedHollowSovereign;
		public static bool downedThreshold;
		// The mod's newer bosses, by internal name.
		public static readonly HashSet<string> Downed = new();

		public static void MarkDowned(string boss) {
			if (Main.netMode == NetmodeID.MultiplayerClient || !Downed.Add(boss)) return;
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		}

		public override void ClearWorld() {
			downedElderWisp = false;
			downedHollowSovereign = false;
			downedThreshold = false;
			Downed.Clear();
		}

		public override void OnWorldLoad() => ClearWorld();
		public override void OnWorldUnload() => ClearWorld();

		public override void SaveWorldData(TagCompound tag) {
			if (downedElderWisp)
				tag["downedElderWisp"] = true;
			if (downedHollowSovereign)
				tag["downedHollowSovereign"] = true;
			if (downedThreshold)
				tag["downedThreshold"] = true;
			if (Downed.Count > 0)
				tag["downedBosses"] = Downed.ToList();
		}

		public override void LoadWorldData(TagCompound tag) {
			downedElderWisp = tag.GetBool("downedElderWisp");
			downedHollowSovereign = tag.GetBool("downedHollowSovereign");
			downedThreshold = tag.GetBool("downedThreshold");
			Downed.Clear();
			Downed.UnionWith(tag.GetList<string>("downedBosses"));
		}

		public override void NetSend(BinaryWriter writer) {
			writer.Write(downedElderWisp);
			writer.Write(downedHollowSovereign);
			writer.Write(downedThreshold);
			writer.Write((byte)Downed.Count);
			foreach (string boss in Downed) writer.Write(boss);
		}

		public override void NetReceive(BinaryReader reader) {
			downedElderWisp = reader.ReadBoolean();
			downedHollowSovereign = reader.ReadBoolean();
			downedThreshold = reader.ReadBoolean();
			Downed.Clear();
			for (int i = reader.ReadByte(); i > 0; i--) Downed.Add(reader.ReadString());
		}
	}
}
