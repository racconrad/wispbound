using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Bosses;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Starts the entrance of the vanilla bosses and the Threshold Guardian (the other mod bosses start it from NpcVfx).
	// Only a boss seen at full life counts as arriving, so split Eater heads and late joiners stay quiet.
	public sealed class BossIntroNPC : GlobalNPC
	{
		private bool seen;

		public override bool InstancePerEntity => true;

		public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
			lateInstantiation && (entity.ModNPC == null && BossIntroTable.Has(entity) || entity.ModNPC is ThresholdGuardian);

		public override void PostAI(NPC npc) {
			if (seen) return;
			seen = true;
			if (npc.life >= npc.lifeMax * 0.99f)
				BossIntroSystem.Start(npc, new Color(190, 160, 255));
		}
	}
}
