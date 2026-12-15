using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Menace;

/// <summary>What lives in the corruption and the crimson hits harder and lasts longer, in every difficulty.</summary>
public class EvilBiomes : GlobalNPC
{
	private const float Life = 1.2f, Damage = 1.15f;
	private const int Defense = 2;

	private static readonly HashSet<int> Kinds = new() {
		NPCID.EaterofSouls, NPCID.DevourerHead, NPCID.DevourerBody, NPCID.DevourerTail, NPCID.Corruptor, NPCID.CorruptSlime,
		NPCID.Slimer, NPCID.CursedHammer, NPCID.Clinger, NPCID.DarkMummy, NPCID.Crimera, NPCID.FaceMonster, NPCID.BloodCrawler,
		NPCID.BloodCrawlerWall, NPCID.Herpling, NPCID.Crimslime, NPCID.CrimsonAxe, NPCID.FloatyGross, NPCID.IchorSticker,
		NPCID.BloodFeeder, NPCID.BloodJelly, NPCID.BloodMummy,
	};

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => Kinds.Contains(entity.type)
		|| entity.ModNPC is { } npc && npc.Mod.Name == nameof(Wispbound)
			&& (npc.Texture.Contains("/Corruption/") || npc.Texture.Contains("/Crimson/"));

	public override void SetDefaults(NPC entity) {
		entity.lifeMax = (int)(entity.lifeMax * Life);
		entity.damage = (int)(entity.damage * Damage);
		entity.defense += Defense;
	}
}
