using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Veil
{
	public class VeilBossAncestry : GlobalNPC
	{
		private bool protectedAncestor;
		public override bool InstancePerEntity => true;

		public override void OnSpawn(NPC npc, IEntitySource source) {
			if (source is EntitySource_Parent { Entity: NPC parent })
				protectedAncestor = IsBossOrPart(parent);
			else if (source is EntitySource_Parent { Entity: Projectile projectile })
				protectedAncestor = !VeilProjectileAncestry.IsOrdinaryEnemyShot(projectile);
		}

		internal static bool IsOrdinaryEnemySource(IEntitySource source) => source switch {
			EntitySource_Parent { Entity: NPC npc } => !npc.friendly && !IsBossOrPart(npc),
			EntitySource_Parent { Entity: Projectile parent } => VeilProjectileAncestry.IsOrdinaryEnemyShot(parent),
			_ => false
		};

		private static bool IsBossOrPart(NPC npc) {
			// Linked segments and boss pieces are not always flagged as bosses themselves.
			return npc.boss || npc.realLife >= 0 || NPCID.Sets.ShouldBeCountedAsBoss[npc.type]
				|| NPCID.Sets.BossHeadTextures[npc.type] >= 0
				|| npc.type is NPCID.ServantofCthulhu or NPCID.Creeper
					or NPCID.EaterofWorldsBody or NPCID.EaterofWorldsTail
					or NPCID.SkeletronHand or NPCID.PrimeCannon or NPCID.PrimeSaw or NPCID.PrimeVice or NPCID.PrimeLaser
					or NPCID.WallofFleshEye or NPCID.TheHungry or NPCID.TheHungryII or NPCID.LeechHead
					or NPCID.Probe or NPCID.PlanterasHook or NPCID.PlanterasTentacle
					or NPCID.GolemHead or NPCID.GolemHeadFree or NPCID.GolemFistLeft or NPCID.GolemFistRight
					or NPCID.QueenSlimeMinionBlue or NPCID.QueenSlimeMinionPink or NPCID.QueenSlimeMinionPurple
					or NPCID.Sharkron or NPCID.Sharkron2 or NPCID.DetonatingBubble
					or NPCID.CultistBossClone or NPCID.CultistDragonHead or NPCID.AncientCultistSquidhead
					or NPCID.MoonLordHand or NPCID.MoonLordHead or NPCID.MoonLordFreeEye or NPCID.MoonLordLeechBlob
				|| (npc.TryGetGlobalNPC<VeilBossAncestry>(out var state) && state.protectedAncestor);
		}
	}
}
