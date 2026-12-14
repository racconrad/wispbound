using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// A summoning sigil the Threshold Guardian leaves where an attack will come from. It grows and turns for ai[2] ticks,
// drawing its element in, then bursts and lets the attack out (ThresholdGuardian.Unleash).
// ai[0]: the guardian, ai[1]: the attack, ai[2]: charge ticks. Harmless itself.
public sealed class ThresholdSigil : ModProjectile
{
	public override string Texture => "Terraria/Images/Projectile_14";
	private float Age => Projectile.localAI[0];
	private float Charge => Projectile.ai[2];
	private float Progress => Math.Clamp(Age / Charge, 0f, 1f);
	private GuardianElement Element => ThresholdGuardian.ElementOfAttack((int)Projectile.ai[1]);

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 16;
		Projectile.hostile = false;
		Projectile.friendly = false;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 600;
	}

	public override void AI() {
		Projectile.localAI[0]++;
		Projectile.velocity = Vector2.Zero;
		NPC guardian = Main.npc[(int)Projectile.ai[0]];
		if (!guardian.active || guardian.ModNPC is not ThresholdGuardian keeper) { Projectile.Kill(); return; }
		Lighting.AddLight(Projectile.Center, Element.Mid.ToVector3() * (0.3f + 0.7f * Progress));
		if (!Main.dedServ) {
			if ((int)Age == 1) {
				Element.Fx.PlayRow(FxRow.Charge, Projectile.Center, (int)Charge);
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.5f, Volume = 0.6f, MaxInstances = 4 }, Projectile.Center);
			}
			GuardianFx.Gather(Projectile.Center, Element, Progress, 80f + 40f * Progress);
			if ((int)Age % 18 == 0) SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.6f + Progress, Volume = 0.35f, MaxInstances = 4 }, Projectile.Center);
		}
		if (Age < Charge) return;
		if (!Main.dedServ) {
			GuardianFx.Impact(Projectile.Center, Element, 1f);
			new RingParticle(Projectile.Center, Element.Mid, 10f, 120f, 18).Emit();
			VfxShake.At(Projectile.Center, 2.5f, 0.4f, 1100f);
			SoundEngine.PlaySound(SoundID.Item74 with { Pitch = 0.3f, Volume = 0.6f, MaxInstances = 4 }, Projectile.Center);
		}
		if (Main.netMode != NetmodeID.MultiplayerClient) keeper.Unleash((int)Projectile.ai[1], Projectile.Center);
		Projectile.Kill();
	}

	// Two rings turning opposite ways, growing as it charges, with marks spinning on the outer one and a bright core.
	public override bool PreDraw(ref Color lightColor) {
		float p = Progress, spin = Age * 0.04f;
		float outer = 18f + 34f * p, inner = 10f + 18f * p;
		Color mid = Element.Mid with { A = 0 }, light = Element.Light with { A = 0 };
		float pulse = 0.75f + 0.25f * MathF.Sin(Age * (0.2f + p * 0.4f));
		PixelShapes.Ring(Main.spriteBatch, Projectile.Center, outer, Vector2.One, mid * (0.4f + 0.5f * p) * pulse);
		PixelShapes.Ring(Main.spriteBatch, Projectile.Center, inner, Vector2.One, light * (0.3f + 0.6f * p));
		for (int i = 0; i < 6; i++) {
			Vector2 mark = (spin + i * MathHelper.TwoPi / 6f).ToRotationVector2() * outer;
			PixelShapes.Disc(Main.spriteBatch, Projectile.Center + mark, 3f, light * (0.5f + 0.5f * p));
			Vector2 tick = (-spin * 1.5f + i * MathHelper.TwoPi / 6f).ToRotationVector2() * inner;
			PixelShapes.Line(Main.spriteBatch, Projectile.Center + tick * 0.6f, Projectile.Center + tick, mid * p);
		}
		PixelShapes.Disc(Main.spriteBatch, Projectile.Center, 3f + 5f * p * pulse, light * (0.4f + 0.6f * p));
		return false;
	}
}
