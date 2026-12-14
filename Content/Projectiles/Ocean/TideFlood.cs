using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Content.NPCs.Ocean;

namespace Wispbound.Content.Projectiles.Ocean;

public partial class TideFlood : ModProjectile, IMarkSource
{
	public Mark Mark => Mark.Static;

	public override void SetDefaults() {
		Projectile.width = 28;
		Projectile.height = 24;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 4;
		Projectile.timeLeft = 75;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 14;
	}

	public override void AI() {
		Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.32f, -8f, 11f);
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		if (!Main.dedServ) Spray();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		// Flows horizontally across floors like a surging floodwave instead of vanishing on first touch.
		if (Projectile.velocity.Y != oldVelocity.Y) {
			// Only a real fall splashes, not the gravity of sliding along the floor.
			if (oldVelocity.Y > 2f) Splash(Projectile.Bottom, 10, 3.5f);
			Projectile.velocity.Y = 0f;
			Projectile.velocity.X *= 0.94f;
			return false;
		}
		return true;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		target.GetGlobalNPC<OceanStatusNPC>().SinkTicks = 180;
		Splash(target.Center, 8, 3f);
		if (!target.boss)
			target.velocity.Y += 4.5f;
	}
}
