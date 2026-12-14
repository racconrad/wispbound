using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Hollow;

public class ReliquaryBurst : ModProjectile, IMarkSource
{
	private const int Radius = 90;
	public Mark Mark => Mark.Void;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = Radius * 2;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 6;
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.idStaticNPCHitCooldown = 10;
	}

	public override bool? CanCutTiles() => false;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
		Collision.CheckAABBvAABBCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center - new Vector2(Radius), new Vector2(Radius * 2));

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.DisableCrit();

	public override void AI() {
		if (Projectile.localAI[0]++ > 0f || Main.dedServ)
			return;

		SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
		for (int i = 0; i < 36; i++) {
			Vector2 ring = (i * MathHelper.TwoPi / 36f).ToRotationVector2();
			VfxArt.SpawnDust(Projectile.Center + ring * Radius * 0.5f, ring * 6f, DustID.TintableDustLighted, VfxPalette.For(this), 1.6f, ambient: false);
		}
	}

	public override bool PreDraw(ref Color lightColor) => false;
}
