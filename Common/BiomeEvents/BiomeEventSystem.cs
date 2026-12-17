using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Menace;
using Wispbound.Common.Systems;

namespace Wispbound.Common.BiomeEvents;

// Now and then the biome someone stands in turns on them for a while. The server decides; clients only hear which.
public class BiomeEventSystem : ModSystem
{
	// In seconds: a quiet spell after each one, then one chance in Odds every second.
	private const int Rest = 420, Odds = 300, Length = 90;

	internal static BiomeEvent Active;
	private static int left, rest = Rest;
	private static float depth;
	private static BiomeEvent seen;
	private static Color shade;

	public override void ClearWorld() => (Active, seen, left, rest, depth) = (BiomeEvent.None, BiomeEvent.None, 0, Rest, 0f);

	private static bool Allowed => WispboundWorldConfig.Now.BiomeEvents && !Main.CurrentFrameFlags.AnyActiveBossNPC
		&& Main.invasionType == 0 && !Main.bloodMoon && !Main.eclipse && !Main.pumpkinMoon && !Main.snowMoon && !DD2Event.Ongoing;

	// New characters and people at home are left alone.
	internal static bool Exposed(Player player) => player.active && !player.dead && player.statLifeMax > 120
		&& !player.GetModPlayer<AgitationPlayer>().Sheltered;

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 60 != 0) return;
		if (Active != BiomeEvent.None) {
			if (--left <= 0 || !Allowed) Change(BiomeEvent.None);
			else BiomeEventHazards.Strike(Active);
			return;
		}
		if (rest > 0) rest--;
		else if (Allowed && Main.rand.NextBool(Odds)) Begin();
	}

	private static void Begin() {
		var players = new System.Collections.Generic.List<Player>();
		foreach (Player player in Main.ActivePlayers)
			if (Exposed(player) && BiomeEventTable.For(player) != BiomeEvent.None) players.Add(player);
		if (players.Count == 0) return;
		left = Length;
		Change(BiomeEventTable.For(players[Main.rand.Next(players.Count)]));
	}

	private static void Change(BiomeEvent next) {
		Active = next;
		if (next == BiomeEvent.None) rest = Rest;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	// Each client names the event for those standing in its biome, from the synced state.
	public override void PostUpdateEverything() {
		if (Main.dedServ) return;
		if (Active != seen && Active != BiomeEvent.None && !Main.gameMenu && BiomeEventTable.For(Main.LocalPlayer) == Active)
			ChatNotice.Popup(Language.GetTextValue("Mods.Wispbound.BiomeEvents." + Active), BiomeEventTable.Look(Active).Mote);
		seen = Active;
	}

	public override void NetSend(BinaryWriter writer) => writer.Write((byte)Active);

	public override void NetReceive(BinaryReader reader) => Active = (BiomeEvent)reader.ReadByte();

	// Only the sky of those inside it changes.
	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		bool inside = Active != BiomeEvent.None && !Main.gameMenu && BiomeEventTable.For(Main.LocalPlayer) == Active;
		if (inside) shade = BiomeEventTable.Look(Active).Tint;
		depth = MathHelper.Clamp(depth + (inside ? 0.01f : -0.01f), 0f, 0.7f);
		if (depth <= 0f) return;
		tileColor = Color.Lerp(tileColor, tileColor.MultiplyRGB(shade), depth);
		backgroundColor = Color.Lerp(backgroundColor, backgroundColor.MultiplyRGB(shade), depth);
	}
}

public class BiomeEventNPC : GlobalNPC
{
	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (BiomeEventSystem.Active == BiomeEvent.None || BiomeEventTable.For(player) != BiomeEventSystem.Active
			|| !BiomeEventSystem.Exposed(player)) return;
		spawnRate = (int)(spawnRate * 0.65f);
		maxSpawns = (int)(maxSpawns * 1.4f);
	}
}
