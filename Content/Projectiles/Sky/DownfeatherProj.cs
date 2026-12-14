using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Sky
{
	// Drifting feather left behind by the DownfeatherCloak dash.
	public class DownfeatherProj : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Haunt;
		public override string Texture => "Wispbound/Content/Projectiles/Sky/AcolyteChimeFeatherProj";

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
		}

		// The feather is thrown back a little, then stops and hangs in the air where it was shed, turning slowly and
		// shining, until it fades.
		public override void AI() {
			Projectile.ai[0]++;
			Projectile.velocity *= 0.86f;
			Projectile.position.Y += MathF.Sin(Projectile.ai[0] * 0.08f + Projectile.ai[1]) * 0.25f;
			Projectile.rotation = MathF.Sin(Projectile.ai[0] * 0.05f + Projectile.ai[1]) * 0.5f;
			Lighting.AddLight(Projectile.Center, 0.25f, 0.4f, 0.5f);
			if (!Main.dedServ && Main.rand.NextBool(6))
				new Common.Vfx.Kit.GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), new Vector2(0f, -0.3f), new Color(195, 240, 255), 0.35f, 20).Emit();
		}

		public override Color? GetAlpha(Color lightColor) => new Color(210, 245, 255) * MathHelper.Clamp(Projectile.timeLeft / 15f, 0f, 1f);
	}
}
