using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Dungeon;
using Wispbound.Content.NPCs.Fae.Unseelie;

namespace Wispbound.Common.Vanilla.Dungeon;

/// <summary>A harsher dungeon, harsher still after Plantera, with fewer spirits to farm.</summary>
public class DungeonFoes : GlobalNPC
{
	private const int SpiritsRemoved = 65; // percent

	private static readonly HashSet<int> Vanilla = [
		NPCID.AngryBones, NPCID.AngryBonesBig, NPCID.AngryBonesBigMuscle, NPCID.AngryBonesBigHelmet, NPCID.DarkCaster,
		NPCID.CursedSkull, NPCID.DungeonSlime, NPCID.WaterSphere, NPCID.SpikeBall, NPCID.BlazingWheel,
		NPCID.BlueArmoredBones, NPCID.BlueArmoredBonesMace, NPCID.BlueArmoredBonesNoPants, NPCID.BlueArmoredBonesSword,
		NPCID.RustyArmoredBonesAxe, NPCID.RustyArmoredBonesFlail, NPCID.RustyArmoredBonesSword, NPCID.RustyArmoredBonesSwordNoArmor,
		NPCID.HellArmoredBones, NPCID.HellArmoredBonesSpikeShield, NPCID.HellArmoredBonesMace, NPCID.HellArmoredBonesSword,
		NPCID.Necromancer, NPCID.NecromancerArmored, NPCID.RaggedCaster, NPCID.RaggedCasterOpenCoat, NPCID.DiabolistRed,
		NPCID.DiabolistWhite, NPCID.SkeletonSniper, NPCID.TacticalSkeleton, NPCID.SkeletonCommando, NPCID.Paladin,
		NPCID.GiantCursedSkull, NPCID.BoneLee, NPCID.DungeonSpirit,
	];

	internal static bool Is(NPC npc) => Vanilla.Contains(npc.type)
		|| npc.ModNPC is Gashadokuro or ShroudFae;

	internal const float DamageBoost = 1.25f;

	public override void SetDefaults(NPC npc) {
		if (!Is(npc))
			return;
		npc.lifeMax = (int)(npc.lifeMax * (NPC.downedPlantBoss ? 1.3f : 1.25f));
		npc.damage = (int)(npc.damage * DamageBoost);
	}

	// The spirit keeps its drop; it just rises far less often.
	public override void OnSpawn(NPC npc, IEntitySource source) {
		if (npc.type == NPCID.DungeonSpirit && Main.rand.Next(100) < SpiritsRemoved)
			npc.active = false;
	}
}
