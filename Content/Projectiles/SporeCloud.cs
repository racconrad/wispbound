using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles
{
	public class SporeCloud : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.aiStyle = -1;
			Projectile.alpha = 100;
		}

		public override void AI() {
			Projectile.velocity *= 0.94f;
			Projectile.rotation += 0.015f;
			Projectile.alpha = 100 + (90 - Projectile.timeLeft) * 155 / 90;
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) => target.AddBuff(BuffID.Poisoned, 180);
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}

	public class FriendlySporeCloud : SporeCloud, IMarkSource
	{
		public override string Texture => "Wispbound/Content/Projectiles/SporeCloud";
		public Mark Mark => Mark.Spore;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = false;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}
	}
}
