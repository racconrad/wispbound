using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles
{
	public class BogLashWhip : ModProjectile, IMarkSource
	{
		public Mark Mark => Mark.Spore;

		public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

		public override void SetDefaults() {
			Projectile.DefaultToWhip();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1f;
		}

		public override void PostAI() {
			if (Main.dedServ) return;
			Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out _, out _);
			if (timeToFlyOut <= 0f) return;

			float progress = Projectile.ai[0] / timeToFlyOut;
			if (progress < 0.35f || progress > 0.72f) return;

			List<Vector2> points = Projectile.WhipPointsForCollision;
			if (points.Count == 0)
				Projectile.FillWhipControlPoints(Projectile, points);
			if (points.Count == 0) return;

			Vector2 tip = points[^1];
			if (!VfxArt.Visible(tip, 80f)) return;

			// Spore-themed slow-falling puffs at the whip tip during mid-swing, without an extra crack sound.
			Vector2 drift = new Vector2(Main.rand.NextFloat(-1.1f, 1.1f), Main.rand.NextFloat(0.35f, 1.25f));
			VfxArt.SpawnDust(tip + Main.rand.NextVector2Circular(4f, 4f), drift, DustID.JungleSpore,
				BossColors.Mire, Main.rand.NextFloat(0.9f, 1.2f), ambient: false);
			if (Main.rand.NextBool(2)) {
				VfxArt.SpawnDust(tip + Main.rand.NextVector2Circular(6f, 6f), drift * 0.6f, DustID.TintableDustLighted,
					BossColors.Mire, Main.rand.NextFloat(0.85f, 1.1f), ambient: true);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.ThornWhipNPCDebuff, 240);
			Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
			Projectile.damage = System.Math.Max(1, (int)(Projectile.damage * 0.7f));
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawSegments(Projectile);
			return false;
		}

		// Shared with the other whips, whose textures use the same 10x92 layout.
		internal static void DrawSegments(Projectile Projectile) {
			List<Vector2> points = Projectile.WhipPointsForCollision;
			points.Clear();
			Projectile.FillWhipControlPoints(Projectile, points);
			Texture2D line = TextureAssets.FishingLine.Value;
			Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
			SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
			for (int i = 0; i < points.Count - 1; i++) {
				Vector2 difference = points[i + 1] - points[i];
				float rotation = difference.ToRotation() - MathHelper.PiOver2;
				Color color = Lighting.GetColor(points[i].ToTileCoordinates());
				Main.EntitySpriteDraw(line, points[i] - Main.screenPosition, null, color, rotation,
					new Vector2(line.Width / 2f, 2), new Vector2(1, (difference.Length() + 2) / line.Height), SpriteEffects.None, 0);
				Rectangle frame = new Rectangle(0, 0, 10, 26);
				Vector2 origin = new Vector2(5, 8);
				if (i == points.Count - 2) {
					frame.Y = 74;
					frame.Height = 18;
				}
				else if (i > 0) {
					frame.Y = i > 10 ? 58 : i > 5 ? 42 : 26;
					frame.Height = 16;
				}
				Main.EntitySpriteDraw(texture, points[i] - Main.screenPosition, frame, color, rotation, origin, 1f, flip, 0);
			}
		}
	}
}
