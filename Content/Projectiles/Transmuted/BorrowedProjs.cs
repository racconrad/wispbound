using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// A crystal shot that breaks into three on impact.
public class PrismBurst : ShardBurst
{
	public override string Texture => "Wispbound/Content/Projectiles/ShardBurst";

	private static readonly Color[] Facets = { new(255, 110, 205), new(90, 230, 255), new(170, 120, 255) };

	// The identity is the same on every client, so all of them paint a shard alike.
	private Color Facet => Facets[Projectile.identity % Facets.Length];

	public override Color? GetAlpha(Color lightColor) => Facet;

	public override void PostAI() {
		if (Main.rand.NextBool(5)) new TwinkleParticle(Projectile.Center, Facet, 6f, 14).Emit();
	}

	public override void OnKill(int timeLeft) {
		MoonPixels.Burst(Projectile.Center, Facet, 26f);
		new TwinkleParticle(Projectile.Center, Facet, 18f, 18).Emit();
		if (Projectile.owner != Main.myPlayer || timeLeft <= 0) return;
		for (int i = -1; i <= 1; i++)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
				-Projectile.oldVelocity.RotatedBy(i * 0.8f) * 0.9f, ModContent.ProjectileType<ShardBurst>(), Projectile.damage * 2 / 5,
				1f, Projectile.owner);
	}
}

// The serpent coil with the moon in it: it turns toward its prey and never stops at one.
public class MoonSerpentProj : SerpentCoil
{
	private const float Sight = 520f;

	public override string Texture => "Wispbound/Content/Projectiles/SerpentCoil";

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.penetrate = -1;
		Projectile.timeLeft = 150;
		Projectile.tileCollide = false;
		Projectile.localNPCHitCooldown = 24;
	}

	public override void AI() {
		NPC best = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && npc.Distance(Projectile.Center) < Sight
				&& (best == null || npc.Distance(Projectile.Center) < best.Distance(Projectile.Center))) best = npc;
		if (best != null) Projectile.ai[0] = Projectile.ai[0].AngleLerp((best.Center - Projectile.Center).ToRotation(), 0.07f);
		base.AI();
		if (Main.rand.NextBool(3)) new SparkParticle(Projectile.Center, Vector2.Zero, Scale, 0.9f, 18, 0.93f).Emit();
		if (Main.rand.NextBool(8)) new TwinkleParticle(Projectile.Center + Main.rand.NextVector2Circular(14f, 14f), Moonlit, 7f, 20).Emit();
	}

	private static readonly Color Scale = new(180, 160, 255), Moonlit = new(255, 225, 150);

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		base.OnHitNPC(target, hit, damageDone);
		new MoonPhaseParticle(target.Center, 0, Moonlit).Emit();
	}

	public override Color? GetAlpha(Color lightColor) => new Color(200, 180, 255);
}
