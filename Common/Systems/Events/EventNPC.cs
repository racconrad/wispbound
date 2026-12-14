using System;
using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Content.NPCs.Events;

namespace Wispbound.Common.Systems.Events;

/// <summary>Tags NPCs spawned by an event so they persist, report kills and march on the Kupala fern.</summary>
public class EventNPC : GlobalNPC
{
	public bool InEvent;

	public override bool InstancePerEntity => true;

	public override bool CheckActive(NPC npc) => !InEvent;

	public override void OnKill(NPC npc) {
		if (InEvent)
			EventSystem.NotifyKill(npc);
	}

	public override void PostAI(NPC npc) {
		if (!InEvent || npc.friendly || EventSystem.Current != EventId.KupalaNight)
			return;

		foreach (Player _ in EventWorld.Players(npc.Center, 180f))
			return;

		int fern = NPC.FindFirstNPC(ModContent.NPCType<KupalaFern>());
		if (fern < 0)
			return;

		// Their own AI chases players; override it so an unopposed wave reaches the fern.
		float dx = Main.npc[fern].Center.X - npc.Center.X;
		if (Math.Abs(dx) < 8f)
			return;
		npc.direction = Math.Sign(dx);
		npc.velocity.X = npc.direction * 2f;
		if (npc.noGravity)
			npc.velocity.Y = Math.Sign(Main.npc[fern].Center.Y - npc.Center.Y) * 1.2f;
		else if (npc.collideX && npc.velocity.Y == 0f)
			npc.velocity.Y = -7f;
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter) => bitWriter.WriteBit(InEvent);

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader) => InEvent = bitReader.ReadBit();
}
