using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Cutscenes;

/// <summary>The pillars wait for the Cultist's last rite before they come down.</summary>
public class LunarRite : ModSystem
{
	internal const int Wait = 240;

	private static int left;
	private static bool releasing;

	public override void Load() => On_WorldGen.TriggerLunarApocalypse += Delay;

	public override void ClearWorld() => left = 0;

	public override void PreSaveAndQuit() {
		if (left > 0) Summon();
	}

	private static void Delay(On_WorldGen.orig_TriggerLunarApocalypse orig) {
		int cultist = NPC.FindFirstNPC(NPCID.CultistBoss);
		if (releasing || cultist < 0 || Main.netMode == NetmodeID.MultiplayerClient) {
			orig();
			return;
		}
		left = Wait;
		CutsceneSystem.Play(Scene.Rite, Main.npc[cultist].Center);
	}

	public override void PostUpdateWorld() {
		if (left > 0 && --left == 0) Summon();
	}

	private static void Summon() {
		left = 0;
		releasing = true;
		try { WorldGen.TriggerLunarApocalypse(); }
		finally { releasing = false; }
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
		foreach (NPC npc in Main.ActiveNPCs) {
			int pillar = Array.FindIndex(Pillars.All, p => p.Npc == npc.type);
			if (pillar >= 0) CutsceneSystem.Play(Scene.Arrive, npc.Center, pillar);
		}
	}
}

public class PillarDeath : GlobalNPC
{
	public override void OnKill(NPC npc) {
		int pillar = Array.FindIndex(Pillars.All, p => p.Npc == npc.type);
		if (pillar >= 0) CutsceneSystem.Play(Scene.Fall, npc.Center, pillar);
	}
}
