using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs.Boss;

namespace Wispbound.Content.Projectiles.Boss
{
	// The Lanternist's lantern. It owns no logic: the boss decides its pose (ElderWisp.Lantern.cs); this carries the
	// hitbox while it swings, flies or falls, and draws the chain and the lantern. ai[0] the boss.
	public class ElderLanternBody : ModProjectile
	{
		private const float Scale = 1f;

		public override string Texture => "Wispbound/Content/NPCs/Boss/ElderLantern";

		public override void SetDefaults() {
			Projectile.width = 44;
			Projectile.height = 64;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		private ElderWisp Wisp {
			get {
				NPC boss = Main.npc[(int)Projectile.ai[0]];
				return boss.active ? boss.ModNPC as ElderWisp : null;
			}
		}

		public override bool? CanDamage() => Wisp?.LanternDamaging == true ? null : false;

		public override void AI() {
			ElderWisp wisp = Wisp;
			if (wisp == null) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Projectile.Center = wisp.LanternPos;
			Sparks(wisp);
		}

		// Hell-sparks rise from the open top of the lantern; thicker, and flung behind it, while it is a weapon.
		private void Sparks(ElderWisp wisp) {
			if (Main.dedServ || wisp.LanternDark || !VfxArt.Visible(Projectile.Center, 120f)) return;
			Color fire = wisp.InSecondPhase ? BossColors.ElderViolet : BossColors.ElderTeal;
			bool hot = wisp.LanternDamaging;
			for (int i = 0; i < (hot ? 3 : 1); i++)
				new SparkParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-8f, 8f), -22f).RotatedBy(wisp.LanternRot),
					new Vector2(Main.rand.NextFloat(-1f, 1f), -Main.rand.NextFloat(1.5f, 3.5f)).RotatedBy(wisp.LanternRot) + Projectile.velocity * 0.3f,
					Main.rand.NextBool(3) ? Color.White : fire, Main.rand.NextFloat(0.6f, 1f), 28, 0.97f, -0.03f).Emit();
			if (Main.GameUpdateCount % 3 == 0)
				new GlowParticle(Projectile.Center + Main.rand.NextVector2Circular(10f, 14f), new Vector2(0f, -0.9f), fire, 0.5f, 24).Emit();
		}

		public override bool PreDraw(ref Color lightColor) {
			ElderWisp wisp = Wisp;
			if (wisp == null) return false;
			Vector2 at = Projectile.Center - Main.screenPosition;
			if (wisp.LanternChained)
				BossDraw.Line(wisp.Grip, Projectile.Center, new Color(70, 76, 90), 3f);
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			// Frame 0 is the dark glass, frame 1 the lit one: phase 2 and the dying lantern gutter between them.
			Rectangle frame = texture.Frame(1, 2, 0, wisp.LanternDark ? 0 : 1);
			float flicker = 1f + MathF.Sin(Main.GameUpdateCount * 0.2f) * 0.08f;
			if (!wisp.LanternDark) {
				Color fire = wisp.InSecondPhase ? BossColors.ElderViolet : BossColors.ElderTeal;
				float size = (wisp.LanternDamaging ? 1.35f : 1f) * flicker;
				VfxTextures.Bloom(Main.spriteBatch, at, fire, 70f * size, 0.35f);
				VfxTextures.Bloom(Main.spriteBatch, at + new Vector2(0f, 6f).RotatedBy(wisp.LanternRot), Color.White, 22f * size, 0.35f);
			}
			Main.EntitySpriteDraw(texture, at, frame, Color.White, wisp.LanternRot, frame.Size() * 0.5f, Scale, SpriteEffects.None);
			return false;
		}
	}
}
