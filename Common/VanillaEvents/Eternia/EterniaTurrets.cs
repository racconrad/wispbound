using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.VanillaEvents.Eternia;

// The crystal's upgrades reach the sentries and what they fire, never their owner.
public class EterniaTurrets : GlobalProjectile
{
	public override bool AppliesToEntity(Projectile projectile, bool lateInstantiation) =>
		lateInstantiation && (projectile.sentry || ProjectileID.Sets.SentryShot[projectile.type]);

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
		float bonus = EterniaPower.Damage * EterniaLevel.DamagePercent / 100f;
		if (EterniaPower.Fury > 0) bonus += EterniaLevel.FuryBonus;
		modifiers.FinalDamage *= 1f + bonus;
		modifiers.ArmorPenetration += EterniaLevel.Pierce * EterniaPower.Pierce;
	}

	// Sentries burn visibly while the fury lasts.
	public override void PostAI(Projectile projectile) {
		if (Main.dedServ || EterniaPower.Fury <= 0 || !projectile.sentry || Main.GameUpdateCount % 3 != 0) return;
		new SparkParticle(projectile.Bottom + new Vector2(Main.rand.NextFloat(-0.5f, 0.5f) * projectile.width, -4f),
			new Vector2(0f, -Main.rand.NextFloat(1f, 2.5f)), new Color(255, 130, 50), 1f, 26, 0.96f).Emit();
	}

	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
		if (EterniaPower.Flame > 0) target.AddBuff(BuffID.OnFire3, EterniaLevel.FlameTicks * EterniaPower.Flame);
		if (EterniaPower.Ichor > 0) target.AddBuff(BuffID.Ichor, EterniaLevel.IchorTicks * EterniaPower.Ichor);
	}
}
