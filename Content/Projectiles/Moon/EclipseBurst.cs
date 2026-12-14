using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// Picture only: the damage is dealt where the eclipse is triggered.
public class EclipseBurst : ModProjectile
{
	private const int Life = 45;
	private static readonly Color Silver = new(190, 210, 255), Violet = new(180, 95, 255);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 2;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.timeLeft = Life;
	}

	public override void AI() {
		if (Projectile.localAI[0]++ > 0f || Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
		SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.5f }, Projectile.Center);
		CombatText.NewText(Projectile.Hitbox, Silver, Language.GetTextValue("Mods.Wispbound.Moon.Eclipse"), true);
		new RingParticle(Projectile.Center, Silver, 10f, 320f, 32).Emit();
		new RingParticle(Projectile.Center, Violet, 4f, 220f, 40).Emit();
		for (int i = 0; i < 90; i++)
			new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(16f, 16f), i % 2 == 0 ? Silver : Violet, 1.3f, 40, 0.92f).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		float left = Projectile.timeLeft / (float)Life;
		Vector2 at = Projectile.Center - Main.screenPosition;
		VfxTextures.Bloom(Main.spriteBatch, at, Violet, 120f + 200f * (1f - left), 0.8f * left);
		VfxTextures.Bloom(Main.spriteBatch, at, Color.White, 70f * left, left);
		return false;
	}
}
