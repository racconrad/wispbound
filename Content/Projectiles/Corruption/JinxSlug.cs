using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Corruption;

namespace Wispbound.Content.Projectiles.Corruption;

public class JinxSlug : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 10;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 1;
		Projectile.timeLeft = 180;
		Projectile.extraUpdates = 1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		// Ranged Misfortune twist: missed shots ricochet once off terrain toward the nearest foe (+20% dmg).
		if (Projectile.ai[0] > 0f)
			return true;
		Projectile.ai[0] = 1f;
		Projectile.damage = (int)(Projectile.damage * 1.2f);
		NPC target = FindRicochetTarget(280f);
		if (target != null) {
			Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * oldVelocity.Length();
		}
		else {
			if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
			if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -oldVelocity.Y;
		}
		if (Main.myPlayer == Projectile.owner)
			Projectile.netUpdate = true;
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
		target.GetGlobalNPC<MisfortuneNPC>().MisfortuneTicks = 300;

	private NPC FindRicochetTarget(float range) {
		NPC best = null;
		float bestScore = float.MaxValue;
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC n = Main.npc[i];
			if (!n.CanBeChasedBy(this))
				continue;
			float d = Projectile.DistanceSQ(n.Center);
			if (d >= range * range)
				continue;
			// Prioritize already-Misfortunate foes.
			float score = n.GetGlobalNPC<MisfortuneNPC>().MisfortuneTicks > 0 ? d * 0.25f : d;
			if (score < bestScore) {
				bestScore = score;
				best = n;
			}
		}
		return best;
	}
}
