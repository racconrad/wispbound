using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Veil
{
	public class ProcessionSpear : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 36;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation();

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) =>
			modifiers.SourceDamage *= 1f + 0.08f * Projectile.ai[0];

		public override Color? GetAlpha(Color lightColor) => Color.White * 0.85f;
	}
}
