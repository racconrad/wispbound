using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A shard of moon the owl looses: it bends toward the nearest enemy and breaks in a small burst.
public class MoonOwlShot : ModProjectile
{
	private const int Free = 8;
	private const float Sight = 450f, Speed = 13f;
	private static readonly Color Silver = new(200, 220, 255), Night = new(70, 90, 170);

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Summon;
		Projectile.timeLeft = 60;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.25f, 0.3f, 0.6f);
		if (Main.rand.NextBool(2))
			new SparkParticle(Projectile.Center, Projectile.velocity * 0.1f, Silver, 0.8f, 16, 0.92f).Emit();
		if (++Projectile.ai[0] < Free) return;
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < Sight
				&& (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		if (best != null)
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (best.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * Speed, 0.14f);
	}

	public override void OnKill(int timeLeft) => MoonPixels.Burst(Projectile.Center, Silver, 28f);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 forward = Projectile.rotation.ToRotationVector2();
		for (int i = 3; i >= 1; i--)
			MoonPixels.Disc(Main.spriteBatch, Projectile.Center - forward * i * 8f, 6f - i, Night);
		MoonPixels.Crescent(Main.spriteBatch, Projectile.Center - forward * 6f, Projectile.rotation, 10f, 5f, Silver);
		MoonPixels.Crescent(Main.spriteBatch, Projectile.Center - forward * 5f, Projectile.rotation, 10f, 2f, Color.White, 1.6f);
		return false;
	}
}
