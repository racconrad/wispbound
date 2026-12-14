using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Common.Systems.Underworld;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.NPCs.Guardians;

namespace Wispbound.Content.Projectiles.Guardians;

// A small coin drops from the hand and floats; huge wings open from it, it starts to spin on its vertical axis, flies to the
// barrier still spinning and bursts; golden cracks strain the seal in two waves, and the keeper comes through the wound, furious.
public partial class ImpureCoinRite : ModProjectile
{
	private const int FallEnd = 40, FloatEnd = 100, WingEnd = 150, SpinStart = 150, FlightStart = 190, FlightEnd = 270, BurstAt = 350,
		SecondWave = 395, Duration = 430;
	private static readonly Color Gold = new(255, 214, 110), Pale = new(225, 245, 255), Violet = new(170, 110, 255);

	private Vector2 start, target, afterHand;
	private bool ready;

	private int Age => Duration - Projectile.timeLeft;

	public override void SetDefaults() {
		Projectile.width = Projectile.height = 20;
		Projectile.timeLeft = Duration;
		Projectile.tileCollide = false;
		Projectile.ignoreWater = true;
		Projectile.netImportant = true;
	}

	private void Plan() {
		ready = true;
		start = Projectile.Center;
		float side = Main.player[Projectile.owner].direction;
		afterHand = start + new Vector2(side * 16f, 46f);
		// The barrier is where the coin is headed, but never more than a short flight away.
		target = new Vector2(start.X + side * 60f, Math.Clamp(Main.UnderworldLayer * 16f + 40f, start.Y - 720f, start.Y + 520f));
	}

	private static float Ease(float t) => t * t * (3f - 2f * t);

	public override void AI() {
		if (!ready) Plan();
		int age = Age;
		Vector2 at;
		if (age < FallEnd) {
			// it drops out of the hand and settles
			float t = age / (float)FallEnd;
			at = start + (afterHand - start) * new Vector2(t, 1f - (1f - t) * (1f - t));
		}
		else if (age < FlightStart) at = afterHand + new Vector2(0f, MathF.Sin(age * 0.1f) * 3f - 14f * Ease(Math.Clamp((age - FloatEnd) / (float)(WingEnd - FloatEnd), 0f, 1f)));
		else if (age < FlightEnd) {
			float t = Ease((age - FlightStart) / (float)(FlightEnd - FlightStart));
			at = Vector2.Lerp(afterHand + new Vector2(0f, -14f), target, t) + new Vector2(MathF.Sin(age * 0.2f) * 12f * (1f - t), 0f);
		}
		else at = target + new Vector2(0f, MathF.Sin(age * 0.1f) * 3f);
		Projectile.Center = at;

		if (age < BurstAt) {
			Lighting.AddLight(at, 0.9f, 0.7f, 0.4f);
			Trail(age, at);
		}
		else CracksStep(age);
		if (age >= FlightEnd) InfernalBarrierSystem.Wound(target.X, CrackReach(age));
	}

	// Sparks and motes follow the coin; every wing beat and every pulse of the spin has its sound.
	private void Trail(int age, Vector2 at) {
		if (Main.dedServ) return;
		if (age == FloatEnd) SoundEngine.PlaySound(SoundID.Item24 with { Volume = 0.7f, Pitch = -0.2f }, at);
		if (age >= WingEnd && age < FlightEnd && age % 14 == 0)
			SoundEngine.PlaySound(SoundID.Item24 with { Volume = 0.5f, Pitch = 0.3f }, at);
		if (age >= SpinStart && (age - SpinStart) % 20 == 0) {
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f + (age - SpinStart) / 200f }, at);
			new RingParticle(at, Violet, 6f, 30f + (age - SpinStart) * 0.3f, 20).Emit();
		}
		if (age % 2 == 0)
			new RoundGlowParticle(at + Main.rand.NextVector2Circular(10f, 10f), Main.rand.NextVector2Circular(0.8f, 0.8f) + new Vector2(0f, 0.4f),
				Main.rand.NextBool() ? Violet : Pale, 0.45f, 28).Emit();
		if (age % 5 == 0)
			new SparkParticle(at, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1.5f, 4f), Main.rand.NextBool() ? Pale : Violet, 0.6f, 22, 0.9f).Emit();
	}

	// The coin bursts, then the seal answers with cracks: the first wave grows and recoils, the second goes further.
	private void CracksStep(int age) {
		InfernalBarrierSystem.Strain(target.X, age < SecondWave ? 0.6f : 1f);
		if (Main.dedServ) return;
		if (age == BurstAt) Burst();
		if (age == SecondWave) {
			SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.6f }, target);
			VfxShake.At(target, 8f, 0.6f, 1600f);
			new RingParticle(target, Violet, 10f, 300f, 28).Emit();
		}
		if (age % 3 == 0)
			new RoundGlowParticle(target + Main.rand.NextVector2Circular(CrackReach(age) * 0.6f, CrackReach(age) * 0.6f), Main.rand.NextVector2Circular(1.5f, 1.5f),
				Violet, 0.6f, 24).Emit();
	}

	private void Burst() {
		SoundEngine.PlaySound(SoundID.Item74, target);
		VfxShake.At(target, 10f, 0.7f, 1800f);
		new RingParticle(target, Pale, 8f, 200f, 24).Emit();
		new RingParticle(target, Violet, 4f, 130f, 30).Emit();
		for (int i = 0; i < 26; i++)
			new RoundGlowParticle(target, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(2f, 9f), i % 3 == 0 ? Pale : Violet, 0.9f, 34).Emit();
		for (int i = 0; i < 22; i++)
			new SparkParticle(target, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(4f, 13f), i % 2 == 0 ? Pale : Violet, 0.9f, 30, 0.93f).Emit();
		// The wings go out as a shower of feathers.
		for (int i = 0; i < 14; i++)
			new ShardParticle(target + new Vector2(Main.rand.NextBool() ? -26f : 26f, Main.rand.NextFloat(-10f, 10f)),
				Main.rand.NextVector2Circular(3f, 3f) + new Vector2(0f, -1f), Violet, 0.8f, 40, 0.95f, 0.03f).Emit();
	}

	public override void OnKill(int timeLeft) {
		if (!Main.dedServ) new RingParticle(Projectile.Center, Violet, 12f, 280f, 30).Emit();
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		int type = ModContent.NPCType<ThresholdGuardian>();
		if (NPC.AnyNPCs(type)) return;
		int index = NPC.NewNPC(Projectile.GetSource_FromThis(), (int)target.X, (int)target.Y, type, Target: Projectile.owner);
		if (index >= Main.maxNPCs) return;
		NetworkText name = Main.npc[index].GetTypeNetName();
		NetworkText cry = NetworkText.FromKey("Mods.Wispbound.Seal.Awaken");
		if (Main.netMode == NetmodeID.Server) {
			NetMessage.SendData(MessageID.SyncNPC, number: index);
			ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Announcement.HasAwoken", name), new Color(175, 75, 255));
			ChatHelper.BroadcastChatMessage(cry, Gold);
		}
		else {
			Main.NewText(Language.GetTextValue("Announcement.HasAwoken", name), new Color(175, 75, 255));
			Main.NewText(cry.ToString(), Gold);
		}
	}
}
