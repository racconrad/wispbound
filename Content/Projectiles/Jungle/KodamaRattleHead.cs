using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Jungle;

namespace Wispbound.Content.Projectiles.Jungle;

public class KodamaRattleHead : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Spore;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 2;
		Projectile.timeLeft = 110;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.ai[0]++;
		Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.45f) * 0.35f;
		// Gentle homing toward nearest enemy so clicking heads feel alive.
		NPC target = FindTarget(240f);
		if (target != null) {
			Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 9.5f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
		}
		if (!Main.dedServ && Projectile.ai[0] % 16 == 0)
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.8f, Volume = 0.3f }, Projectile.Center);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.GetGlobalNPC<JungleStatusNPC>().RattleMarkTicks = 300;
		if (!Main.dedServ)
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.5f, Volume = 0.55f }, target.Center);
	}

	private NPC FindTarget(float range) {
		NPC best = null;
		float bestSq = range * range;
		for (int i = 0; i < Main.maxNPCs; i++) {
			NPC n = Main.npc[i];
			if (!n.CanBeChasedBy(this))
				continue;
			float d = Projectile.DistanceSQ(n.Center);
			if (d < bestSq && Collision.CanHitLine(Projectile.Center, 1, 1, n.Center, 1, 1)) {
				bestSq = d;
				best = n;
			}
		}
		return best;
	}
}
