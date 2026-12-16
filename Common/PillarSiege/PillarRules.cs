using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Wispbound.Common.PillarSiege;

internal static class PillarRules
{
	// 150 tiles: inside the pillar's own 250, so fighting it from the rim of the zone is not enough.
	public const float Reach = 150f * 16f;
	public const float Damage = 1.15f;
	public const float Spawns = 1.1f;

	// Every creature of the four armies, whether or not its death wears the shield down.
	public static bool IsSoldier(int type) =>
		type is >= NPCID.StardustWormHead and <= NPCID.VortexSoldier and not NPCID.LunarTowerVortex
			or NPCID.SolarFlare or NPCID.SolarSpearman or NPCID.SolarGoop;

	public static bool Contested(Vector2 pillar) {
		foreach (Player player in Main.ActivePlayers)
			if (!player.dead && !player.ghost && player.Center.DistanceSQ(pillar) <= Reach * Reach) return true;
		return false;
	}
}
