using Terraria;

namespace Wispbound.Common.GlobalNPCs.VanillaBosses
{
	// Old One's Army bosses march on the crystal, so their extra attacks look for a defender on their own.
	public abstract class ArmyBossPatterns : BossPatternNPC
	{
		private const float Sight = 1800f;

		// The same boss returns in a later tier under another id.
		protected virtual int LaterType => BossType;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
			entity.type == BossType || entity.type == LaterType;

		protected override Player Pick(NPC npc) {
			int near = Player.FindClosest(npc.position, npc.width, npc.height);
			Player player = Main.player[near];
			return player.active && !player.dead && npc.Distance(player.Center) < Sight ? player : null;
		}
	}
}
