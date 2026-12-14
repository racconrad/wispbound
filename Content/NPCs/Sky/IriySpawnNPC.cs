using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Sky;

namespace Wispbound.Content.NPCs.Sky
{
	public class IriySpawnNPC : GlobalNPC
	{
		public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Water || spawnInfo.Invasion || IriyAltar.AreBossesActive())
				return;
			if (!IriySystem.IsNearTemple(spawnInfo.Player.Center, 45))
				return;

			// A short pause between guards and never more than three: frequent, not a siege.
			if (IriySystem.GuardCooldown > 0 || CountGuards() >= 3)
				return;
			pool[ModContent.NPCType<AlkonostAcolyte>()] = 0.35f;
			pool[ModContent.NPCType<SirinAcolyte>()] = 0.35f;

			if (ModContent.TryFind<ModNPC>("Wispbound", "CloudFae", out var cloudFae))
				pool[cloudFae.Type] = 0.05f;
		}

		public override void OnSpawn(NPC npc, Terraria.DataStructures.IEntitySource source) {
			if (npc.type == ModContent.NPCType<AlkonostAcolyte>() || npc.type == ModContent.NPCType<SirinAcolyte>())
				IriySystem.GuardCooldown = 60 * 20;
		}

		private static int CountGuards() {
			int count = 0;
			foreach (NPC npc in Main.ActiveNPCs)
				if (npc.type == ModContent.NPCType<AlkonostAcolyte>() || npc.type == ModContent.NPCType<SirinAcolyte>())
					count++;
			return count;
		}
	}
}
