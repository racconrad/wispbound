using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Systems.Events;
using Wispbound.Content.Items.Moon;

namespace Wispbound.Common.Moon;

// The World Mirror's journey. The server picks the landing spot: only it has every tile of the world.
public class WorldTravelPlayer : ModPlayer
{
	private const int Cooldown = 60 * 30, Soft = 60 * 5, Search = 40, Edge = 42;

	private uint next, softUntil;
	private bool choosing;

	internal int Wait => (int)Math.Max(0L, (long)next - Main.GameUpdateCount);

	internal void OpenMap() {
		choosing = true;
		Main.mapFullscreen = true;
		Main.resetMapFull = true;
	}

	internal void DrawMap(ref string mouseText) {
		if (!choosing) return;
		mouseText = Language.GetTextValue("Mods.Wispbound.Moon.ClickMap");
		if (!Main.mouseRight || !Main.mouseRightRelease) return;
		Vector2 target = ((Main.MouseScreen - new Vector2(Main.screenWidth, Main.screenHeight) / 2f) / Main.mapFullscreenScale
			+ Main.mapFullscreenPos) * 16f;
		choosing = Main.mapFullscreen = false;
		Ask(target);
	}

	private void Ask(Vector2 target) {
		softUntil = Main.GameUpdateCount + Soft;
		if (Main.netMode != NetmodeID.MultiplayerClient) {
			Travel(target);
			return;
		}
		next = Main.GameUpdateCount + Cooldown;
		ModPacket packet = Mod.GetPacket();
		packet.Write((byte)ResonancePacket.WorldTravel);
		packet.WriteVector2(target);
		packet.Send();
	}

	internal static void Read(BinaryReader reader, int whoAmI) =>
		Main.player[whoAmI].GetModPlayer<WorldTravelPlayer>().Travel(reader.ReadVector2());

	private void Travel(Vector2 target) {
		bool server = Main.netMode == NetmodeID.Server;
		if (!Player.HasItem(ModContent.ItemType<WorldMirror>()) || EventWorld.AnyBoss() || server && Wait > 0
			|| !float.IsFinite(target.X) || !float.IsFinite(target.Y) || !Landing(target, out Vector2 spot)) return;
		next = Main.GameUpdateCount + Cooldown;
		if (server) RemoteClient.CheckSection(Player.whoAmI, spot);
		Player.Teleport(spot, TeleportationStyleID.RodOfDiscord);
		if (server) NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: Player.whoAmI, number3: spot.X,
			number4: spot.Y, number5: TeleportationStyleID.RodOfDiscord);
	}

	// The nearest open space to the point asked for, ring by ring.
	private bool Landing(Vector2 target, out Vector2 spot) {
		Vector2 low = new(Edge * 16f), high = new((Main.maxTilesX - Edge) * 16f, (Main.maxTilesY - Edge) * 16f);
		for (int ring = 0; ring <= Search; ring++)
			for (int x = -ring; x <= ring; x++)
				for (int y = -ring; y <= ring; y++) {
					if (Math.Max(Math.Abs(x), Math.Abs(y)) != ring) continue;
					spot = Vector2.Clamp(target + new Vector2(x, y) * 16f - Player.Size / 2f, low, high);
					if (!Collision.SolidCollision(spot, Player.width, Player.height)
						&& !Collision.LavaCollision(spot, Player.width, Player.height)) return true;
				}
		spot = default;
		return false;
	}

	public override void PostUpdate() {
		if (Player.whoAmI == Main.myPlayer && !Main.mapFullscreen) choosing = false;
	}

	// A few seconds without fall damage, since the chosen point may be high in the air.
	public override void PostUpdateEquips() {
		if (Main.GameUpdateCount < softUntil) Player.noFallDmg = true;
	}
}

public class WorldTravelMap : ModSystem
{
	public override void PostDrawFullscreenMap(ref string mouseText) =>
		Main.LocalPlayer.GetModPlayer<WorldTravelPlayer>().DrawMap(ref mouseText);
}
