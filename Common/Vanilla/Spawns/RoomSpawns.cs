using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Common.Systems.Temple;
using Wispbound.Content.Items.Temple;

namespace Wispbound.Common.Vanilla.Spawns;

/// <summary>Each generated room is a nest of its own: its creatures, and more of them.</summary>
public class RoomSpawns : GlobalNPC
{
	// The dungeon guardian keeps the rooms until Skeletron falls, so they stay untouched before that.
	private static RoomKind? Active(Player player) =>
		StructureRooms.At(player.Center) is { } kind && (!StructureRooms.InDungeon(kind) || NPC.downedBoss3) ? kind : null;

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (Active(player) is not { } kind || kind == RoomKind.Sanctum)
			return;
		bool temple = kind is >= RoomKind.SunShrine and < RoomKind.Sanctum;
		spawnRate = Math.Max(1, spawnRate / (temple ? 3 : 2));
		maxSpawns += temple ? 6 : 3;
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
		if (Active(spawnInfo.Player) is not { } kind)
			return;
		pool.Clear();
		foreach (int type in Creatures(kind))
			pool[type] = 1f;
		if (Main.hardMode && (kind == RoomKind.SnowRuin || NPC.downedPlantBoss) && Elite(kind) is int elite && elite > 0)
			pool[elite] = 0.5f;
		if (kind == RoomKind.Treasury && Main.hardMode)
			pool[NPCID.Mimic] = 0.15f;
	}

	// A key that was thrown away can be won back from the creatures of its hoard.
	public override void OnKill(NPC npc) {
		if (StructureRooms.At(npc.Center) is not (RoomKind.SunKeyHoard or RoomKind.MoonKeyHoard)
			|| TempleSeal.Inserted(StructureRooms.At(npc.Center) == RoomKind.MoonKeyHoard) || !Main.rand.NextBool(25))
			return;
		int key = StructureRooms.At(npc.Center) == RoomKind.SunKeyHoard ? ModContent.ItemType<SunKey>() : ModContent.ItemType<MoonKey>();
		foreach (Player player in Main.ActivePlayers)
			if (player.HasItem(key))
				return;
		Item.NewItem(npc.GetSource_Loot(), npc.Hitbox, key);
	}

	private static int[] Creatures(RoomKind kind) => kind switch {
		RoomKind.Traps => [NPCID.CursedSkull, NPCID.AngryBones],
		RoomKind.Greenhouse => [NPCID.SpikedJungleSlime, NPCID.Hornet],
		RoomKind.Punishment => [NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.CursedSkull],
		RoomKind.Library => [NPCID.CursedSkull, NPCID.DarkCaster],
		RoomKind.Arena => [NPCID.AngryBonesBigHelmet, NPCID.DarkCaster, NPCID.CursedSkull],
		RoomKind.Crypt => [NPCID.Ghost, NPCID.Skeleton],
		RoomKind.Laboratory => [NPCID.DungeonSlime, NPCID.DarkCaster],
		RoomKind.Cistern => [NPCID.DarkCaster, NPCID.DungeonSlime],
		RoomKind.Armory => [NPCID.AngryBonesBig, NPCID.AngryBonesBigMuscle],
		RoomKind.Chapel => [NPCID.CursedSkull, NPCID.Ghost],
		RoomKind.Treasury => [NPCID.AngryBones, NPCID.CursedSkull],
		RoomKind.SunShrine or RoomKind.Vault => [NPCID.Lihzahrd, NPCID.FlyingSnake],
		RoomKind.Offering => [NPCID.FlyingSnake],
		RoomKind.Prison => [NPCID.LihzahrdCrawler, NPCID.Lihzahrd],
		RoomKind.Garden => [NPCID.FlyingSnake, NPCID.LihzahrdCrawler],
		RoomKind.Workshop => [NPCID.Lihzahrd],
		RoomKind.SunKeyHoard or RoomKind.MoonKeyHoard => [NPCID.Lihzahrd, NPCID.LihzahrdCrawler, NPCID.FlyingSnake],
		RoomKind.SnowRuin => [NPCID.UndeadViking, NPCID.IceBat, NPCID.SnowFlinx],
		RoomKind.JungleVault => [NPCID.AngryBones, NPCID.SpikedJungleSlime],
		RoomKind.EvilVault => [NPCID.AngryBones, NPCID.CursedSkull],
		RoomKind.HallowVault => [NPCID.CursedSkull, NPCID.DarkCaster],
		RoomKind.FrozenVault => [NPCID.AngryBones, NPCID.IceBat],
		RoomKind.DesertVault => [NPCID.AngryBones, NPCID.DungeonSlime],
		_ => [],
	};

	private static int Elite(RoomKind kind) => kind switch {
		RoomKind.Traps or RoomKind.Armory => NPCID.BlueArmoredBones,
		RoomKind.Punishment or RoomKind.Treasury => NPCID.Paladin,
		RoomKind.Library or RoomKind.Laboratory => NPCID.DiabolistRed,
		RoomKind.Crypt or RoomKind.Cistern => NPCID.Necromancer,
		RoomKind.Chapel or RoomKind.Arena => NPCID.RaggedCaster,
		RoomKind.SnowRuin => NPCID.ArmoredViking,
		_ => 0,
	};
}
