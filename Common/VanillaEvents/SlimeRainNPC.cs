using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents;

// Which slimes come during the rain, at every depth, and how each round hardens them.
public class SlimeRainNPC : GlobalNPC
{
	private static bool IsSlime(NPC npc) => npc.aiStyle == NPCAIStyleID.Slime && !npc.boss && !npc.friendly;

	public override void OnKill(NPC npc) {
		if (npc.type == NPCID.KingSlime) SlimeRainEvent.Win();
		else if (IsSlime(npc)) SlimeRainEvent.Kill();
	}

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (SlimeRainEvent.Active && IsSlime(npc)) modifiers.FinalDamage /= 1f + 0.12f * (SlimeRainEvent.Round - 1);
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (SlimeRainEvent.Active && IsSlime(npc)) modifiers.SourceDamage *= 1f + 0.1f * (SlimeRainEvent.Round - 1);
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!SlimeRainEvent.Active || SlimeRainEvent.Boss) return;
		spawnRate = (int)(spawnRate / (1.5f + 0.2f * SlimeRainEvent.Round));
		maxSpawns += 2 + SlimeRainEvent.Round;
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (!SlimeRainEvent.Active || spawnInfo.Invasion) return;
		if (pool.ContainsKey(0)) pool[0] *= 0.2f;
		Player player = spawnInfo.Player;
		bool late = SlimeRainEvent.Round >= 3;
		bool below = player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight;
		pool[NPCID.BlueSlime] = 0.4f;
		if (player.ZoneUnderworldHeight) pool[NPCID.LavaSlime] = 0.5f;
		else if (below) pool[NPCID.MotherSlime] = 0.25f;
		else if (Main.raining) pool[NPCID.UmbrellaSlime] = 0.2f;
		if (late) pool[NPCID.SlimeSpiked] = 0.2f;
		if (player.ZoneSnow) pool[late ? NPCID.SpikedIceSlime : NPCID.IceSlime] = 0.3f;
		if (player.ZoneDesert) pool[NPCID.SandSlime] = 0.3f;
		if (player.ZoneJungle && late) pool[NPCID.SpikedJungleSlime] = 0.3f;
		if (player.ZoneDungeon) pool[NPCID.DungeonSlime] = 0.3f;
		if (!Main.hardMode) return;
		pool[NPCID.IlluminantSlime] = 0.15f;
		pool[NPCID.ToxicSludge] = 0.15f;
		if (player.ZoneCorrupt) pool[NPCID.CorruptSlime] = 0.25f;
		if (player.ZoneCrimson) pool[NPCID.Crimslime] = 0.25f;
		if (SlimeRainEvent.Round >= 4) pool[NPCID.RainbowSlime] = 0.03f;
	}
}
