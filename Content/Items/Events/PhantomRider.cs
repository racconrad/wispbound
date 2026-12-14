using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Items.Events;

/// <summary>Gallops level from behind the caster, striking each enemy once.</summary>
public class PhantomRider : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = 56;
		Projectile.height = 44;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 75;
		Projectile.alpha = 70;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.aiStyle = -1;
	}

	public override void AI() {
		// The sprite faces left, as vanilla NPC art does.
		Projectile.spriteDirection = Projectile.velocity.X > 0f ? -1 : 1;
		Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.5f);
		if (!Main.dedServ && Main.rand.NextBool(2))
			VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Vector2.Zero, DustID.TintableDustLighted, VfxPalette.For(this), 1f);
	}
}
