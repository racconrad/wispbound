using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Marble.Innocent;

// The Last Innocent's spear. ai[0]: 0 lunges out and flies back to her, 1 hangs above a marked lane and then falls,
// 2 a phantom copy that waits ai[1] extra ticks on its marked line and then strikes along it,
// 3 a whirl: it spins on itself chasing the prey, stops to aim (lane shown), dashes through and flies home.
// ai[2]: the boss. localAI[0]: age.
public sealed class InnocentSpearProj : ModProjectile
{
	private const int Out = 18, Hang = 40;
	public override string Texture => LastInnocent.Art + "InnocentSpear";

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 22;
		Projectile.hostile = true;
		Projectile.tileCollide = false;
		Projectile.penetrate = -1;
		Projectile.timeLeft = 240;
	}

	private bool Falling => Projectile.ai[0] == 1f;
	private bool Phantom => Projectile.ai[0] == 2f;
	private float Wait => Hang + Projectile.ai[1];
	private bool Whirl => Projectile.ai[0] == 3f;
	public const int Chase = 100, Aim = 26, Dash = 22;
	private float Fury => 1f + Projectile.ai[1] * 0.25f;

	public override bool CanHitPlayer(Player target) => Whirl ? true : Phantom ? Projectile.localAI[0] > Wait : !Falling || Projectile.localAI[0] > Hang;

	public override void AI() {
		float age = ++Projectile.localAI[0];
		if (Whirl) { WhirlAI(age); return; }
		if (Phantom) {
			if (age == 1f) Projectile.localAI[1] = Projectile.velocity.ToRotation();
			Vector2 dir = Projectile.localAI[1].ToRotationVector2();
			Projectile.velocity = age > Wait ? dir * 24f : Vector2.Zero;
			Projectile.rotation = Projectile.localAI[1] + MathHelper.PiOver2;
			if ((int)age == (int)Wait + 1 && !Main.dedServ) {
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item1 with { Pitch = 0.4f, Volume = 0.6f }, Projectile.Center);
				global::Wispbound.Common.Resonance.ResonanceVisualSystem.AddRing(Projectile.Center, LastInnocent.GoldLight, 40f, pixel: true);
			}
			if (age > Wait + 50) Projectile.Kill();
			return;
		}
		if (Falling) {
			Projectile.velocity = age > Hang ? new Vector2(0f, 20f) : Vector2.Zero;
			Projectile.rotation = MathHelper.Pi;
			if (age > Hang + 60) Projectile.Kill();
			return;
		}
		NPC owner = Main.npc[(int)Projectile.ai[2]];
		if (age > Out) {
			if (!owner.active) { Projectile.Kill(); return; }
			Vector2 back = owner.Center - Projectile.Center;
			if (back.LengthSquared() < 60f * 60f) { Projectile.Kill(); return; }
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, back.SafeNormalize(Vector2.Zero) * 18f, 0.15f);
		}
		else Projectile.velocity *= 0.97f;
		Projectile.rotation = (age > Out ? -Projectile.velocity : Projectile.velocity).ToRotation() + MathHelper.PiOver2;
		if (!Main.dedServ && age % 2 == 0) new WispOrbParticle(Projectile.Center, Vector2.Zero, LastInnocent.GoldLight, 3f, 14).Emit();
	}

	private void WhirlAI(float age) {
		Projectile.timeLeft = 2;
		NPC owner = Main.npc[(int)Projectile.ai[2]];
		if (!owner.active) { Projectile.Kill(); return; }
		Player prey = Main.player[owner.target];
		if (age < Chase) {
			// Spinning on itself and drifting after the prey, faster as it winds up.
			Vector2 want = (prey.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * (6f + age * 0.05f) * Fury;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, want, 0.06f);
			Projectile.rotation += 0.12f + 0.36f * System.MathF.Min(1f, age / 30f);
			if (!Main.dedServ && age % 12 == 0) Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item7 with { Pitch = -0.2f, Volume = 0.6f }, Projectile.Center);
			if (!Main.dedServ) {
				Vector2 tip = (Projectile.rotation - MathHelper.PiOver2).ToRotationVector2() * 70f;
				new WispOrbParticle(Projectile.Center + tip, Vector2.Zero, LastInnocent.GoldLight, 3f, 14).Emit();
				if (age % 2 == 0) new WispOrbParticle(Projectile.Center - tip, Vector2.Zero, LastInnocent.GoldLight, 2f, 10).Emit();
				if (age % 3 == 0) new SparkParticle(Projectile.Center + tip, tip.RotatedBy(MathHelper.PiOver2) * 0.06f, LastInnocent.GoldLight, 0.6f, 14).Emit();
				if (age % 20 == 0) new RingParticle(Projectile.Center, LastInnocent.GoldLight, 20f, 110f, 18).Emit();
				Lighting.AddLight(Projectile.Center, LastInnocent.GoldLight.ToVector3() * 0.6f);
			}
		}
		else if (age < Chase + Aim) {
			// It slows, stops turning and points at the prey: the lane says where it will go.
			Projectile.velocity *= 0.8f;
			if ((int)age == Chase) Projectile.localAI[1] = (prey.Center - Projectile.Center).ToRotation();
			Projectile.localAI[1] = Utils.AngleLerp(Projectile.localAI[1], (prey.Center - Projectile.Center).ToRotation(), 0.1f);
			// The spin winds down into the aim instead of snapping to it.
			float settle = (age - Chase) / Aim;
			Projectile.rotation = Utils.AngleLerp(Projectile.rotation + 0.4f * (1f - settle), Projectile.localAI[1] + MathHelper.PiOver2, 0.08f + 0.3f * settle);
		}
		else if (age < Chase + Aim + Dash) {
			if ((int)age == Chase + Aim && !Main.dedServ) {
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item1 with { Pitch = -0.4f }, Projectile.Center);
				Terraria.Audio.SoundEngine.PlaySound(Terraria.ID.SoundID.Item29 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);
				VfxShake.Directional(Projectile.Center, Projectile.localAI[1].ToRotationVector2(), 5f);
				PartVfx.Cast(Projectile.Center, Projectile.localAI[1].ToRotationVector2(), VfxStyle.Shard, LastInnocent.GoldLight, 1.2f);
			}
			Projectile.velocity = Projectile.localAI[1].ToRotationVector2() * 30f;
			Projectile.rotation = Projectile.localAI[1] + MathHelper.PiOver2;
			if (!Main.dedServ) new WispOrbParticle(Projectile.Center, -Projectile.velocity * 0.05f, LastInnocent.GoldLight, 4f, 16).Emit();
		}
		else {
			Vector2 back = owner.Center - Projectile.Center;
			if (back.LengthSquared() < 90f * 90f) { Projectile.Kill(); return; }
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, back.SafeNormalize(Vector2.Zero) * 32f, 0.3f);
			Projectile.rotation += 0.3f;
		}
	}

	public override bool PreDraw(ref Color lightColor) {
		if (Whirl && Projectile.localAI[0] >= Chase && Projectile.localAI[0] < Chase + Aim) {
			Vector2 dir = Projectile.localAI[1].ToRotationVector2();
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, Projectile.Center + dir * 800f - Main.screenPosition,
				LastInnocent.GoldLight, (Projectile.localAI[0] - Chase) / Aim, WarnStyle.Lane);
		}
		// Telegraphs use the boss warning line, so the path is read the same way as every other boss's.
		if (Falling && Projectile.localAI[0] <= Hang)
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, Projectile.Center + new Vector2(0f, 900f) - Main.screenPosition,
				LastInnocent.GoldLight, Projectile.localAI[0] / Hang, WarnStyle.Lane);
		if (Phantom && Projectile.localAI[0] <= Wait) {
			Vector2 dir = Projectile.localAI[1].ToRotationVector2();
			WarnLine.Draw(Main.spriteBatch, Projectile.Center - Main.screenPosition, Projectile.Center + dir * 700f - Main.screenPosition,
				LastInnocent.GoldLight, Projectile.localAI[0] / Wait, WarnStyle.Lane);
		}
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		Vector2 at = Projectile.Center - Main.screenPosition;
		at = new Vector2(System.MathF.Round(at.X / 2f) * 2f, System.MathF.Round(at.Y / 2f) * 2f);
		float alpha = Phantom ? 0.75f : 1f;
		// While it whirls, two fading copies trail the turn so it reads as a spinning blade.
		if (Whirl && Projectile.localAI[0] < Chase)
			for (int k = 1; k <= 2; k++)
				Main.spriteBatch.Draw(tex, at, null, LastInnocent.GoldLight with { A = 0 } * (0.4f / k), Projectile.rotation - k * 0.35f, tex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		Main.spriteBatch.Draw(tex, at, null, Color.White * alpha, Projectile.rotation, tex.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		return false;
	}
}
