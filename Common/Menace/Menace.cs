using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;

namespace Wispbound.Common.Menace;

// When the hostile world is allowed to act: Expert and Master, never during a boss, never inside a town.
internal static class Menace
{
	public static bool On => Main.expertMode && ModContent.GetInstance<WispboundWorldConfig>().HostileWorld
		&& !Main.CurrentFrameFlags.AnyActiveBossNPC;

	public static bool At(Player player) => On && player.active && !player.dead && !player.GetModPlayer<AgitationPlayer>().Sheltered;

	public static bool Near(NPC npc) => At(Main.player[Player.FindClosest(npc.position, npc.width, npc.height)]);

	// A common enemy: not a boss, a townsperson, a critter, a worm or something out of a statue.
	public static bool Ordinary(NPC npc) => !npc.friendly && !npc.townNPC && !npc.boss && npc.damage > 0 && npc.lifeMax > 5
		&& !npc.immortal && !npc.SpawnedFromStatue && !npc.CountsAsACritter && npc.aiStyle != NPCAIStyleID.Worm;
}
