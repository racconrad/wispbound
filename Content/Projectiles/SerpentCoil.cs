using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles
{
	// Flies straight on a base heading while its velocity is offset by a sine wave, so it snakes forward.
	public class SerpentCoil : ModProjectile
	{
		private const float WaveAmplitude = 4.2f;
		private const float WaveFrequency = 0.32f;
		private const int BodySegments = 6;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = BodySegments * 3;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 90;
			Projectile.ignoreWater = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void OnSpawn(IEntitySource source) {
			Projectile.ai[0] = Projectile.velocity.ToRotation();
			Projectile.ai[2] = Projectile.velocity.Length();
		}

		public override void AI() {
			if (Projectile.ai[2] <= 0f) {
				Projectile.ai[2] = Projectile.velocity.Length();
			}
			Projectile.ai[1]++;
			Vector2 heading = Projectile.ai[0].ToRotationVector2();
			float wave = (float)Math.Cos(Projectile.ai[1] * WaveFrequency) * WaveAmplitude;
			Projectile.velocity = heading * Projectile.ai[2] + heading.RotatedBy(MathHelper.PiOver2) * wave;

			Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection == -1 ? MathHelper.Pi : 0f);

			if (!Main.dedServ) {
				Lighting.AddLight(Projectile.Center, 0.1f, 0.4f, 0.3f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 240);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D body = ModContent.Request<Texture2D>(Texture + "Body").Value;
			Vector2 origin = body.Size() / 2f;
			for (int i = BodySegments; i >= 1; i--) {
				Vector2 pos = Projectile.oldPos[i * 3 - 1];
				if (pos == Vector2.Zero) {
					continue;
				}
				float fade = 1f - i / (BodySegments + 1f);
				Vector2 drawPos = pos + Projectile.Size / 2f - Main.screenPosition;
				Main.EntitySpriteDraw(body, drawPos, null, Color.White * fade, 0f, origin, 1f, SpriteEffects.None, 0);
			}
			return true;
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
