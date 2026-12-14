using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Resonance;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Dungeon;

// The giant skull the sutra lets out: it flies straight through everything, biting.
public class GashadokuroSkull : ModProjectile, IMarkSource
{
	private const int Life = 70;
	private static readonly Color Violet = new(164, 109, 224);
	private static readonly Color Bone = new(199, 184, 173);
	public Mark Mark => Mark.Void;

	public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

	public override void SetDefaults() {
		Projectile.width = 44;
		Projectile.height = 52;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.friendly = true;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.penetrate = -1;
		Projectile.timeLeft = Life;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f);
		Projectile.frame = Projectile.timeLeft / 8 % 2;
		if (Main.dedServ) return;
		if (Projectile.timeLeft == Life - 1) {
			SoundEngine.PlaySound(SoundID.Item103, Projectile.Center);
			new RingParticle(Projectile.Center, Violet, 8f, 60f, 20, darkCore: true).Emit();
		}
		for (int i = 0; i < 2; i++)
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center - Projectile.velocity * 2f + Main.rand.NextVector2Circular(22f, 22f),
				new Vector2(0f, -0.8f), Violet, 26, -0.03f);
		Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.8f);
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.NPCHit2, target.Center);
		new RingParticle(target.Center, Violet, 40f, 6f, 14, darkCore: true).Emit();
		FlakeParticle.Spray(Flake.Grain, target.Center, Bone, 12, 4f, 0.22f);
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) FlakeParticle.Spray(Flake.Grain, Projectile.Center, Bone, 16, 4f, 0.2f);
	}

	public override Color? GetAlpha(Color lightColor) =>
		Color.Lerp(lightColor, Color.White, 0.6f) * Math.Min(1f, Math.Min(Projectile.timeLeft / 12f, (Life - Projectile.timeLeft) / 8f));
}
