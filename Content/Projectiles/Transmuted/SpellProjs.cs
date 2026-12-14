using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// An ember that jumps from one enemy to the next.
public class EmberSparkProj : MoonDrawn
{
	private const float Jump = 320f;
	private static readonly Color Ember = new(255, 130, 50), Core = new(255, 230, 160);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 14;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 5;
		Projectile.timeLeft = 90;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override void AI() {
		Projectile.rotation = Projectile.velocity.ToRotation();
		Lighting.AddLight(Projectile.Center, 0.8f, 0.4f, 0.1f);
		new SparkParticle(Projectile.Center, Main.rand.NextVector2Circular(1f, 1f), Ember, 0.9f, 16, 0.92f).Emit();
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		MoonPixels.Burst(target.Center, Ember, 30f);
		NPC next = null;
		foreach (NPC npc in Main.ActiveNPCs)
			if (npc.CanBeChasedBy() && Projectile.localNPCImmunity[npc.whoAmI] == 0 && npc.whoAmI != target.whoAmI
				&& npc.Distance(target.Center) < Jump
				&& (next == null || npc.Distance(target.Center) < next.Distance(target.Center))) next = npc;
		if (next == null) {
			Projectile.Kill();
			return;
		}
		Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 13f;
		Projectile.timeLeft = 40;
		Projectile.netUpdate = true;
	}

	public override bool PreDraw(ref Color lightColor) {
		MoonPixels.Line(Main.spriteBatch, Projectile.Center - Projectile.velocity * 2f, Projectile.Center, Ember);
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center, 7f, Ember);
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center, 4f, Core);
		return false;
	}
}

// A bouncing orb of water that leaves a puddle at every bounce.
public class TideOrbProj : MoonDrawn
{
	private const int Bounces = 5;
	private static readonly Color Water = new(70, 180, 235), Foam = new(220, 250, 255);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 6;
		Projectile.timeLeft = 300;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 20;
	}

	public override void AI() {
		Projectile.velocity.Y = Math.Min(10f, Projectile.velocity.Y + 0.12f);
		Lighting.AddLight(Projectile.Center, 0.2f, 0.5f, 0.8f);
		if (Main.rand.NextBool(2)) new SparkParticle(Projectile.Center, -Projectile.velocity * 0.1f, Water, 0.8f, 18, 0.92f).Emit();
		if (Main.rand.NextBool(4))
			FlakeParticle.Spawn(Flake.Grain, Projectile.Center + Main.rand.NextVector2Circular(10f, 10f), -Vector2.UnitY, Foam, 26, -0.03f);
	}

	public override bool OnTileCollide(Vector2 oldVelocity) {
		if (++Projectile.ai[0] > Bounces) return true;
		if (Projectile.velocity.X != oldVelocity.X) Projectile.velocity.X = -oldVelocity.X;
		if (Projectile.velocity.Y != oldVelocity.Y) Projectile.velocity.Y = -oldVelocity.Y * 0.9f;
		if (Projectile.owner == Main.myPlayer)
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Bottom, Vector2.Zero,
				ModContent.ProjectileType<MoonPuddleProj>(), Projectile.damage * 35 / 100, 0f, Projectile.owner, MoonPuddleProj.Water);
		MoonPixels.Burst(Projectile.Center, Water, 30f);
		FlakeParticle.Spray(Flake.Grain, Projectile.Center, Foam, 8, 4f, 0.25f);
		return false;
	}

	public override void OnKill(int timeLeft) => MoonPixels.Burst(Projectile.Center, Water, 40f);

	public override bool PreDraw(ref Color lightColor) {
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center, 11f, Water);
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center - new Vector2(3f, 3f), 4f, Foam);
		MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, Main.GameUpdateCount * 0.2f, 14f, 3f, Foam, 2f);
		return false;
	}
}

// What stays on the ground: water from the tome, thorns from the chakram. ai[0]: which.
public class MoonPuddleProj : MoonDrawn
{
	internal const float Water = 0f, Thorns = 1f;

	public override void SetDefaults() {
		Projectile.width = 72;
		Projectile.height = 18;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 150;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 30;
	}

	public override bool ShouldUpdatePosition() => false;

	public override void AI() {
		if (!Main.rand.NextBool(8)) return;
		bool thorns = Projectile.ai[0] == Thorns;
		Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-32f, 32f), 0f);
		FlakeParticle.Spawn(thorns ? Flake.Leaf : Flake.Grain, at, -Vector2.UnitY * 1.6f,
			thorns ? new Color(240, 100, 145) : new Color(220, 250, 255), 30, 0.04f);
	}

	public override bool PreDraw(ref Color lightColor) {
		float grown = Math.Min(1f, Projectile.timeLeft / 30f), half = 36f * grown;
		Vector2 floor = Projectile.Center + new Vector2(0f, 6f);
		if (Projectile.ai[0] == Thorns) {
			Color stem = new(70, 150, 60), tip = new(230, 75, 120);
			for (int i = -3; i <= 3; i++) {
				Vector2 root = floor + new Vector2(i * half / 3.5f, 0f), end = root + new Vector2(i * 2f, -(20f - Math.Abs(i) * 3f) * grown);
				MoonPixels.Line(Main.spriteBatch, root, end, stem);
				MoonPixels.Disc(Main.spriteBatch, end, i % 2 == 0 ? 4f : 2f, tip);
			}
			return false;
		}
		MoonPixels.Ring(Main.spriteBatch, floor, half, new Vector2(1f, 0.22f), new Color(70, 180, 235));
		MoonPixels.Ring(Main.spriteBatch, floor, half * ((Main.GameUpdateCount % 30) / 30f), new Vector2(1f, 0.22f), new Color(220, 250, 255));
		return false;
	}
}
