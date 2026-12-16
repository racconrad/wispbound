using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.VanillaBoss
{
	// ai[0]: style, ai[1]: ticks it hangs in place showing where it will fly,
	// ai[2]: owner NPC index + 1 when it rides the owner while waiting and re-aims at the player on launch (0 = fixed).
	public partial class BossDart : ModProjectile
	{
		public static class Style
		{
			public const int Gel = 0, Blood = 1, Eye = 2, Bone = 3, Skull = 4, Ruby = 5;
		}

		private DartStyle Look => BossStyles.Darts[(int)Projectile.ai[0]];
		private bool Waiting => Projectile.localAI[0] <= Projectile.ai[1];
		internal bool Pending => Waiting;
		private NPC Owner => Projectile.ai[2] > 0f && Main.npc[(int)Projectile.ai[2] - 1].active ? Main.npc[(int)Projectile.ai[2] - 1] : null;
		private Vector2 offset;
		private float spread;
		// Shots charged on the boss wear a brighter glow; the eye's tears keep a tighter one.
		private bool IsTear => (int)Projectile.ai[0] == Style.Blood;
		private bool Charged => Projectile.ai[2] > 0f && !IsTear;
		private float Glow => IsTear ? 0.55f : 1f;

		public override string Texture => "Terraria/Images/Extra_98";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
		}

		public override bool ShouldUpdatePosition() => !Waiting;

		public override bool? CanDamage() => Waiting ? false : null;

		public override void AI() {
			Projectile.localAI[0]++;
			if (Owner is { } owner) {
				if (Projectile.localAI[0] == 1f) {
					offset = Projectile.Center - owner.Top;
					// a fan keeps its shape: each dart remembers its angle off the player at spawn
					Vector2 toPlayer = Main.player[Player.FindClosest(Projectile.Center, 1, 1)].Center - Projectile.Center;
					spread = MathHelper.WrapAngle(Projectile.velocity.ToRotation() - toPlayer.ToRotation());
					if (System.Math.Abs(spread) > 0.8f) spread = 0f;
				}
				if (Waiting) Projectile.Center = owner.Top + offset;
			}
			if (IsRuby) RubyDust();
			if (Waiting) return;
			if ((int)Projectile.localAI[0] == (int)Projectile.ai[1] + 1)
			{
				if (Projectile.ai[2] > 0f) {
					// it was charging on a moving boss: aim from where it really is, at where the player really is
					Player target = Main.player[Player.FindClosest(Projectile.Center, 1, 1)];
					Projectile.velocity = Projectile.DirectionTo(target.Center).RotatedBy(spread) * Projectile.velocity.Length();
					Projectile.netUpdate = true;
				}
				SoundEngine.PlaySound(Look.Sound, Projectile.Center);
				if (!Main.dedServ) new SpriteParticle(Projectile.Center, Vector2.Zero, VanillaVfx.Ring, Look.Tint, 0.1f, 0.35f, 12).Emit();
			}
			Projectile.velocity.Y += Look.Gravity;
			Fx();
		}

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		private bool IsGel => (int)Projectile.ai[0] == Style.Gel;
		private bool IsRuby => (int)Projectile.ai[0] == Style.Ruby;
		private bool IsBlood => (int)Projectile.ai[0] is Style.Blood or Style.Eye or BossStyles.BloodDrop;

		// The crown's shot in vanilla gem dust: while it charges, rubies are drawn into it; in flight it sheds a red trail.
		private void RubyDust() {
			if (Main.dedServ) return;
			if (Waiting) {
				Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(24f, 46f);
				Dust gather = Dust.NewDustPerfect(from, DustID.GemRuby, (Projectile.Center - from) / 9f, 0, default, 1.1f);
				gather.noGravity = true;
				return;
			}
			Dust trail = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(4f, 4f), DustID.GemRuby,
				-Projectile.velocity * 0.2f, 0, default, 1.2f);
			trail.noGravity = true;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.08f, 0.12f);
		}

		// Dust of the right matter: gel drips off the slime, blood off the eye, sparks off anything quick.
		private void Fx() {
			if (Main.dedServ || !VfxArt.Visible(Projectile.Center, 120f)) return;
			Color tint = Look.Tint;
			float speed = Projectile.velocity.Length();
			Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitY);
			if (IsGel && Main.rand.NextBool(3)) {
				Dust gel = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), DustID.t_Slime,
					back * Main.rand.NextFloat(0.5f, 2f), 100, new Color(60, 120, 255, 100), Main.rand.NextFloat(1.2f, 1.9f));
				gel.noGravity = true;
			}
			else if (IsBlood) {
				Dust blood = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(6f, 6f), DustID.Blood,
					back * Main.rand.NextFloat(0.5f, 2.5f), 0, default, Main.rand.NextFloat(1.3f, 2f));
				blood.noGravity = Main.rand.NextBool();
				if (speed > 5f && Main.GameUpdateCount % 3 == 0)
					new RibbonParticle(Projectile.Center, back * 1.5f, tint, 8f, 22, Main.rand.NextFloat(-0.06f, 0.06f)).Emit();
			}
			if (speed > 6f && !IsGel && !IsRuby) {
				new SparkParticle(Projectile.Center + Main.rand.NextVector2Circular(5f, 5f), back * Main.rand.NextFloat(2f, 5f), tint, 0.8f, 18, 0.94f).Emit();
				if (speed > 8f && Main.GameUpdateCount % 2 == 0)
					new RibbonParticle(Projectile.Center, back * 1.5f, tint, 7f, 20, Main.rand.NextFloat(-0.05f, 0.05f)).Emit();
			}
			Lighting.AddLight(Projectile.Center, tint.ToVector3() * 0.4f);
		}

		public override void OnKill(int timeLeft) {
			if (Main.dedServ || Waiting) return;
			if (Painted) {
				VfxSheet.Oracle.PlayRow(FxRow.Impact, Projectile.Center, 24);
				return;
			}
			Color tint = Look.Tint;
			if (IsRuby)
				for (int i = 0; i < 14; i++) Dust.NewDustPerfect(Projectile.Center, DustID.GemRuby, Main.rand.NextVector2Circular(4f, 4f), 0, default, 1.3f).noGravity = true;
			else if (!IsGel) new RingParticle(Projectile.Center, tint, 4f, 36f, 14).Emit();
			for (int i = 0; i < (IsGel ? 5 : 10); i++) {
				Vector2 spray = Main.rand.NextVector2Circular(4f, 4f);
				if (IsGel) {
					Dust gel = Dust.NewDustPerfect(Projectile.Center, DustID.t_Slime, spray + new Vector2(0f, -1.5f), 100, new Color(60, 120, 255, 100), Main.rand.NextFloat(1.4f, 2.2f));
					gel.noGravity = false;
				}
				else if (IsBlood) Dust.NewDustPerfect(Projectile.Center, DustID.Blood, spray, 0, default, Main.rand.NextFloat(1.2f, 1.9f)).noGravity = true;
				else if (!IsRuby) new SparkParticle(Projectile.Center, spray * 1.5f, tint, 0.9f, 20, 0.94f).Emit();
			}
		}
	}
}
