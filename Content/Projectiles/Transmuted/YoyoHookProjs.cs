using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Mire;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Projectiles.Transmuted;

// The facet yoyo with two shards circling it.
public class PrismYoyoProj : FacetYoyoProj
{
	private const float Orbit = 46f;
	private static readonly Color Rose = new(255, 80, 190), Ice = new(70, 230, 255), Violet = new(150, 90, 255);

	public override string Texture => "Wispbound/Content/Projectiles/FacetYoyoProj";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = -1f;
		ProjectileID.Sets.YoyosMaximumRange[Type] = 320f;
		ProjectileID.Sets.YoyosTopSpeed[Type] = 16f;
	}

	private Vector2 Shard(int i) => Projectile.Center + (Main.GameUpdateCount * 0.18f + i * MathHelper.Pi).ToRotationVector2() * Orbit;

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
		for (int i = 0; i < 2; i++)
			if (targetHitbox.Intersects(Utils.CenteredRectangle(Shard(i), new Vector2(20f)))) return true;
		return null;
	}

	public override void PostAI() {
		for (int i = 0; i < 2; i++)
			if (Main.rand.NextBool(3)) new SparkParticle(Shard(i), Vector2.Zero, i == 0 ? Rose : Ice, 0.7f, 14, 0.9f).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		base.OnHitNPC(target, hit, damageDone);
		Color[] facets = { Rose, Ice, Violet };
		for (int i = 0; i < facets.Length; i++)
			new TwinkleParticle(target.Center + Main.rand.NextVector2Circular(24f, 24f), facets[i], 10f, 16 + i * 4).Emit();
	}

	public override void PostDraw(Color lightColor) {
		for (int i = 0; i < 2; i++)
			MoonPixels.Star(Main.spriteBatch, Shard(i), 11f, i == 0 ? Rose : Ice, Main.GameUpdateCount * 0.3f);
	}
}

// The sluice hook that looses a tide where its flight ends.
public class FloodHookHead : SluiceHookHead
{
	public override string Texture => "Wispbound/Content/Projectiles/Mire/SluiceHookHead";

	public override Color? GetAlpha(Color lightColor) => lightColor.MultiplyRGB(new Color(130, 220, 255));

	private static readonly Color Spray = new(120, 200, 255), Foam = new(225, 245, 255);

	public override void AI() {
		base.AI();
		if (Projectile.ai[0] == 1f && Main.rand.NextBool(2))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center, -Projectile.velocity * 0.2f, Spray, 22, 0.18f);
	}

	public override void OnKill(int timeLeft) {
		if (Projectile.ai[0] != 1f) return;
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Foam, 14, 7f, 0.3f);
		new RingParticle(Projectile.Center, Spray, 8f, 60f, 18).Emit();
		if (Projectile.owner != Main.myPlayer) return;
		Vector2 away = (Projectile.Center - Main.player[Projectile.owner].Center).SafeNormalize(Vector2.UnitX);
		int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - away * 30f, away * 11f,
			ModContent.ProjectileType<TideWaveProj>(), Projectile.damage, 6f, Projectile.owner);
		Main.projectile[index].DamageType = DamageClass.Melee;
	}
}
