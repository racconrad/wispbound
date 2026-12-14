using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A piece of the broken moon: flies out, then bends toward the nearest enemy.
public class MoonShardProj : ModProjectile
{
	private const int Free = 15;
	private const float Sight = 500f, Speed = 12f;
	protected virtual Color Tone => new(255, 180, 210);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.timeLeft = 90;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		if (Main.rand.NextBool(3))
			new SparkParticle(Projectile.Center, Projectile.velocity * 0.1f, Tone, 0.7f, 14, 0.92f).Emit();
		if (++Projectile.ai[0] < Free) return;
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < Sight
				&& (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		if (best != null)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (best.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Speed, 0.12f);
	}

	public override void OnKill(int timeLeft) => MoonPixels.Burst(Projectile.Center, Tone, 24f);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 behind = Projectile.Center - Projectile.rotation.ToRotationVector2() * 5f;
		MoonPixels.Crescent(Main.spriteBatch, behind, Projectile.rotation, 9f, 4f, Tone);
		MoonPixels.Crescent(Main.spriteBatch, behind, Projectile.rotation, 9f, 2f, Color.White, 1.4f);
		return false;
	}
}
