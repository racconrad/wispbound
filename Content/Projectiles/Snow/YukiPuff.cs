using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Snow;

public class YukiPuff : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.coldDamage = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 18;
		// Shared across puffs: the cone lands one hit, and one stack, per enemy every 10 ticks.
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = 10;
	}

	public override void AI() {
		Projectile.velocity *= 0.97f;
		Projectile.rotation += 0.12f;
		Projectile.Opacity = System.Math.Min(1f, Projectile.timeLeft / 15f);
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
		FrostStacks.ModifyHit(target, Projectile.owner, ref modifiers);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => FrostStacks.Hit(target, Projectile.owner);
}
