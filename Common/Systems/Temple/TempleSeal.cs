using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Wispbound.Content.Items.Temple;
using Wispbound.Common.Net;

namespace Wispbound.Common.Systems.Temple;

/// <summary>The altar's seal: it sleeps until both keys sit in their pillars, then stays awake for the whole world.</summary>
public class TempleSeal : ModSystem
{
	private static bool sun, moon;

	/// <summary>Top left of the altar, or zero in worlds made before the pillars existed.</summary>
	public static Point Altar { get; set; }

	public static bool Open => sun && moon;
	public static bool Locked => Altar != Point.Zero && !Open;
	public static bool Inserted(bool wantsMoon) => wantsMoon ? moon : sun;

	private static int Key(bool wantsMoon) => wantsMoon ? ModContent.ItemType<MoonKey>() : ModContent.ItemType<SunKey>();

	/// <summary>Spends one key of the local player on its pillar.</summary>
	public static void Insert(Player player, bool wantsMoon) {
		// The packet goes before the inventory sync, so the server still sees the key.
		if (Main.netMode == NetmodeID.MultiplayerClient) {
			ModPacket packet = Packets.Begin(PacketType.SanctumOpen);
			packet.Write(wantsMoon);
			packet.Send();
		}
		player.ConsumeItem(Key(wantsMoon));
		Set(wantsMoon);
		TempleUnlock.Inserted(wantsMoon);
	}

	/// <summary>Testing: turns both pillars on or off without keys. Single player only.</summary>
	internal static void Force(bool open) {
		if (!open) {
			(sun, moon) = (false, false);
			return;
		}
		foreach (bool wantsMoon in new[] { false, true })
			if (!Inserted(wantsMoon)) {
				Set(wantsMoon);
				TempleUnlock.Inserted(wantsMoon);
			}
	}

	private static void Set(bool wantsMoon) {
		bool before = Open;
		if (wantsMoon)
			moon = true;
		else
			sun = true;
		if (!before && Open)
			TempleUnlock.Start();
	}

	public static void Read(BinaryReader reader, int whoAmI) {
		bool wantsMoon = reader.ReadBoolean();
		if (Inserted(wantsMoon) || (uint)whoAmI >= Main.maxPlayers || !Main.player[whoAmI].HasItem(Key(wantsMoon)))
			return;
		Set(wantsMoon);
		NetMessage.SendData(MessageID.WorldData);
	}

	public override void ClearWorld() => (sun, moon, Altar) = (false, false, Point.Zero);

	public override void SaveWorldData(TagCompound tag) {
		if (Altar == Point.Zero)
			return;
		tag["altar"] = new Vector2(Altar.X, Altar.Y);
		tag["sunKey"] = sun;
		tag["moonKey"] = moon;
	}

	public override void LoadWorldData(TagCompound tag) {
		Altar = tag.ContainsKey("altar") ? tag.Get<Vector2>("altar").ToPoint() : Point.Zero;
		(sun, moon) = (tag.GetBool("sunKey"), tag.GetBool("moonKey"));
	}

	public override void NetSend(BinaryWriter writer) {
		writer.Write((short)Altar.X);
		writer.Write((short)Altar.Y);
		writer.Write(sun);
		writer.Write(moon);
	}

	public override void NetReceive(BinaryReader reader) {
		bool before = Open, hadSun = sun, hadMoon = moon, known = Altar != Point.Zero;
		Altar = new Point(reader.ReadInt16(), reader.ReadInt16());
		(sun, moon) = (reader.ReadBoolean(), reader.ReadBoolean());
		// Keys turned by someone else; on joining there is nothing to replay.
		if (known && sun && !hadSun)
			TempleUnlock.Inserted(false);
		if (known && moon && !hadMoon)
			TempleUnlock.Inserted(true);
		if (!before && Open)
			TempleUnlock.Start();
	}
}
