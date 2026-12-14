using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class StaticBolt : ModProjectile, IMarkSource
	{
		public virtual Mark Mark => Mark.Static;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.hostile = false;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.aiStyle = -1;
			Projectile.light = 0.35f;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4;
			if (Projectile.hostile && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3))
				VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.1f, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
		}
	}

	public class StaticBoltSummon : StaticBolt
	{
		public override string Texture => "Wispbound/Content/Projectiles/StaticBolt";

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.DamageType = DamageClass.Summon;
		}
	}

	public class StaticBoltHostile : StaticBolt
	{
		public override string Texture => "Wispbound/Content/Projectiles/StaticBolt";
		public override Mark Mark => Mark.None;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.friendly = false;
			Projectile.hostile = true;
			Projectile.DamageType = DamageClass.Generic;
		}
	}
}
