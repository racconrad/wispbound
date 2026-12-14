using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Phase 2 lightning wire left along Raiju's fork path: crackles as a warning from Center to (ai[0], ai[1]), then flashes live.</summary>
public class SparkAftershock : ModProjectile
{
	private const int WarningTicks = 46;
	private const int FlashTicks = 12;

	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.WoodenArrowFriendly;

	private Vector2 End => new(Projectile.ai[0], Projectile.ai[1]);
	private bool Live => Projectile.localAI[0] >= WarningTicks;

	public override void SetStaticDefaults() => ProjectileID.Sets.DrawScreenCheckFluff[Type] = 900;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 4;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = WarningTicks + FlashTicks + 4;
		Projectile.aiStyle = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	public override bool CanHitPlayer(Player target) => Live;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		if (!Live) return false;
		float p = 0f;
		return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, End, 14f, ref p);
	}

	public override void AI() {
		int t = (int)++Projectile.localAI[0];
		if (t == WarningTicks)
			BossAudio.Play(BossAudio.RaijuDischarge with { Volume = 0.65f, Pitch = 0.2f }, (Projectile.Center + End) * 0.5f);
		if (t >= WarningTicks + FlashTicks)
			Projectile.Kill();
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Live) {
			float p = Math.Clamp(Projectile.localAI[0] / WarningTicks, 0f, 1f);
			Telegraph.Line(Projectile.Center, End, BossColors.Storm * (0.2f + 0.45f * p), 2.5f);
			return false;
		}
		float fade = 1f - (Projectile.localAI[0] - WarningTicks) / FlashTicks;
		Telegraph.Line(Projectile.Center, End, BossColors.Storm * (0.9f * fade), 10f);
		Telegraph.Line(Projectile.Center, End, Color.White * (0.85f * fade), 4f);
		return false;
	}
}
