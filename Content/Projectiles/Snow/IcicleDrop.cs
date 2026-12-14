using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.Projectiles.Snow;

public class IcicleDrop : ModProjectile, IMarkSource
{
	private const int FormTicks = 18;
	private ref float Age => ref Projectile.ai[0];
	public Mark Mark => Mark.Haunt;

	public override void SetDefaults() {
		Projectile.width = 12;
		Projectile.height = 28;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Ranged;
		Projectile.coldDamage = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = 2;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.timeLeft = 180;
	}

	public override bool? CanDamage() => Age >= FormTicks ? null : false;

	public override void AI() {
		if (Age < FormTicks) {
			Age++;
			Projectile.alpha = 200 - (int)(200f * Age / FormTicks);
			if (!Main.dedServ && Main.rand.NextBool(3))
				VfxArt.SpawnDust(Main.rand.NextVector2FromRectangle(Projectile.Hitbox), Vector2.Zero, DustID.TintableDustLighted,
					VfxPalette.For(this), 1f);
			return;
		}
		Projectile.tileCollide = true;
		Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 15f);
	}

	public override void OnKill(int timeLeft) {
		if (Main.dedServ)
			return;

		SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
		for (int i = 0; i < 8; i++)
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ice);
	}
}
