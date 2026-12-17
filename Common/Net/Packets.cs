using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Players;
using Wispbound.Common.Resonance;
using Wispbound.Common.Systems.Sky;
using Wispbound.Common.Systems.Temple;
using Wispbound.Common.VanillaEvents;
using Wispbound.Content.Items.Eternia;

namespace Wispbound.Common.Net;

// The first byte of every packet of the mod. The values go on the wire.
public enum PacketType : byte {
	ApplyMark = 1, ReactionVisual = 3, ChaosRoll = 5, ReactionBolt = 6, IriySummon = 7, GearGift = 8,
	EventRequest = 9, ManaTake = 10, MoonPurchases = 11, WorldTravel = 12, ManaGive = 13, SanctumOpen = 14, Agitation = 15, Cutscene = 16, Deflect = 17, Reload = 18, Mockery = 19, Harpooned = 20, Bridge = 21, PrismMark = 22,
}

/// <summary>Starts the mod's packets and hands each incoming one to the system that wrote it.</summary>
public static class Packets
{
	public static ModPacket Begin(PacketType type) {
		ModPacket packet = ModContent.GetInstance<Wispbound>().GetPacket();
		packet.Write((byte)type);
		return packet;
	}

	public static void Handle(BinaryReader reader, int whoAmI) {
		bool server = Main.netMode == NetmodeID.Server, client = Main.netMode == NetmodeID.MultiplayerClient;
		PacketType type = (PacketType)reader.ReadByte();
		switch (type) {
			case PacketType.ApplyMark when server: ResonanceNet.ReadApplyMark(reader, whoAmI); break;
			case PacketType.ReactionVisual when client: ResonanceNet.ReadReactionVisual(reader); break;
			case PacketType.ChaosRoll when client: ResonanceNet.ReadChaosRoll(reader); break;
			case PacketType.ReactionBolt when client: ResonanceNet.ReadBolt(reader); break;
			case PacketType.IriySummon when server: IriySummonNet.Read(whoAmI); break;
			case PacketType.GearGift: GearGiftPlayer.Read(reader, whoAmI); break;
			case PacketType.EventRequest when server: EventRequests.Read(reader); break;
			case PacketType.ManaTake or PacketType.ManaGive when server: ManaCofferEntity.Read(type, reader, whoAmI); break;
			case PacketType.MoonPurchases when server: Moon.MoonPurchases.Read(reader, whoAmI); break;
			case PacketType.WorldTravel when server: Moon.WorldTravelPlayer.Read(reader, whoAmI); break;
			case PacketType.SanctumOpen when server: TempleSeal.Read(reader, whoAmI); break;
			case PacketType.Agitation when client: Menace.AgitationPlayer.Read(reader); break;
			case PacketType.Deflect when server: Swords.SwordDeflect.Read(reader, whoAmI); break;
			case PacketType.Bridge: Bridges.BridgeNet.Read(reader, whoAmI); break;
			case PacketType.Harpooned when server: Reworks.ReworkNPC.Read(reader, whoAmI); break;
			case PacketType.PrismMark when server: Content.Items.Prism.PrismNPC.Read(reader); break;
			case PacketType.Reload: Arsenal.ReloadNet.Read(reader, whoAmI); break;
			case PacketType.Mockery when client: Mockery.MockeryScreen.Laugh(); break;
			case PacketType.Cutscene when client: Cutscenes.CutsceneSystem.Read(reader); break;
		}
	}
}
