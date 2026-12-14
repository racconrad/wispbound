using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A piece of the broken moon falling on the marked height (ai[0]); it breaks into shards that seek enemies.
public class MoonFallProj : ModProjectile
{
	private const int Burst = 4, Blast = 200, Shards = 5;
	private static readonly Color Pale = new(205, 210, 235), Shade = new(125, 130, 175), Rose = new(255, 90, 160);

	private bool Bursting => Projectile.timeLeft <= Burst;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 90;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.7f);
		if (Projectile.timeLeft == Burst) Shatter();
		if (Bursting) return;
		Projectile.rotation += 0.12f;
		if (Projectile.Center.Y >= Projectile.ai[0] - 80f) Projectile.tileCollide = true;
		if (Projectile.Center.Y >= Projectile.ai[0]) Land();
		for (int i = 0; i < 2; i++)
			new SparkParticle(Projectile.Center + Main.rand.NextVector2Circular(20f, 20f), -Projectile.velocity * 0.12f,
				i == 0 ? Rose : Pale, 1.1f, 24, 0.92f).Emit();
	}

	private void Land() {
		if (Projectile.timeLeft > Burst + 1) Projectile.timeLeft = Burst + 1;
	}

	private void Shatter() {
		Projectile.velocity = Vector2.Zero;
		Projectile.tileCollide = false;
		Projectile.Resize(Blast, Blast);
		if (Projectile.owner == Main.myPlayer)
			for (int i = 0; i < Shards; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
					(i * MathHelper.TwoPi / Shards - MathHelper.PiOver2).ToRotationVector2() * 9f, ModContent.ProjectileType<MoonShardProj>(),
					Projectile.damage * 35 / 100, 1f, Projectile.owner);
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item89 with { Volume = 0.6f }, Projectile.Center);
		MoonPixels.Burst(Projectile.Center, Rose, Blast / 2f);
		MoonPixels.Burst(Projectile.Center, Pale, Blast / 3f);
		VfxShake.Cue(Projectile.Center);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Land();

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.velocity = Vector2.Zero;
		Land();
		return false;
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		var batch = Main.spriteBatch;
		Vector2 at = Projectile.Center, back = -Projectile.velocity.SafeNormalize(Vector2.UnitY);
		for (int i = 4; i >= 1; i--)
			MoonPixels.Disc(batch, at + back * i * 16f, 22f - i * 4f, i > 2 ? Shade : Rose, true);
		MoonPixels.Disc(batch, at, 24f, Shade);
		MoonPixels.Disc(batch, at - new Vector2(3f, 3f), 20f, Pale);
		MoonPixels.Disc(batch, at + (Projectile.rotation + 2f).ToRotationVector2() * 10f, 5f, Shade);
		for (int i = 0; i < 3; i++) {
			float angle = Projectile.rotation + i * MathHelper.TwoPi / 3f;
			Vector2 bend = at + (angle + 0.5f).ToRotationVector2() * 12f;
			MoonPixels.Line(batch, at, bend, Rose);
			MoonPixels.Line(batch, bend, at + angle.ToRotationVector2() * 23f, Rose);
		}
		return false;
	}
}
