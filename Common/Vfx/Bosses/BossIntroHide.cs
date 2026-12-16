using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Content.NPCs.Abyss;

namespace Wispbound.Common.Vfx.Bosses;

// While its entrance plays the boss itself is shown, but its separate parts (hands, arms, fists, hooks) are not: the scene draws its own versions of them moving into place.
public sealed class BossIntroHide : ModSystem
{
	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

	public override void Load() {
		On_Main.DrawNPCDirect += (orig, self, batch, npc, behindTiles, screenPos) => {
			int owner = Owner(npc);
			// The guardian of the sanctum is assembled by its scene, so its body waits out of sight too.
			bool rising = npc.type == NPCID.Golem && StructureRooms.At(npc.Center) == RoomKind.Sanctum;
			if (npc.IsABestiaryIconDummy || owner == npc.type && !rising || !BossIntroSystem.Conceals(owner)) orig(self, batch, npc, behindTiles, screenPos);
		};
	}

	private static int Owner(NPC npc) {
		if (npc.ModNPC is SovereignPiece) return ModContent.NPCType<HollowSovereign>();
		return npc.type switch {
			NPCID.SkeletronHand => NPCID.SkeletronHead,
			NPCID.PrimeCannon or NPCID.PrimeSaw or NPCID.PrimeVice or NPCID.PrimeLaser => NPCID.SkeletronPrime,
			NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail => NPCID.EaterofWorldsHead,
			NPCID.TheDestroyerBody or NPCID.TheDestroyerTail => NPCID.TheDestroyer,
			NPCID.Creeper => NPCID.BrainofCthulhu,
			NPCID.PlanterasHook or NPCID.PlanterasTentacle => NPCID.Plantera,
			NPCID.GolemHead or NPCID.GolemFistLeft or NPCID.GolemFistRight or NPCID.GolemHeadFree => NPCID.Golem,
			_ => npc.type,
		};
	}
}
