using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Underworld;

namespace Wispbound.Content.Projectiles.Underworld;

public class TriMawFlame : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;
	public bool InOverlapRange => Projectile.localAI[0] <= 10f;

	public override void SetDefaults() {
		Projectile.width = 20;
		Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.penetrate = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = 26;
		Projectile.light = 0.45f;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Projectile.velocity *= 0.98f;
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
		if (InOverlapRange)
			modifiers.SourceDamage *= target.GetGlobalNPC<UnderworldHits>().OverlapMultiplier(Projectile);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (InOverlapRange) target.GetGlobalNPC<UnderworldHits>().RegisterStream(Projectile);
		target.AddBuff(BuffID.OnFire, 120);
	}
}
