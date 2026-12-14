using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Boss
{
	// A ghost the hidden Lanternist lets out of the lantern: it rises, then drifts after the player slowly and
	// fades away. ai[0] = 1 in phase 2 (a little faster and longer-lived).
	public class ElderGhost : ModProjectile
	{
		private const int Rise = 30;

		// The sheet stacks four wobble frames; drawing it whole was what piled four ghosts on top of each other.
		public override void SetStaticDefaults() => Main.projFrames[Type] = 4;

		private float Life => Projectile.ai[0] == 1f ? 300f : 240f;

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 30;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
		}

		public override bool? CanDamage() => Projectile.localAI[0] > Rise ? null : false;

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] > Life) {
				Projectile.Kill();
				return;
			}
			if (Projectile.localAI[0] <= Rise) {
				Projectile.velocity *= 0.95f;
			}
			else {
				Player target = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
				float speed = Projectile.ai[0] == 1f ? 3.4f : 2.8f;
				Vector2 wave = new Vector2(0f, MathF.Sin(Projectile.localAI[0] * 0.12f + Projectile.whoAmI) * 0.5f);
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * speed + wave, 0.03f);
			}
			NPCs.Boss.ElderFx.Glow(Projectile.Center, Projectile.ai[0] == 1f, 0.7f);
			if (!Main.dedServ) NPCs.Boss.ElderFx.Burn(Projectile.Center + new Vector2(0f, 10f), Vector2.Zero, Projectile.ai[0] == 1f, 1.3f, 1, 8f, 0.5f);
			if (!Main.dedServ && Main.rand.NextBool(4))
				new GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), new Vector2(0f, 0.8f), BossColors.ElderTeal, 0.4f, 24).Emit();
		}

		public override void OnKill(int timeLeft) {
			if (Main.dedServ) return;
			new RingParticle(Projectile.Center, BossColors.ElderTeal, 4f, 44f, 14).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			float age = Projectile.localAI[0];
			float alpha = Math.Min(age / Rise, 1f) * Math.Min((Life - age) / 40f, 1f);
			SpriteEffects flip = Projectile.velocity.X < 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Rectangle frame = texture.Frame(1, Main.projFrames[Type], 0, (int)(age / 7f + Projectile.whoAmI) % 4);
			Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, Color.White * alpha,
				Projectile.velocity.X * 0.04f, frame.Size() * 0.5f, 1f, flip);
			return false;
		}
	}
}
