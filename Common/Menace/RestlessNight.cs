using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Wispbound.Common.Menace;

/// <summary>Some nights the sky turns murky: more enemies, faster, and they try the doors.</summary>
public class RestlessNight : ModSystem
{
	private const int ExpertOdds = 7, MasterOdds = 5;
	private static readonly Color Murk = new(175, 110, 110);

	internal static bool Active;
	private static bool wasDay = true;
	private static float depth;

	public override void ClearWorld() => (Active, wasDay, depth) = (false, true, 0f);

	public override void PostUpdateWorld() {
		if (Main.dayTime == wasDay) return;
		wasDay = Main.dayTime;
		bool now = !Main.dayTime && Menace.On && !Main.bloodMoon && !Main.pumpkinMoon && !Main.snowMoon
			&& Main.rand.NextBool(Main.masterMode ? MasterOdds : ExpertOdds);
		if (now == Active) return;
		Active = now;
		if (now) ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Mods.Wispbound.Menace.Restless"), new Color(220, 120, 120));
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.WorldData);
	}

	public override void NetSend(BinaryWriter writer) => writer.Write(Active);

	public override void NetReceive(BinaryReader reader) => Active = reader.ReadBoolean();

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor) {
		depth = MathHelper.Clamp(depth + (Active ? 0.01f : -0.01f), 0f, 1f);
		if (depth <= 0f) return;
		tileColor = Color.Lerp(tileColor, tileColor.MultiplyRGB(Murk), depth);
		backgroundColor = Color.Lerp(backgroundColor, backgroundColor.MultiplyRGB(Murk), depth);
	}
}

public class RestlessNPC : GlobalNPC
{
	private const float Hurry = 0.25f;

	private static bool Roused(NPC npc) => RestlessNight.Active && Menace.Ordinary(npc) && npc.aiStyle == NPCAIStyleID.Fighter
		&& npc.position.Y < Main.worldSurface * 16.0 && Menace.Near(npc);

	public override void PostAI(NPC npc) {
		if (!Roused(npc)) return;
		npc.position += Collision.TileCollision(npc.position, new Vector2(npc.velocity.X * Hurry, 0f), npc.width, npc.height);
		if (Main.netMode != NetmodeID.MultiplayerClient && Main.GameUpdateCount % 90 == 0 && Main.rand.NextBool(3)) TryDoor(npc);
	}

	private static void TryDoor(NPC npc) {
		int x = (int)((npc.Center.X + npc.direction * (npc.width / 2 + 10)) / 16f), y = (int)(npc.Center.Y / 16f);
		if (!WorldGen.InWorld(x, y, 10) || !Main.tile[x, y].HasTile || Main.tile[x, y].TileType != TileID.ClosedDoor) return;
		if (WorldGen.OpenDoor(x, y, npc.direction))
			NetMessage.SendData(MessageID.ToggleDoorState, -1, -1, null, 0, x, y, npc.direction);
	}

	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (!RestlessNight.Active || !player.ZoneOverworldHeight || !Menace.At(player)) return;
		spawnRate = (int)(spawnRate * 0.7f);
		maxSpawns = (int)(maxSpawns * 1.4f);
	}
}
