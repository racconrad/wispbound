using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Town;
using Wispbound.Common.Config;

namespace Wispbound.Common.Town;

/// <summary>At night somebody without a house may leave; those who stay pace around in a panic.</summary>
public class TownHomeless : GlobalNPC
{
	// A grace period after dusk to give them a house.
	private const int Grace = 5400, LeaveOneIn = 4;
	private bool decided;

	public override bool InstancePerEntity => true;

	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) => lateInstantiation && Restless(npc);

	// Out in the dark with nowhere to go: too frightened for anything else.
	internal static bool Frightened(NPC npc) => !Main.dayTime && npc.homeless && Restless(npc);

	private static bool Restless(NPC npc) => npc.townNPC && !NPCID.Sets.IsTownPet[npc.type]
		&& npc.type is not (NPCID.Guide or NPCID.OldMan or NPCID.TravellingMerchant)
		&& npc.type != ModContent.NPCType<MoonPriestess>();

	public override void PostAI(NPC npc) {
		if (!WispboundWorldConfig.Now.TownBehaviour || Main.netMode == NetmodeID.MultiplayerClient) return;
		if (Main.dayTime || !npc.homeless) {
			decided = false;
			return;
		}
		if (Main.time < Grace || Neighbours.TalkedTo(npc)) return;
		if (!decided) {
			decided = true;
			if (Main.rand.NextBool(LeaveOneIn)) {
				Leave(npc);
				return;
			}
		}
		Panic(npc);
	}

	private static void Panic(NPC npc) {
		if (npc.velocity.Y != 0f) return;
		if (npc.ai[0] != 1f || Main.rand.NextBool(50)) {
			npc.direction = Main.rand.NextBool() ? 1 : -1;
			npc.ai[0] = 1f;
			npc.ai[1] = Main.rand.Next(30, 80);
			npc.netUpdate = true;
		}
		npc.velocity.X = npc.direction * 1.8f;
		if (Main.rand.NextBool(300)) EmoteBubble.NewBubble(EmoteID.EmoteFear, new WorldUIAnchor(npc), 90);
	}

	private static void Leave(NPC npc) {
		ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.Wispbound.Town.Left", npc.GetFullNetName()), new Color(200, 160, 160));
		for (int i = 0; i < 20; i++) Dust.NewDust(npc.position, npc.width, npc.height, DustID.Smoke, Scale: 1.4f);
		npc.active = false;
		npc.netSkip = -1;
		npc.life = 0;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
	}
}
