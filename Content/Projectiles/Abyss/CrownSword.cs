using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Abyss;

// The boss's own sword, falling through the enemy the bolts marked.
public class CrownSword : ModProjectile, IMarkSource
{
	private const int Life = 24;
	private static readonly Color Light = new(24, 224, 248);

	public Mark Mark => Mark.Void;
	public override string Texture => "Wispbound/Content/NPCs/Abyss/Sovereign/SovereignSword";

	public override void SetDefaults() {
		Projectile.width = 32;
		Projectile.height = 120;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		if (Main.dedServ)
			return;
		if (Projectile.timeLeft == Life - 1)
			SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
		Lighting.AddLight(Projectile.Center, 0.1f, 0.6f, 0.7f);
		FlakeParticle.Spawn(Flake.Grain, Projectile.Center + new Vector2(Main.rand.NextFloat(-14f, 14f), -50f),
			new Vector2(0f, -1f), Light, 18, 0f);
	}

	// Full bright, fading over the last ticks of the fall.
	public override Color? GetAlpha(Color lightColor) => Color.White * MathHelper.Clamp(Projectile.timeLeft / 8f, 0f, 1f);
}
