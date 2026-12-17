using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Content.Projectiles.VanillaBoss.Tricks;

namespace Wispbound.Content.Projectiles.Boss.Mire;

// Sword arm: out to a ring around where the player stood (ai0, ai1), once around it, and home.
public class MireBlade : BossTrick
{
	private const float Radius = 320f;
	protected override int Warn => 20;
	protected override int Life => 200;
	public override string Texture => "Terraria/Images/Item_" + ItemID.BladeofGrass;

	protected override void Move() {
		if (Age == 1) (Projectile.localAI[1], Projectile.localAI[2]) = (Projectile.Center.X, Projectile.Center.Y);
		Vector2 home = new(Projectile.localAI[1], Projectile.localAI[2]), anchor = new(Projectile.ai[0], Projectile.ai[1]);
		float start = (home - anchor).ToRotation();
		Vector2 On(float turn) => anchor + (start + turn).ToRotationVector2() * Radius;
		Projectile.Center = Age < 60 ? Vector2.Lerp(home, On(0f), Age / 60f)
			: Age < 140 ? On(MathHelper.TwoPi * (Age - 60) / 80f)
			: Vector2.Lerp(On(MathHelper.TwoPi), home, (Age - 140) / 60f);
		Projectile.rotation += 0.4f;
		if (Age % 3 == 0) VfxArt.SpawnDust(Projectile.Center, Vector2.Zero, DustID.GreenFairy, new Color(120, 255, 90), 1f);
	}
}

// Censer arm: a spore bud swells for a second, then opens into a cloud that lingers.
public class SporeBloom : BossTrick
{
	private const float Reach = 70f;
	private static readonly Color Cloud = new(60, 230, 210);
	protected override int Warn => 60;
	protected override int Life => 210;
	public override string Texture => "Terraria/Images/Projectile_0";

	protected override void Move() { }

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => MireMath.Reaches(targetHitbox, Projectile.Center, Reach);

	public override bool PreDraw(ref Color lightColor) {
		Vector2 at = Projectile.Center - Main.screenPosition;
		if (Age < Warn) VfxArt.Ring(Main.spriteBatch, at, Cloud, 0f, Reach * Age / Warn, 0.7f);
		else VfxTextures.Bloom(Main.spriteBatch, at, Cloud, Reach, 0.8f * System.Math.Min(1f, (Life - Age) / 30f));
		return false;
	}
}

// Rod arm: a seed that sticks where it lands, opens a crystal flower and sheds slow petals. ai0: 1 once stuck.
public class CrystalSeed : BossTrick
{
	protected override int Warn => 9999;
	protected override int Life => 400;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SeedPlantera;

	public override void SetDefaults() {
		base.SetDefaults();
		Projectile.tileCollide = true;
	}

	protected override void Move() {
		Projectile.rotation += 0.2f;
		if (Projectile.ai[0] == 0f) {
			Projectile.velocity.Y += 0.3f;
			Projectile.localAI[1] = Age;
			return;
		}
		if (Main.rand.NextBool(4)) Dust.NewDustPerfect(Projectile.Center, DustID.PinkCrystalShard, Main.rand.NextVector2Circular(1.5f, 1.5f)).noGravity = true;
		if (Age - Projectile.localAI[1] != 90) return;
		if (Main.netMode != NetmodeID.MultiplayerClient)
			for (int i = 0; i < 8; i++)
				Projectile.NewProjectile(Projectile.GetSource_FromAI(), Projectile.Center, (i * MathHelper.TwoPi / 8f).ToRotationVector2() * 2.6f,
					ModContent.ProjectileType<MirePetal>(), Projectile.damage, 0f, Main.myPlayer);
		Projectile.Kill();
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		Projectile.ai[0] = 1f;
		Projectile.velocity = Vector2.Zero;
		return false;
	}
}

public class MirePetal : BossTrick
{
	protected override int Warn => 6;
	protected override int Life => 300;
	public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.PoisonSeedPlantera;

	protected override void Move() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
}
