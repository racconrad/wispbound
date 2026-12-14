using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Sky;

// The temple acolytes' feathers: they hang as a faint omen, then fly through walls.
// ai[0]: hold ticks, ai[1]: 0 sun or 1 moon, ai[2]: age.
public sealed class AcolyteOmenProj : ModProjectile
{
	private const int Damage = 14, RingSlots = 10, RingGap = 3;
	private const float RingRadius = 300f, RingSpeed = 4f, VolleySpeed = 7f, TopSpeed = 12f;

	private bool Ready => Projectile.ai[2] >= Projectile.ai[0];
	private bool Solar => Projectile.ai[1] == 0f;
	public override string Texture => "Terraria/Images/Projectile_14";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 160;
	}

	// A ring around the player that closes in, open on one side.
	public static void MoonRing(NPC caster, Vector2 center) {
		int gap = Main.rand.Next(RingSlots);
		for (int i = 0; i < RingSlots; i++) {
			if ((i - gap + RingSlots) % RingSlots < RingGap) continue;
			Vector2 out_ = (i * MathHelper.TwoPi / RingSlots).ToRotationVector2();
			Fire(caster, center + out_ * RingRadius, -out_ * RingSpeed, 50f, 1f);
		}
	}

	// A wide aimed fan that leaves one feather after another.
	public static void SunVolley(NPC caster, Vector2 target) {
		Vector2 aim = (target - caster.Center).SafeNormalize(Vector2.UnitY);
		for (int i = -2; i <= 2; i++)
			Fire(caster, caster.Center, aim.RotatedBy(i * 0.17f) * VolleySpeed, 30f + Math.Abs(i) * 8f, 0f);
	}

	private static void Fire(NPC caster, Vector2 from, Vector2 velocity, float hold, float palette) =>
		Projectile.NewProjectile(caster.GetSource_FromAI(), from, velocity,
			ModContent.ProjectileType<AcolyteOmenProj>(), Damage, 0f, Main.myPlayer, hold, palette);

	public override bool ShouldUpdatePosition() => Ready;
	public override bool CanHitPlayer(Player target) => Ready;

	public override void AI() {
		Projectile.ai[2]++;
		Projectile.rotation = Projectile.velocity.ToRotation();
		Color color = Solar ? IriyVfxColors.Sun : IriyVfxColors.Moon;
		Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.35f);
		if (!Ready) return;
		if (Projectile.velocity.Length() < TopSpeed) Projectile.velocity *= 1.015f;
		if (!Main.dedServ && (int)Projectile.ai[2] % 4 == 0)
			VfxArt.SpawnDust(Projectile.Center, -Projectile.velocity * 0.1f, DustID.TintableDustLighted, color, 0.9f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float alpha = Ready ? 1f : 0.2f + 0.5f * Projectile.ai[2] / Projectile.ai[0];
		ChoirVisuals.Sprite(Main.spriteBatch, Solar ? "AlkonostFeather" : "SirinComet",
			Projectile.Center - Main.screenPosition, Projectile.rotation, alpha);
		return false;
	}
}
