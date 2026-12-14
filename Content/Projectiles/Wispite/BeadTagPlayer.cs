using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Wispite
{
	// Every fourth minion hit on the whipped enemy knocks a bead loose.
	public class BeadTagPlayer : ModPlayer
	{
		private const int TagTime = 240, HitsPerBead = 4;
		private int target = -1, time, hits;

		internal void Tag(int npc) {
			if (npc != target) hits = 0;
			(target, time) = (npc, TagTime);
		}

		public override void PostUpdate() {
			if (time > 0) time--;
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC npc, NPC.HitInfo hit, int damageDone) {
			if (time <= 0 || npc.whoAmI != target || !(proj.minion || Terraria.ID.ProjectileID.Sets.MinionShot[proj.type])) return;
			if (++hits < HitsPerBead) return;
			hits = 0;
			Projectile.NewProjectile(Player.GetSource_OnHit(npc), npc.Center, new Vector2(Main.rand.NextFloat(-4f, 4f), -6f),
				ModContent.ProjectileType<WhipBead>(), System.Math.Max(1, damageDone), 1f, Player.whoAmI);
		}
	}
}
