using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Structures;
using Wispbound.Common.Config;

namespace Wispbound.Common.Vanilla.Bosses;

/// <summary>Golem fought in its own sanctum is tougher and hits harder.</summary>
public class SanctumGolem : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => npc.type is NPCID.Golem or NPCID.GolemHead
		or NPCID.GolemHeadFree or NPCID.GolemFistLeft or NPCID.GolemFistRight;

	private static bool Home(NPC npc) => WispboundWorldConfig.Now.BossToughness && StructureRooms.At(npc.Center) == RoomKind.Sanctum;

	public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers) {
		if (Home(npc))
			modifiers.FinalDamage *= 0.7f;
	}

	public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
		if (Home(npc))
			modifiers.SourceDamage *= 1.3f;
	}
}
