using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Cave;

// The two ruins are dangerous ground: the caves' own creatures come three times as often and in twice the number,
// except while a boss is being fought there.
public class RuinSpawns : GlobalNPC
{
	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
		if (Main.CurrentFrameFlags.AnyActiveBossNPC || !MarbleSanctum.Contains(player) && !AbyssArena.Contains(player)) return;
		spawnRate = System.Math.Max(1, spawnRate / 3);
		maxSpawns *= 2;
	}
}
