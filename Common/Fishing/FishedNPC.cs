using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.Fishing;

// The catch grown into a small boss: its own name, far more life and a crate inside.
public class FishedNPC : GlobalNPC
{
	public override bool InstancePerEntity => true;

	private bool fished;

	private static bool Catchable(int type) =>
		type is NPCID.Crab or NPCID.IceSlime or NPCID.GiantShelly or NPCID.Mimic or NPCID.Zombie;

	internal static bool Out() {
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.TryGetGlobalNPC(out FishedNPC mark) && mark.fished) return true;
		return false;
	}

	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (source is not EntitySource_FishedOut || !Catchable(npc.type)) return;
		fished = true;
		npc.lifeMax = npc.life = Main.hardMode ? 4000 : 600;
		npc.damage = (int)(npc.damage * 1.4f);
		npc.defense += 6;
		npc.knockBackResist *= 0.2f;
		npc.value *= 10f;
		Name(npc);
		npc.netUpdate = true;
	}

	private static void Name(NPC npc) => npc.GivenName = Language.GetTextValue("Mods.Wispbound.Fishing.Name" + npc.type);

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(fished);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) {
		if (!bitReader.ReadBit() || fished) return;
		fished = true;
		npc.lifeMax = Main.hardMode ? 4000 : 600;
		Name(npc);
	}

	public override void OnKill(NPC npc) {
		if (fished) FishingReward.Drop(npc);
	}
}
