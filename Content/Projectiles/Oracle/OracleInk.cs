using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Oracle;

// A drop of the Oracle's ink. It hangs where it was written for ai[0] ticks (its lane shown when ai[1] is 1), then
// flies along its velocity, trailing a thick black wake, and bursts into a splash. ai[1] 3 or 4: cursed ink tinted by
// the Corruption or the Crimson.
public sealed class OracleInk : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_14";
	private float Age => Projectile.localAI[0];
	private float Wait => Projectile.ai[0];
	private bool Waiting => Age < Wait;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 400;
	}

	public override bool CanHitPlayer(Player target) => !Waiting;

	public override void AI() {
		Projectile.localAI[0]++;
		if (Waiting) Projectile.position -= Projectile.velocity;
		else if ((int)Age == (int)Wait && !Main.dedServ) SoundEngine.PlaySound(SoundID.Item21 with { Pitch = -0.5f, Volume = 0.35f, MaxInstances = 3 }, Projectile.Center);
		Projectile.tileCollide = !Waiting && Age > Wait + 20;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.1f, 0.15f, 0.35f);
		if (!Waiting && !Main.dedServ) {
			new SmokeParticle(Projectile.Center - Projectile.velocity * 0.5f, -Projectile.velocity * 0.08f, Tint == Color.White ? OracleColors.Ink : Dark, 0.55f, 1.2f, 30, 0.9f, 0.01f).Emit();
			if (Main.rand.NextBool(3)) new SmokeParticle(Projectile.Center, Main.rand.NextVector2Circular(0.5f, 0.5f) + Vector2.UnitY * 0.6f, OracleColors.Ink, 0.25f, 0.1f, 36, 0.98f, 0.08f).Emit();
		}
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) {
			SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = -0.6f, Volume = 0.3f, MaxInstances = 4 }, Projectile.Center);
			VfxSheet.Oracle.PlayRow(FxRow.Impact, Projectile.Center, 24);
		}
	}

	private Color Tint => Projectile.ai[1] switch { 3f => new Color(200, 140, 255), 4f => new Color(255, 120, 120), _ => Color.White };
	private Color Dark => Projectile.ai[1] == 4f ? new Color(60, 10, 18) : new Color(36, 14, 56);

	public override bool PreDraw(ref Color lightColor) {
		if (Waiting && Projectile.ai[1] == 1f)
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition,
				Projectile.Center + Vector2.Normalize(Projectile.velocity) * 560f - Main.screenPosition, OracleColors.Glow, Age / Wait, WarnStyle.Lane);
		float alpha = Waiting ? 0.35f + 0.65f * Age / System.Math.Max(1f, Wait) : 1f;
		VfxSheet.Oracle.Draw(Main.spriteBatch, (int)FxRow.Projectile * 6 + (int)Age / 5 % 6,
			Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.UnitY) * VfxSheet.Oracle.CellWidth * 0.14f, Tint * alpha, Projectile.rotation);
		return false;
	}
}
