using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles.Menace;

namespace Wispbound.Common.Menace;

/// <summary>Caves drop rocks, storms strike and the Underworld spits fire near the player.</summary>
public class HazardSystem : ModSystem
{
	// One chance in this many each second; Master is a third more often.
	private const int RockEvery = 45, BoltEvery = 12, GeyserEvery = 15;

	public override void PostUpdateWorld() {
		if (Main.netMode == NetmodeID.MultiplayerClient || Main.GameUpdateCount % 60 != 0 || !Menace.On) return;
		foreach (Player player in Main.ActivePlayers) {
			if (!Menace.At(player)) continue;
			Point cell = player.Center.ToTileCoordinates();
			if (player.ZoneUnderworldHeight) Geyser(player, cell);
			else if (cell.Y > Main.worldSurface + 20) Rockfall(player, cell);
			else if (Main.raining && player.ZoneOverworldHeight) Lightning(player, cell);
		}
	}

	private static bool Roll(int every) => Main.rand.NextBool(Main.masterMode ? every * 3 / 4 : every);

	private static bool Solid(int x, int y) => WorldGen.InWorld(x, y, 10) && WorldGen.SolidTile(x, y);

	private static void Rockfall(Player player, Point cell) {
		if (!Roll(RockEvery)) return;
		int x = cell.X + Main.rand.Next(-5, 6);
		// The first ceiling above, with room for the rock to fall.
		for (int y = cell.Y - 3; y > cell.Y - 26; y--) {
			if (!Solid(x, y)) continue;
			if (y < cell.Y - 5) Spawn(player, new Vector2(x * 16f + 8f, (y + 1) * 16f + 10f), Hazard.Rock, 8);
			return;
		}
	}

	// Strikes the first ground seen from the sky, so a roof really does protect.
	private static void Lightning(Player player, Point cell) {
		if (Roll(BoltEvery)) Ground(player, cell.X + Main.rand.Next(-20, 21), cell.Y - 40, Hazard.Lightning, 12);
	}

	private static void Geyser(Player player, Point cell) {
		if (Roll(GeyserEvery)) Ground(player, cell.X + Main.rand.Next(-18, 19), cell.Y - 4, Hazard.Geyser, 10);
	}

	// From the first ceiling above, or out of the open sky.
	internal static void Fall(Player player, Point cell, Hazard kind, int damage) {
		int x = cell.X + Main.rand.Next(-8, 9), y = cell.Y - 3;
		while (y > cell.Y - 28 && WorldGen.InWorld(x, y, 10) && !Solid(x, y)) y--;
		if (y < cell.Y - 5) Spawn(player, new Vector2(x * 16f + 8f, (y + 1) * 16f + 10f), kind, damage);
	}

	internal static void Ground(Player player, int x, int from, Hazard kind, int damage) {
		if (Solid(x, from)) return;
		for (int y = from + 1; y < from + 70; y++)
			if (Solid(x, y)) {
				Spawn(player, new Vector2(x * 16f + 8f, y * 16f - 10f), kind, damage);
				return;
			}
	}

	private static void Spawn(Player player, Vector2 at, Hazard kind, int damage) {
		// Hostile projectiles are already doubled and scaled by the difficulty.
		int hit = Main.hardMode ? damage * 2 : damage;
		Projectile.NewProjectile(player.GetSource_FromThis("WispboundHazard"), at, Vector2.Zero,
			ModContent.ProjectileType<HazardProj>(), hit, 2f, Main.myPlayer, (float)kind);
	}
}
