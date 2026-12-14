using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Oracle;

// A page torn from the Oracle. ai[0]: ticks before it strikes. ai[1] 0: it circles player ai[2] and then darts at them,
// its lane shown for the last half second; ai[1] 1: it flutters in place, then travels along its velocity (a wall of pages).
public sealed class OraclePage : ModProjectile
{
	private const int Lane = 30;
	public override string Texture => "Terraria/Images/Projectile_14";
	private float Age => Projectile.localAI[0];
	private float Wait => Projectile.ai[0];
	private bool Orbit => Projectile.ai[1] == 0f;
	private Player Prey => Main.player[(int)Projectile.ai[2]];

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 2;
	}

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 26;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 420;
	}

	public override bool CanHitPlayer(Player target) => Age >= Wait;

	public override void AI() {
		Projectile.localAI[0]++;
		if (Orbit) {
			if (Age == 1f) {
				Vector2 off = Projectile.Center - Prey.Center;
				Projectile.localAI[1] = off.ToRotation();
				Projectile.velocity = Vector2.Zero;
			}
			if (Age < Wait) {
				Projectile.localAI[1] += 0.02f;
				Projectile.Center = Vector2.Lerp(Projectile.Center, Prey.Center + Projectile.localAI[1].ToRotationVector2() * 280f, 0.12f);
				Projectile.rotation = System.MathF.Sin(Age * 0.15f) * 0.3f;
			}
			else if ((int)Age == (int)Wait) {
				Projectile.velocity = Projectile.DirectionTo(Prey.Center) * 14f;
				Strike();
			}
		}
		else if (Age < Wait) {
			Projectile.position -= Projectile.velocity;
			Projectile.rotation = System.MathF.Sin(Age * 0.2f) * 0.25f;
		}
		else if ((int)Age == (int)Wait) Strike();
		if (Age >= Wait) Projectile.rotation += 0.12f * System.Math.Sign(Projectile.velocity.X + 0.01f);
		if (Age > Wait && !Main.dedServ && Main.rand.NextBool(4))
			new SmokeParticle(Projectile.Center, -Projectile.velocity * 0.05f, OracleColors.Paper * 0.6f, 0.25f, 0.1f, 16, 0.9f, 0f).Emit();
	}

	private void Strike() {
		if (!Main.dedServ) SoundEngine.PlaySound(SoundID.Item32 with { Pitch = 0.4f, Volume = 0.5f, MaxInstances = 4 }, Projectile.Center);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) VfxSheet.Oracle.PlayRow(FxRow.Impact, Projectile.Center, 20);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Age < Wait && (Orbit ? Age > Wait - Lane : Age > 4)) {
			Vector2 to = Orbit ? Prey.Center : Projectile.Center + Vector2.Normalize(Projectile.velocity) * 700f;
			float progress = Orbit ? (Age - (Wait - Lane)) / Lane : Age / Wait;
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, to - Main.screenPosition, OracleColors.Paper, progress, WarnStyle.Lane);
		}
		int frame = (int)FxRow.Cast * 6 + (int)Age / 6 % 6;
		// Once it flies, faded copies of the page peel off behind it along its path.
		if (Age >= Wait)
			for (int k = Projectile.oldPos.Length - 1; k >= 1; k--) {
				if (Projectile.oldPos[k] == Vector2.Zero) continue;
				float fade = (1f - k / (float)Projectile.oldPos.Length) * 0.5f;
				VfxSheet.Oracle.Draw(Main.spriteBatch, (frame + k) % 6 + (int)FxRow.Cast * 6, Projectile.oldPos[k] + Projectile.Size * 0.5f,
					OracleColors.Paper * fade, Projectile.oldRot[k]);
			}
		VfxSheet.Oracle.Draw(Main.spriteBatch, frame, Projectile.Center, Color.White, Projectile.rotation);
		return false;
	}
}
