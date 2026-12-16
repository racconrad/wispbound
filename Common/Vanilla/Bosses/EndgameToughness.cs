using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses;

// The two last fights are tougher than vanilla: the cultist mostly in life, the Moon Lord in defense and damage.
public class EndgameToughness : GlobalNPC
{
	public override bool IsLoadingEnabled(Mod mod) =>
		!ModLoader.HasMod("CalamityMod") && !ModLoader.HasMod("FargowiltasSouls") && !ModLoader.HasMod("InfernumMode");

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		entity.type is NPCID.MoonLordCore or NPCID.MoonLordHand or NPCID.MoonLordHead or NPCID.CultistBoss;

	public override void SetDefaults(NPC entity) {
		if (!WispboundWorldConfig.Now.BossToughness) return;
		bool cultist = entity.type == NPCID.CultistBoss;
		entity.lifeMax = (int)(entity.lifeMax * (cultist ? 1.75f : 1.25f));
		entity.defense += cultist ? 8 : 16;
		entity.damage = (int)Math.Round(entity.damage * (cultist ? 1.2f : 1.45f));
	}
}
