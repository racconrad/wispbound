using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Buffs;
using Wispbound.Content.Projectiles.Guardians;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Projectiles.Transmuted;

// A lunar finch: it never shoots, it pecks by diving, over and over.
public class LunarFinchMinion : MoonOwlMinion
{
	protected override int Buff => ModContent.BuffType<LunarFinchBuff>();
	protected override int DiveEvery => 1;
	protected override int Cooldown => 22;
	protected override int Flapping => 4;
	protected override Color Trail => new(190, 255, 150);
}

// The wisp under the moon: the three elements strike from a triangle around it, and meet twice as often.
public class MoonTrinityWisp : TrinityWisp
{
	private const float Spread = 46f;

	protected override int BurstEvery => 2;

	protected override void Volley(NPC prey) {
		int[] shots = {
			ModContent.ProjectileType<LeafDart>(),
			ModContent.ProjectileType<TideBubble>(),
			ModContent.ProjectileType<SeekingEmber>()
		};
		for (int i = 0; i < shots.Length; i++) {
			Vector2 from = Projectile.Center + (i * MathHelper.TwoPi / 3f - MathHelper.PiOver2).ToRotationVector2() * Spread;
			int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, (prey.Center - from).SafeNormalize(Vector2.UnitY) * 12f,
				shots[i], Projectile.damage, Projectile.knockBack, Projectile.owner);
			Main.projectile[index].DamageType = DamageClass.Summon;
			MoonPixels.Burst(from, Elements[i].Mid, 26f);
			new MoonPhaseParticle(from, i, Elements[i].Mid).Emit();
		}
	}
}

public class CharmProj : MoonDrawn
{
	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Generic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 24;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool ShouldUpdatePosition() => false;

	// ai[0]: a gust of wind, or a star left behind.
	public override bool PreDraw(ref Color lightColor) {
		float t = Projectile.timeLeft / 24f;
		if (Projectile.ai[0] == 1f) {
			MoonPixels.Star(Main.spriteBatch, Projectile.Center, 6f + 12f * t, new Color(255, 225, 140), t * 3f);
			return false;
		}
		for (int i = 0; i < 2; i++)
			MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, t * 9f + i * MathHelper.Pi, 14f + 10f * (1f - t), 5f * t,
				new Color(190, 245, 255), 2.4f);
		return false;
	}
}
