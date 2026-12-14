using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.VanillaEvents.Eternia;

namespace Wispbound.Common.VanillaEvents;

internal enum EventRequest : byte { SlimeRain, Martians, Damage, Pierce, Flame, Ichor, Stars, Shield, Sweep, Laser, Mend, Stasis, Purge, Fury, Aegis, BlueMoon, StarNight }

// What a player asks of an event; only the server (or the single player) carries it out, and it checks each one.
internal static class EventRequests
{
	internal static void Send(EventRequest request) {
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			Apply(request);
			return;
		}
		ModPacket packet = ModContent.GetInstance<Wispbound>().GetPacket();
		packet.Write((byte)ResonancePacket.EventRequest);
		packet.Write((byte)request);
		packet.Send();
	}

	internal static void Read(BinaryReader reader) => Apply((EventRequest)reader.ReadByte());

	private static void Apply(EventRequest request) {
		switch (request) {
			case EventRequest.SlimeRain:
				if (!Main.slimeRain && !Main.raining) Main.StartSlimeRain();
				break;
			case EventRequest.Martians:
				if (Main.invasionType != 0 || !NPC.downedGolemBoss) break;
				Main.StartInvasion(InvasionID.MartianMadness);
				if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
				break;
			case >= EventRequest.Damage and <= EventRequest.Ichor:
				EterniaPower.Upgrade(request);
				break;
			case >= EventRequest.Stars and <= EventRequest.Aegis:
				EterniaSpells.Cast(request);
				break;
			case EventRequest.BlueMoon when Moon.BlueMoon.SkyFree:
				Moon.BlueMoon.Set(true);
				break;
			case EventRequest.StarNight when Moon.BlueMoon.SkyFree:
				Moon.StarNight.Set(true);
				break;
		}
	}
}
