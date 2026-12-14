using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.VanillaEvents;

// Slime Rain as an event: five rounds of kills, King Slime at the end, then a light drizzle.
public class SlimeRainEvent : ModSystem
{
	internal const int Rounds = 5;
	private const int AftermathTicks = 60 * 180, DripEvery = 200, BossPatience = 60 * 10;

	// 0 idle, 1 to Rounds fighting, Rounds + 1 the king.
	internal static int Round;
	private static int kills, goal, aftermath, missing;

	internal static bool Active => Round > 0;
	internal static bool Boss => Round > Rounds;

	internal static EventStatus? Status => !Active ? null
		: Boss ? new(EventHud.Text("Slime"), EventHud.Text("King"))
		: new(EventHud.Text("Slime"), EventHud.Text("Round", Round, Rounds), goal == 0 ? 0f : kills / (float)goal);

	public override void ClearWorld() => Round = kills = goal = aftermath = missing = 0;

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		if (aftermath > 0) Drizzle();
		if (!Main.slimeRain) {
			if (Active) Set(0);
			return;
		}
		aftermath = 0;
		if (!Active) Set(1);
		// Vanilla would call King Slime after a flat kill count; here the rounds decide.
		Main.slimeRainKillCount = 0;
		if (Boss) WatchKing();
	}

	private static void Set(int round) {
		Round = round;
		kills = missing = 0;
		int players = 0;
		foreach (Player _ in Main.ActivePlayers) players++;
		goal = (int)((15 + round * 5) * (1f + 0.5f * Math.Max(0, players - 1)));
		if (round > 0) Main.slimeRainTime = Math.Max(Main.slimeRainTime, 60 * 300);
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	internal static void Kill() {
		if (!Active || Boss) return;
		if (++kills < goal) {
			if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
			return;
		}
		Set(Round + 1);
		if (!Boss) {
			EventHud.Announce("Next", Round, Rounds);
			return;
		}
		foreach (Player player in Main.ActivePlayers) {
			if (player.dead) continue;
			NPC.SpawnOnPlayer(player.whoAmI, NPCID.KingSlime);
			break;
		}
	}

	internal static void Win() {
		if (!Boss) return;
		Set(0);
		Main.StopSlimeRain();
		aftermath = AftermathTicks;
		EventHud.Announce("SlimeWon");
	}

	private static void WatchKing() {
		Main.slimeRainTime = Math.Max(Main.slimeRainTime, 3600);
		missing = NPC.AnyNPCs(NPCID.KingSlime) ? 0 : missing + 1;
		if (missing < BossPatience) return;
		Set(0);
		Main.StopSlimeRain();
	}

	private static void Drizzle() {
		if (--aftermath % DripEvery != 0 || NPC.CountNPCS(NPCID.BlueSlime) >= 8) return;
		foreach (Player player in Main.ActivePlayers) {
			if (player.dead || !player.ZoneOverworldHeight) continue;
			NPC.NewNPC(new EntitySource_WorldEvent(), (int)player.Center.X + Main.rand.Next(-600, 601), (int)player.Center.Y - 700,
				NPCID.BlueSlime);
		}
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((byte)Round);
		writer.Write((short)kills);
		writer.Write((short)goal);
	}

	public override void NetReceive(BinaryReader reader) {
		Round = reader.ReadByte();
		kills = reader.ReadInt16();
		goal = reader.ReadInt16();
	}
}
