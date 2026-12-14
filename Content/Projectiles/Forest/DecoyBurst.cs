using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Forest;

public class DecoyBurst : ModProjectile, IMarkSource
{
	private const float Radius = 52f;
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 104;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 12;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanCutTiles() => false;

	public override void AI() {
		if (Main.dedServ || Projectile.timeLeft != 12) return;
		SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f }, Projectile.Center);
		for (int i = 0; i < 16; i++) {
			Vector2 velocity = (MathHelper.TwoPi * i / 16f).ToRotationVector2() * Main.rand.NextFloat(2.5f, 4f);
			VfxArt.SpawnDust(Projectile.Center, velocity, DustID.TintableDustLighted, VfxPalette.For(this), 1f, ambient: false);
		}
	}

	public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft / 12f);

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
		return Vector2.DistanceSquared(closest, Projectile.Center) <= Radius * Radius
			&& Collision.CanHitLine(Projectile.Center, 1, 1, closest, 1, 1);
	}
}
