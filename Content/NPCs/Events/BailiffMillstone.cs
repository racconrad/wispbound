using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Events;

/// <summary>Heavy millstone rolling across the mire floor: warns for 42 ticks, then accelerates along terrain.</summary>
public class BailiffMillstone : ModProjectile
{
	private const int WarningTicks = 42;

	public override string Texture => "Wispbound/Content/Items/Events/RollingMillstone";

	private float Dir => Projectile.ai[0] >= 0f ? 1f : -1f;
	private bool Rolling => Projectile.localAI[0] >= WarningTicks;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 38;
		Projectile.hostile = true;
		Projectile.tileCollide = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 210;
		Projectile.aiStyle = -1;
	}

	public override bool CanHitPlayer(Player target) => Rolling;

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (oldVelocity.X != Projectile.velocity.X && MathF.Abs(oldVelocity.X) > 2f) {
			if (Projectile.ai[1] > 0f && Projectile.localAI[1] == 0f) {
				Projectile.localAI[1] = 1f;
				Projectile.ai[0] = -Dir;
				Projectile.velocity.X = -oldVelocity.X * 0.85f;
				Projectile.velocity.Y = -4f;
				return false;
			}
			Projectile.Kill();
		}
		return false;
	}

	public override void AI() {
		int t = (int)++Projectile.localAI[0];
		if (!Rolling) {
			Projectile.velocity = Vector2.Zero;
			if (!Main.dedServ && t % 4 == 0)
				Dust.NewDustPerfect(Projectile.Bottom + new Vector2(Main.rand.NextFloat(-16f, 16f), -2f),
					DustID.Water, new Vector2(Dir * 1.8f, -1.5f)).noGravity = true;
			return;
		}
		if (t == WarningTicks)
			BossAudio.Play(BossAudio.ReedBailiffMillstone with { Pitch = -0.15f }, Projectile.Center);

		float maxSpeed = Projectile.ai[1] > 0f ? 8.2f : 6.6f;
		Projectile.velocity.X = MathHelper.Clamp(Projectile.velocity.X + Dir * 0.24f, -maxSpeed, maxSpeed);
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 10f);
		Collision.StepUp(ref Projectile.position, ref Projectile.velocity, Projectile.width, Projectile.height,
			ref Projectile.stepSpeed, ref Projectile.gfxOffY);
		Projectile.rotation += Projectile.velocity.X * 0.055f;

		if (!Main.dedServ && Main.rand.NextBool(3))
			Dust.NewDust(Projectile.BottomLeft, Projectile.width, 6, DustID.Water, -Dir * 1.5f, -1.4f);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (!Rolling) {
			float p = Math.Clamp(Projectile.localAI[0] / WarningTicks, 0f, 1f);
			Telegraph.Line(Projectile.Center, Projectile.Center + new Vector2(Dir * 240f, 0f),
				new Color(170, 215, 165) * (0.25f + 0.5f * p), 4f);
		}
		return true;
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ)
			return;
		BossAudio.Play(BossAudio.ReedBailiffMillstone with { Volume = 0.55f, Pitch = 0.2f }, Projectile.Center);
		GroundCrack.Open(Projectile.Bottom, new Color(170, 215, 165));
		for (int i = 0; i < 10; i++)
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, 0f, -2f);
	}
}
