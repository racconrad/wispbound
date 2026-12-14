using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.Projectiles.Moon;

// A small eclipse: it drags the lesser enemies in, then bursts.
public class EclipseRiftProj : ModProjectile
{
	private const int Gather = 36, Burst = 4, Pull = 220, Blast = 220;

	private bool Bursting => Projectile.timeLeft <= Burst;

	public override string Texture => "Terraria/Images/Extra_98";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.friendly = true;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = Gather + Burst;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
	}

	public override bool? CanDamage() => Bursting ? null : false;

	public override void AI() {
		Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.8f);
		if (Projectile.timeLeft == Burst) Collapse();
		if (Bursting) return;
		Vector2 edge = Main.rand.NextVector2CircularEdge(Pull * 0.6f, Pull * 0.6f);
		if (!Main.dedServ)
			new SparkParticle(Projectile.Center + edge, -edge * 0.08f, EclipseDiscProj.Rim, 1f, 16, 0.96f).Emit();
		if (Main.netMode != NetmodeID.MultiplayerClient) Drag();
	}

	// Enemies belong to the server, so only it moves them.
	private void Drag() {
		foreach (NPC npc in Main.ActiveNPCs) {
			if (npc.boss || npc.knockBackResist <= 0f || !npc.CanBeChasedBy() || npc.Distance(Projectile.Center) > Pull) continue;
			npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 8f, 0.12f);
			if (Projectile.timeLeft % 10 == 0) npc.netUpdate = true;
		}
	}

	private void Collapse() {
		Projectile.Resize(Blast, Blast);
		if (Main.dedServ) return;
		SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, Projectile.Center);
		MoonPixels.Burst(Projectile.Center, EclipseDiscProj.Violet, Blast / 2f);
		MoonPixels.Burst(Projectile.Center, EclipseDiscProj.Rim, Blast / 3f);
		VfxShake.Cue(Projectile.Center);
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Bursting) return false;
		var batch = Main.spriteBatch;
		float grown = Math.Min(1f, (Gather + Burst - Projectile.timeLeft) / (float)Gather);
		float radius = 8f + 28f * grown, time = Main.GameUpdateCount;
		MoonPixels.Ring(batch, Projectile.Center, Pull * (Projectile.timeLeft % 18) / 18f, Vector2.One, EclipseDiscProj.Violet);
		MoonPixels.Disc(batch, Projectile.Center, radius + 4f, EclipseDiscProj.Violet);
		MoonPixels.Disc(batch, Projectile.Center, radius, EclipseDiscProj.Dark);
		for (int i = 0; i < 3; i++)
			MoonPixels.Crescent(batch, Projectile.Center, time * 0.2f + i * MathHelper.TwoPi / 3f, radius + 12f, 5f * grown,
				EclipseDiscProj.Rim, 1.3f);
		return false;
	}
}
