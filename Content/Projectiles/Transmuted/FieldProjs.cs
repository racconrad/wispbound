using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Transmuted;

// A scythe that circles the caster (ai[0]: its angle) and then flies at the cursor.
public class OrbitScytheProj : MoonDrawn
{
	private const int Turns = 36;
	private const float Radius = 90f;
	private static readonly Color Violet = new(160, 70, 245), Rim = new(225, 165, 255), Dark = new(22, 16, 44);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 40;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = 4;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 120;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 18;
	}

	public override void SetStaticDefaults() {
		ProjectileID.Sets.TrailCacheLength[Type] = 6;
		ProjectileID.Sets.TrailingMode[Type] = 0;
	}

	public override bool ShouldUpdatePosition() => Projectile.ai[1] >= Turns;

	public override void AI() {
		Projectile.rotation += 0.4f;
		Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
		if (Main.rand.NextBool(3)) new SparkParticle(Projectile.Center, Vector2.Zero, Violet, 1f, 16, 0.9f).Emit();
		if (Projectile.ai[1] >= Turns) return;
		Player owner = Main.player[Projectile.owner];
		Projectile.Center = owner.Center + (Projectile.ai[0] + Projectile.ai[1] * 0.17f).ToRotationVector2() * Radius;
		if (++Projectile.ai[1] < Turns) return;
		MoonPixels.Burst(Projectile.Center, Violet, 30f);
		if (Projectile.owner != Main.myPlayer) return;
		Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f;
		Projectile.netUpdate = true;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
		new TwinkleParticle(target.Center, Rim, 22f, 16).Emit();
		new RingParticle(target.Center, Violet, 6f, 34f, 14, darkCore: true).Emit();
	}

	public override bool PreDraw(ref Color lightColor) {
		for (int i = Projectile.oldPos.Length - 1; i > 0 && Projectile.ai[1] >= Turns; i -= 2)
			if (Projectile.oldPos[i] != Vector2.Zero)
				MoonPixels.Crescent(Main.spriteBatch, Projectile.oldPos[i] + Projectile.Size / 2f, Projectile.rotation - i * 0.4f, 18f, 5f,
					Violet * (0.6f - i * 0.08f), 2.2f);
		MoonPixels.Disc(Main.spriteBatch, Projectile.Center, 8f, Dark);
		for (int i = 0; i < 2; i++) {
			float turn = Projectile.rotation + i * MathHelper.Pi;
			MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, turn, 20f, 7f, Violet, 2.2f);
			MoonPixels.Crescent(Main.spriteBatch, Projectile.Center, turn, 21f, 2f, Rim, 1.8f);
		}
		return false;
	}
}

// A whirl of moonlight that drifts ahead and drags lesser enemies along.
public class VaneTornadoProj : MoonDrawn
{
	private const float Pull = 150f;
	private static readonly Color Pale = new(220, 245, 255), Sky = new(120, 200, 240);

	public override void SetDefaults() {
		Projectile.width = 64;
		Projectile.height = 100;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Magic;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 180;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 15;
	}

	public override void AI() {
		Projectile.velocity *= 0.985f;
		Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 0.8f);
		new SparkParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-40f, 40f), 50f), new Vector2(0f, -3f), Pale, 0.8f, 30, 0.98f)
			.Emit();
		if (Main.rand.NextBool(3)) {
			Vector2 ring = Main.rand.NextVector2CircularEdge(46f, 16f);
			FlakeParticle.Spawn(Flake.Snow, Projectile.Center + ring, new Vector2(-ring.Y * 0.25f, -2f), Pale, 36, 0f);
		}
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.boss || npc.knockBackResist <= 0f || !npc.CanBeChasedBy() || npc.Distance(Projectile.Center) > Pull) continue;
			npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 7f, 0.1f);
			if (Projectile.timeLeft % 10 == 0) npc.netUpdate = true;
		}
	}

	public override void OnKill(int timeLeft) => FlakeParticle.Spray(Flake.Snow, Projectile.Center, Pale, 18, 7f, 0.08f);

	public override bool PreDraw(ref Color lightColor) {
		float grown = Math.Min(1f, Math.Min((180 - Projectile.timeLeft) / 15f, Projectile.timeLeft / 20f));
		for (int i = 0; i < 9; i++) {
			float up = i / 8f, sway = MathF.Sin(Main.GameUpdateCount * 0.2f + i * 0.9f) * 6f;
			MoonPixels.Ring(Main.spriteBatch, Projectile.Bottom + new Vector2(sway, -up * 100f), (8f + up * 40f) * grown,
				new Vector2(1f, 0.28f), i % 2 == 0 ? Pale : Sky);
		}
		return false;
	}
}
