using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class ShardBurst : ModProjectile, IMarkSource
	{
		public virtual Mark Mark => Mark.Shard;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.aiStyle = -1;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.light = 0.3f;
		}

		public override void AI() {
			if (!Projectile.hostile && Projectile.ai[0] == 1f)
				Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			// Player shots get their motes from the weapon look.
			if (Projectile.hostile && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3))
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.1f, DustID.TintableDustLighted, new Color(255, 176, 232), 1f);
		}
	}

	public class ShardBurstHostile : ShardBurst
	{
		public override string Texture => "Wispbound/Content/Projectiles/ShardBurst";
		public override Mark Mark => Mark.None;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
		}
	}
}
