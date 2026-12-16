using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Menace;
using Wispbound.Content.Projectiles.Menace;

namespace Wispbound.Common.BiomeEvents;

// What the event drops or raises around each player inside it, always with the usual warning first.
internal static class BiomeEventHazards
{
	public static void Strike(BiomeEvent kind) {
		EventLook look = BiomeEventTable.Look(kind);
		if (look.Hazard is not { } hazard) return;
		foreach (Player player in Main.ActivePlayers) {
			if (!BiomeEventSystem.Exposed(player) || BiomeEventTable.For(player) != kind) continue;
			if (!Main.rand.NextBool(Main.masterMode ? System.Math.Max(1, look.Every * 3 / 4) : look.Every)) continue;
			Point cell = player.Center.ToTileCoordinates();
			if (HazardProj.Falls(hazard)) HazardSystem.Fall(player, cell, hazard, look.Damage);
			else HazardSystem.Ground(player, cell.X + Main.rand.Next(-18, 19), cell.Y - (hazard == Hazard.Lightning ? 40 : 6), hazard, look.Damage);
		}
	}
}
