using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Wispbound.Common.VanillaEvents;

// Pirates and Martians: half again as long, told in five rounds with a breather between them.
public class InvasionRounds : ModSystem
{
	private const int Rounds = 5, Breather = 60 * 20;
	private const float Stretch = 1.5f;

	internal static int Round, Rest;

	internal static bool Ours => Main.invasionType is InvasionID.PirateInvasion or InvasionID.MartianMadness && Main.invasionSize > 0;

	internal static EventStatus? Status => !Ours || Round == 0 ? null
		: new(EventHud.Text(Main.invasionType == InvasionID.PirateInvasion ? "Pirates" : "Martians"),
			Rest > 0 ? EventHud.Text("Rest", Round, Rounds, Rest / 60 + 1) : EventHud.Text("Round", Round, Rounds));

	public override void ClearWorld() => Round = Rest = 0;

	public override void PostUpdateTime() {
		if (Rest > 0) Rest--;
	}

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		if (!Ours) {
			if (Round > 0) Set(0, 0);
			return;
		}
		if (Round == 0) {
			Main.invasionSize = (int)(Main.invasionSize * Stretch);
			Main.invasionSizeStart = (int)(Main.invasionSizeStart * Stretch);
			Set(1, 0);
			return;
		}
		int done = Main.invasionSizeStart - Main.invasionSize;
		int now = Math.Min(Rounds, 1 + done * Rounds / Math.Max(1, Main.invasionSizeStart));
		if (now <= Round) return;
		Set(now, Breather);
		EventHud.Announce("Next", Round, Rounds);
	}

	private static void Set(int round, int rest) {
		Round = round;
		Rest = rest;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	public override void SaveWorldData(TagCompound tag) {
		if (Round > 0) tag["invasionRound"] = Round;
	}

	public override void LoadWorldData(TagCompound tag) => Round = tag.GetInt("invasionRound");

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)Round);
		writer.Write((short)Rest);
	}

	public override void NetReceive(BinaryReader reader) {
		Round = reader.ReadByte();
		Rest = reader.ReadInt16();
	}
}
