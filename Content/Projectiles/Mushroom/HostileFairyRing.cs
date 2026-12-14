using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Mushroom;

/// <summary>RingStrider's temporal fairy ring: telegraphs for 0.8 s, then slows and pulses inside the rim.</summary>
public class HostileFairyRing : ModProjectile
{
	private const float Radius = 84f;
	private const int TelegraphTicks = 48;
	private ref float Age => ref Projectile.ai[0];

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 240;
	}

	public override bool? CanDamage() => false;

	public override void AI() {
		Age++;
		bool active = Age >= TelegraphTicks;
		Projectile.rotation += active ? 0.04f : 0.015f;
		Lighting.AddLight(Projectile.Center, 0.2f, 0.45f, 0.85f);

		if (Main.netMode != NetmodeID.Server)
			DrawRingDust(active);

		if (!active)
			return;

		bool pulse = (Age - TelegraphTicks) % 45 == 0;
		foreach (Player p in Main.ActivePlayers) {
			if (p.dead || Vector2.Distance(p.Center, Projectile.Center) > Radius)
				continue;
			p.AddBuff(BuffID.Slow, 20);
			if (pulse && !Main.dedServ && p.whoAmI == Main.myPlayer) {
				int dir = p.Center.X >= Projectile.Center.X ? 1 : -1;
				int mult = Main.masterMode ? 6 : Main.expertMode ? 4 : 2;
				p.Hurt(PlayerDeathReason.ByProjectile(p.whoAmI, Projectile.whoAmI), Projectile.damage * mult, dir);
			}
		}
	}

	private void DrawRingDust(bool active) {
		int points = active ? 5 : 3;
		Color color = VfxPalette.For(this);
		for (int i = 0; i < points; i++) {
			float angle = Main.rand.NextFloat(MathHelper.TwoPi);
			Vector2 pos = Projectile.Center + angle.ToRotationVector2() * Radius;
			VfxArt.SpawnDust(pos, Vector2.Zero, DustID.TintableDustLighted, color, active ? 1.15f : 0.85f);
		}
		if (active && (int)(Age - TelegraphTicks) % 45 == 0) {
			for (int i = 0; i < 14; i++) {
				float angle = i * MathHelper.TwoPi / 14f;
				Vector2 dir = angle.ToRotationVector2();
				VfxArt.SpawnDust(Projectile.Center + dir * Radius, -dir * 3.5f, DustID.TintableDustLighted, color, 1.25f);
			}
		}
	}
}
