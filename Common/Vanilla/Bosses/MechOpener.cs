using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Vanilla.Bosses;

// Whichever mechanical boss is faced first has less life; once one has fallen, the rest come at full strength.
public class MechOpener : GlobalNPC
{
	private const float Life = 0.8f;

	public override bool IsLoadingEnabled(Mod mod) => !BossPatternNPC.Overhauled;

	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
		entity.type is NPCID.TheDestroyer or NPCID.TheDestroyerBody or NPCID.TheDestroyerTail or NPCID.Retinazer or NPCID.Spazmatism
			or NPCID.SkeletronPrime or NPCID.PrimeCannon or NPCID.PrimeSaw or NPCID.PrimeVice or NPCID.PrimeLaser;

	public override void SetDefaults(NPC entity) {
		if (!NPC.downedMechBossAny) entity.lifeMax = (int)(entity.lifeMax * Life);
	}
}
