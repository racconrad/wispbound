using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;

namespace Wispbound.Content.Projectiles.Hollow;

public class CasketSentry : ModProjectile, IMarkSource
{
	public const float Range = 560f;
	private const int LayerCount = 3;
	private const int ResealTicks = 900;
	private ref float Layers => ref Projectile.ai[0];
	private ref float Reseal => ref Projectile.ai[1];
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() {
		Main.projFrames[Type] = LayerCount + 1;
		ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		ProjectileID.Sets.TurretFeature[Type] = true;
	}

	public override void SetDefaults() {
		Projectile.width = 30;
		Projectile.height = 36;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.friendly = Projectile.sentry = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Projectile.SentryLifeTime;
	}

	public override bool? CanDamage() => false;
	public override bool OnTileCollide(Vector2 oldVelocity) => false;

	/// <summary>Owner side: an enemy died in range. Opens the next layer and releases a shade, stronger each layer.</summary>
	public void Open() {
		if (Layers >= LayerCount)
			return;

		Layers++;
		Reseal = ResealTicks;
		Projectile.netUpdate = true;
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - new Vector2(0f, 18f), new Vector2(0f, -5f),
			ModContent.ProjectileType<CasketShade>(), System.Math.Max(1, (int)(Projectile.damage * (1f + 0.25f * (Layers - 1f)))), Projectile.knockBack,
			Projectile.owner, Layers);
		SoundEngine.PlaySound(SoundID.Item103, Projectile.Center);
	}

	public override void AI() {
		Projectile.velocity.Y = System.Math.Min(8f, Projectile.velocity.Y + 0.35f);
		Projectile.frame = (int)Layers;
		// A fully opened casket closes again once its last shade has expired.
		if (Layers >= LayerCount && Reseal > 0f && --Reseal == 0f && Main.myPlayer == Projectile.owner) {
			Layers = 0f;
			Projectile.netUpdate = true;
		}
		if (!Main.dedServ && Layers > 0f)
			Lighting.AddLight(Projectile.Center, 0.1f * Layers, 0.06f * Layers, 0.28f * Layers);
	}
}
