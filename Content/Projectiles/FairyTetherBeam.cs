using Wispbound.Common.Vfx.Rays;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.NPCs;

namespace Wispbound.Content.Projectiles
{
	public class FairyTetherBeam : ModProjectile
	{
		public const int WarmupTicks = 40;
		public const float MaxSpan = 380f;

		public override string Texture => "Wispbound/Content/Projectiles/SpiritBolt";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.hostile = true;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 260;
			Projectile.aiStyle = -1;
		}

		public override bool? CanDamage() => Projectile.ai[2] >= WarmupTicks ? null : false;

		public override void AI() {
			if (!TryGetPair(out NPC a, out NPC b)) {
				Projectile.Kill();
				return;
			}
			float dist = Vector2.Distance(a.Center, b.Center);
			if (dist > MaxSpan || !Collision.CanHitLine(a.Center, 1, 1, b.Center, 1, 1)) {
				Projectile.Kill();
				return;
			}
			Projectile.Center = (a.Center + b.Center) * 0.5f;
			Projectile.ai[2]++;

			if (Projectile.ai[2] == 1f && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.25f, Volume = 0.6f }, Projectile.Center);
			if (Projectile.ai[2] == WarmupTicks && !Main.dedServ)
				SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.1f, Volume = 0.7f }, Projectile.Center);

			if (!Main.dedServ && Main.rand.NextBool(Projectile.ai[2] < WarmupTicks ? 4 : 2)) {
				Vector2 pt = Vector2.Lerp(a.Center, b.Center, Main.rand.NextFloat());
				VfxArt.SpawnDust(pt, Main.rand.NextVector2Circular(0.7f, 0.7f), DustID.TintableDustLighted,
					new Color(185, 225, 255), Projectile.ai[2] < WarmupTicks ? 0.75f : 1.05f);
			}
			if (Projectile.ai[2] >= WarmupTicks)
				Lighting.AddLight(Projectile.Center, 0.45f, 0.55f, 0.75f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (Projectile.ai[2] < WarmupTicks || !TryGetPair(out NPC a, out NPC b))
				return false;
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				a.Center, b.Center, 10f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (!TryGetPair(out NPC a, out NPC b))
				return false;
			bool live = Projectile.ai[2] >= WarmupTicks;
			float ratio = MathHelper.Clamp(Projectile.ai[2] / WarmupTicks, 0f, 1f);
			if (!live) {
				float pulse = 0.25f + 0.35f * ratio;
				EnemyBeamDraw.Line(Main.spriteBatch, a.Center, b.Center, new Color(180, 220, 255, 0) * pulse, 2f);
				return false;
			}
			EnemyBeamDraw.Ray(Main.spriteBatch, a.Center, b.Center,
				new Color(145, 195, 255), 10f, RayStyle.Frost);
			VfxArt.Flare(Main.spriteBatch, a.Center - Main.screenPosition, new Color(190, 230, 255), 0f, new Vector2(10f), 0.4f);
			VfxArt.Flare(Main.spriteBatch, b.Center - Main.screenPosition, new Color(190, 230, 255), 0f, new Vector2(10f), 0.4f);
			return false;
		}

		private bool TryGetPair(out NPC a, out NPC b) {
			a = b = null;
			int ia = (int)Projectile.ai[0];
			int ib = (int)Projectile.ai[1];
			if (ia < 0 || ia >= Main.maxNPCs || ib < 0 || ib >= Main.maxNPCs)
				return false;
			a = Main.npc[ia];
			b = Main.npc[ib];
			int fairyType = ModContent.NPCType<SpiritFairy>();
			return a.active && b.active && a.type == fairyType && b.type == fairyType
				&& a.ModNPC is SpiritFairy fa && b.ModNPC is SpiritFairy fb
				&& !fa.IsStunned && !fb.IsStunned;
		}
	}
}
