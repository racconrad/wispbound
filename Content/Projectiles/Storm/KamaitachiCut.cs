using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Storm;

public class KamaitachiCut : ModProjectile, IMarkSource
{
	private const int Delay = 24;
	private const int ActiveTicks = 12;
	public Mark Mark => Mark.Static;
	private bool Cutting => Projectile.timeLeft <= ActiveTicks;

	public override void SetDefaults() {
		Projectile.width = 48;
		Projectile.height = 72;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Delay + ActiveTicks;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool? CanDamage() => Cutting ? null : false;
	public override bool? CanCutTiles() => false;

	public override void AI() {
		Projectile.rotation = -0.5f * Projectile.ai[0];
		if (Main.dedServ)
			return;

		if (!Cutting) {
			if (Main.rand.NextBool(3))
				Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(20f, 30f), DustID.Cloud, new Vector2(0f, -1f)).noGravity = true;
			return;
		}

		if (Projectile.timeLeft == ActiveTicks) {
			SoundEngine.PlaySound(SoundID.Item71, Projectile.Center);
			for (int i = 0; i < 10; i++)
				VfxArt.SpawnDust(Projectile.Center + Main.rand.NextVector2Circular(14f, 30f), Main.rand.NextVector2Circular(3f, 3f), DustID.TintableDustLighted, BossColors.Storm, 1f);
		}
		Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.6f);
	}

	public override Color? GetAlpha(Color lightColor) => Cutting ? Color.White * (Projectile.timeLeft / (float)ActiveTicks) : Color.Transparent;
}
