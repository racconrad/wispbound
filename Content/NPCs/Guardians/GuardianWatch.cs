using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.NPCs.Guardians;

// Tells nearby guardians when a player harms the harmless, or hunts what they hunt.
public sealed class GuardianWatch : GlobalNPC
{
	private static readonly HashSet<int> Evil = new() {
		NPCID.EaterofSouls, NPCID.DevourerHead, NPCID.CorruptSlime, NPCID.Corruptor, NPCID.Clinger,
		NPCID.Crimera, NPCID.FaceMonster, NPCID.BloodCrawler, NPCID.BloodCrawlerWall, NPCID.Herpling,
		NPCID.Crimslime, NPCID.FloatyGross, NPCID.IchorSticker, NPCID.Hellbat, NPCID.LavaSlime,
		NPCID.FireImp, NPCID.Demon, NPCID.VoodooDemon, NPCID.BoneSerpentHead, NPCID.Lavabat, NPCID.RedDevil
	};

	public static bool IsEvil(NPC npc) {
		if (Evil.Contains(npc.type)) return true;
		if (npc.ModNPC is not { Mod: Wispbound } modded) return false;
		string area = modded.GetType().Namespace ?? "";
		return area.EndsWith(".Corruption") || area.EndsWith(".Crimson") || area.EndsWith(".Underworld");
	}

	private static bool IsInnocent(NPC npc) => npc.ModNPC is not GuardianAttack && (npc.townNPC || npc.CountsAsACritter);

	// Any creature of its territory counts, except the evil it hunts and other guardians.
	private static bool IsWard(NPC npc) => IsInnocent(npc) || (npc.ModNPC is not GuardianAttack and not GuardianBase && !IsEvil(npc) && !npc.boss);

	public override void PostAI(NPC npc) {
		if (npc.justHit && IsWard(npc)) Alarm(npc, IsInnocent(npc) ? 800f : 500f);
	}

	public override void OnKill(NPC npc) {
		if (IsInnocent(npc)) Alarm(npc);
		else if (npc.lastInteraction < Main.maxPlayers && IsEvil(npc))
			foreach (NPC other in Main.ActiveNPCs)
				if (other.ModNPC is GuardianBase guardian && other.DistanceSQ(npc.Center) < 700f * 700f)
					guardian.Favour(Main.player[npc.lastInteraction]);
	}

	private static void Alarm(NPC victim, float range = 800f) {
		if (Main.netMode == NetmodeID.MultiplayerClient || victim.lastInteraction >= Main.maxPlayers) return;
		foreach (NPC other in Main.ActiveNPCs)
			if (other.ModNPC is GuardianBase guardian && guardian.Home.DistanceSQ(victim.Center) < range * range)
				guardian.Enrage(victim.lastInteraction);
	}
}
