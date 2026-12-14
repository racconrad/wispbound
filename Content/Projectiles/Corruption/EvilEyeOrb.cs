using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Corruption;

namespace Wispbound.Content.Projectiles.Corruption;

public partial class EvilEyeOrb : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 140;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 25;
	}

	public override void AI() {
		Gaze();
		if (Projectile.ai[0] > 0f) {
			int stuckIdx = (int)Projectile.ai[0] - 1;
			if (stuckIdx < 0 || stuckIdx >= Main.maxNPCs || !Main.npc[stuckIdx].active) {
				Projectile.Kill();
				return;
			}
			// Magic Misfortune twist: lingers above struck foe, pulsing hex bolts at nearby enemies.
			Projectile.Center = Main.npc[stuckIdx].Top + new Vector2(0f, -20f);
			Projectile.velocity = Vector2.Zero;
			if (++Projectile.ai[1] >= 32f) {
				Projectile.ai[1] = 0f;
				if (Main.myPlayer == Projectile.owner) {
					NPC n = FindTarget(Main.npc[stuckIdx], 240f);
					Vector2 vel = n != null
						? (n.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 11f
						: Vector2.UnitY * 9f;
					Projectile bolt = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, vel,
						ModContent.ProjectileType<LikhoHexBolt>(), System.Math.Max(6, Projectile.damage / 2), 1f, Projectile.owner);
					bolt.DamageType = DamageClass.Magic;
				}
			}
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.GetGlobalNPC<MisfortuneNPC>().MisfortuneTicks = 300;
		if (Projectile.ai[0] == 0f) {
			Projectile.ai[0] = target.whoAmI + 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
			if (Main.myPlayer == Projectile.owner)
				Projectile.netUpdate = true;
		}
	}

	private static NPC FindTarget(NPC exclude, float range) {
		NPC best = null;
		float bestSq = range * range;
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC n = Main.npc[i];
			if (!n.CanBeChasedBy() || n.whoAmI == exclude.whoAmI)
				continue;
			float d = n.DistanceSQ(exclude.Center);
			if (d < bestSq) {
				bestSq = d;
				best = n;
			}
		}
		return best;
	}
}
