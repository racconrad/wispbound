using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Moon;

namespace Wispbound.Content.Projectiles.Transmuted;

public class StarBoomerangProj : ModProjectile
{
	private static readonly Color Gold = new(255, 220, 110);

	public override string Texture => "Wispbound/Content/Items/Transmuted/StarBoomerang";

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.EnchantedBoomerang);
		AIType = ProjectileID.EnchantedBoomerang;
	}

	public override void PostAI() {
		Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		if (Main.rand.NextBool(3)) new SparkParticle(Projectile.Center, Vector2.Zero, Gold, 1f, 20, 0.95f).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => MoonPixels.Burst(target.Center, Gold, 34f);
}

public class BloomChakramProj : ModProjectile
{
	public override string Texture => "Wispbound/Content/Items/Transmuted/BloomChakram";

	private static readonly Color Petal = new(230, 70, 120), Leaf = new(120, 185, 55);

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.ThornChakram);
		AIType = ProjectileID.ThornChakram;
	}

	public override void PostAI() {
		if (Main.rand.NextBool(3))
			FlakeParticle.Spawn(Flake.Leaf, Projectile.Center + Main.rand.NextVector2CircularEdge(22f, 22f), Projectile.velocity * 0.1f,
				Main.rand.NextBool() ? Petal : Leaf, 30, 0.05f);
	}

	// The default draw hangs a sprite wider than its hitbox off centre, which wobbles when it spins.
	public override bool PreDraw(ref Color lightColor) {
		Texture2D art = TextureAssets.Projectile[Type].Value;
		Main.EntitySpriteDraw(art, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, art.Size() / 2f, 1f,
			SpriteEffects.None);
		return false;
	}

	// Thorns take root where it cuts, one patch at a time.
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		FlakeParticle.Spray(Flake.Leaf, target.Center, Petal, 8, 4f, 0.08f);
		int patch = ModContent.ProjectileType<MoonPuddleProj>();
		if (Projectile.owner != Main.myPlayer || Main.player[Projectile.owner].ownedProjectileCounts[patch] >= 3) return;
		int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Bottom, Vector2.Zero, patch,
			Projectile.damage * 35 / 100, 0f, Projectile.owner, MoonPuddleProj.Thorns);
		Main.projectile[index].DamageType = DamageClass.Melee;
	}
}

public class BlackMoonFlailProj : ModProjectile
{
	private static readonly Color Violet = new(160, 70, 245), Dark = new(22, 16, 44);
	private int rest;

	public override string Texture => "Wispbound/Content/Projectiles/Transmuted/BlackMoonFlailHead";

	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.BallOHurt);
		AIType = ProjectileID.BallOHurt;
	}

	public override void PostAI() {
		if (rest > 0) rest--;
		if (Main.rand.NextBool(2)) new SparkParticle(Projectile.Center, Vector2.Zero, Violet, 1f, 18, 0.92f).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		if (Projectile.owner != Main.myPlayer || rest > 0) return;
		rest = 30;
		new RingParticle(Projectile.Center, Violet, 10f, 70f, 20, darkCore: true).Emit();
		for (int i = 0; i < 3; i++) {
			int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center,
				Main.rand.NextVector2CircularEdge(9f, 9f), ModContent.ProjectileType<EclipseShardProj>(), Projectile.damage * 35 / 100,
				1f, Projectile.owner);
			Main.projectile[index].DamageType = DamageClass.Melee;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		var batch = Main.spriteBatch;
		Vector2 hand = Main.player[Projectile.owner].MountedCenter, link = Projectile.Center - hand;
		int links = (int)(link.Length() / 10f);
		for (int i = 1; i < links; i++)
			MoonPixels.Disc(batch, hand + link * (i / (float)links), 3f, i % 2 == 0 ? Violet : Dark);
		// The corona of the eclipse, breathing around the head.
		float breath = MathF.Sin(Main.GameUpdateCount * 0.15f);
		MoonPixels.Ring(batch, Projectile.Center, 15f + breath * 2f, Vector2.One, Violet);
		MoonPixels.Ring(batch, Projectile.Center, 20f + breath * 3f, Vector2.One, Violet * 0.45f);
		Texture2D head = TextureAssets.Projectile[Type].Value;
		batch.Draw(head, Projectile.Center - Main.screenPosition, null, lightColor, Projectile.rotation, head.Size() / 2f, 1f,
			SpriteEffects.None, 0f);
		return false;
	}
}

public class EclipseShardProj : MoonShardProj
{
	protected override Color Tone => new(170, 90, 250);
}
