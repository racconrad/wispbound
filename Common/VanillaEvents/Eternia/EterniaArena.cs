using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The army's ground: shown from the stand before the event, walled (EterniaBarriers) while the crystal stands.
public class EterniaArena : ModSystem
{
	// How far behind the portals the walls stand (20 tiles), and how far the arena reaches above and below them.
	private const int Behind = 320, Margin = 800, ShowTicks = 60 * 10;

	// The widest ground seen this event, so portals fading between waves cannot shrink the walls onto a player.
	internal static Rectangle Area;
	private static Rectangle preview;
	private static Color previewColor;
	private static int showing;

	public override void Load() => On_Player.TileInteractionsUse += ShowFromStand;

	public override void Unload() => On_Player.TileInteractionsUse -= ShowFromStand;

	public override void ClearWorld() {
		Area = default;
		showing = 0;
	}

	public override void PostUpdateEverything() {
		if (!DD2Event.Ongoing) Area = default;
		else Grow();
		if (Main.dedServ) return;
		if (Area.IsEmpty && showing > 0) {
			showing--;
			Wall(preview.Left, preview, previewColor);
			Wall(preview.Right, preview, previewColor);
			Floor(preview.Top, preview, previewColor);
			Floor(preview.Bottom, preview, previewColor);
		}
	}

	// Measured from the portals themselves: vanilla's own box reaches 50 tiles past them, too far for the walls.
	private static void Grow() {
		int crystal = NPC.FindFirstNPC(NPCID.DD2EterniaCrystal);
		if (crystal < 0) return;
		Rectangle found = Main.npc[crystal].Hitbox;
		bool left = false, right = false;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.type != NPCID.DD2LanePortal) continue;
			found = Rectangle.Union(found, npc.Hitbox);
			if (npc.Center.X < Main.npc[crystal].Center.X) left = true;
			else right = true;
		}
		// Until both portals are up there is no arena to close.
		if (!left || !right) return;
		found.Inflate(Behind, Margin);
		Area = Area.IsEmpty ? found : Rectangle.Union(Area, found);
	}

	private static void Wall(int x, Rectangle area, Color color) {
		int top = Math.Max(area.Top, (int)Main.screenPosition.Y), bottom = Math.Min(area.Bottom, (int)Main.screenPosition.Y + Main.screenHeight);
		if (bottom <= top) return;
		for (int i = 0; i < 4; i++)
			new SparkParticle(new Vector2(x, Main.rand.Next(top, bottom)), new Vector2(0f, -1.2f), color, 1f, 30, 0.98f).Emit();
	}

	private static void Floor(int y, Rectangle area, Color color) {
		int left = Math.Max(area.Left, (int)Main.screenPosition.X), right = Math.Min(area.Right, (int)Main.screenPosition.X + Main.screenWidth);
		if (right <= left) return;
		for (int i = 0; i < 4; i++)
			new SparkParticle(new Vector2(Main.rand.Next(left, right), y), Vector2.Zero, color, 0.9f, 30, 1f).Emit();
	}

	// With the crystal in hand vanilla summons; with anything else the stand only shows its reach.
	private static void ShowFromStand(On_Player.orig_TileInteractionsUse orig, Player self, int x, int y) {
		Tile tile = Framing.GetTileSafely(x, y);
		if (DD2Event.Ongoing || !tile.HasTile || tile.TileType != TileID.ElderCrystalStand || self.HeldItem.type == ItemID.DD2ElderCrystal
			|| !self.releaseUseTile || !self.tileInteractAttempted) {
			orig(self, x, y);
			return;
		}
		int floor = y + 3 - tile.TileFrameY / 18;
		Point center = new Vector2(x * 16 + 8, floor * 16 + 8).ToPoint();
		StrayMethods.CheckArenaScore(center.ToVector2(), out Point left, out Point right, 5, 10);
		preview = Rectangle.Union(new Rectangle(left.X * 16, left.Y * 16, 16, 16), new Rectangle(right.X * 16, right.Y * 16, 16, 16));
		preview = Rectangle.Union(preview, new Rectangle(center.X, center.Y, 1, 1));
		preview.Inflate(Behind, Margin);
		bool cramped = DD2Event.WouldFailSpawningHere(x, floor);
		previewColor = cramped ? new Color(255, 90, 90) : new Color(120, 220, 140);
		showing = ShowTicks;
		Main.NewText(EventHud.Text(cramped ? "Cramped" : "Reach", preview.Width / 16), previewColor);
	}
}
