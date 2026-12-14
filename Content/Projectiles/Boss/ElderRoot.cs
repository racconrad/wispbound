using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	public class ElderRoot : ModProjectile
	{
		private const int Warning = 36;
		private const int Life = Warning + 30;

		private int Age => Life - Projectile.timeLeft;

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 96;
			Projectile.hostile = true;
			Projectile.aiStyle = -1;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Life;
			CooldownSlot = ImmunityCooldownID.Bosses;
		}

		public override bool? CanDamage() => Age >= Warning ? null : false;

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			if (Age < Warning) {
				Dust dust = Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-12f, 12f), -2f),
					DustID.GrassBlades, -Vector2.UnitY * 2f);
				dust.noGravity = true;
			}
			else if (Age == Warning) {
				BossAudio.Play(BossAudio.ElderWispCreak with { Volume = 0.55f, Pitch = -0.1f }, Projectile.Bottom);
				GroundCrack.Open(Projectile.Bottom, new Color(140, 220, 110));
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			float grow = Age < Warning ? 0.12f : MathHelper.Clamp(0.12f + (Age - Warning) / 5f, 0f, 1f);
			// It rises out of the floor: only the part already above ground is drawn.
			Rectangle risen = new(0, 0, texture.Width, (int)(texture.Height * grow));
			Main.EntitySpriteDraw(texture, Projectile.Bottom - Main.screenPosition, risen, Color.White, 0f,
				new Vector2(texture.Width * 0.5f, risen.Height), 1f, SpriteEffects.None);
			return false;
		}
	}
}
