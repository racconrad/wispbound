using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Content.Projectiles.Boss;

namespace Wispbound.Content.NPCs.Boss
{
	// The charge, and the smoke and fire it and the body give off.
	public partial class ElderWisp
	{
		private const int ChargeLead = 50, ChargeAim = 56, ChargeRun = 16, ChargeRest = 46, ChargeCycle = ChargeAim + ChargeRun + ChargeRest;
		private int Runs => SecondPhase ? 4 : 3;

		// True while the body is actually lunging, from the tick it launches until it drops its speed.
		internal bool Dashing => Attack == Charge && Timer >= ChargeLead && Timer < ChargeLead + ChargeCycle * Runs
			&& (Timer - ChargeLead) % ChargeCycle >= ChargeAim && (Timer - ChargeLead) % ChargeCycle < ChargeAim + ChargeRun;

		// The specter circles out to a distance, flashes a line at where the player will be, and drives through it.
		private bool Charging(Player player) {
			float t = Timer - ChargeLead;
			if (t < 0f) {
				Follow(player, new Vector2(320f, -140f), 0.05f);
				return false;
			}
			float c = t % ChargeCycle;
			if (t >= ChargeCycle * Runs) {
				NPC.velocity *= 0.9f;
				return t >= ChargeCycle * Runs + 20;
			}
			if (c < ChargeAim) {
				Vector2 away = (NPC.Center - player.Center).SafeNormalize(Vector2.UnitX);
				Vector2 goal = player.Center + away * 340f + new Vector2(0f, -80f);
				NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.14f, 0.25f);
				if (c == ChargeAim - 26 && Authority) {
					mark = player.Center + player.velocity * 9f;
					NPC.netUpdate = true;
				}
				if (c >= ChargeAim - 26 && !Main.dedServ) {
					ElderFx.Inhale(NPC.Center, 130f, 3, SecondPhase);
					for (int i = 1; i <= 6; i++)
						Telegraph(Vector2.Lerp(NPC.Center, mark, i / 6f) + Main.rand.NextVector2Circular(6f, 6f), Vector2.Zero);
					if (c == ChargeAim - 26) new RingParticle(NPC.Center, SecondPhase ? BossColors.ElderViolet : BossColors.ElderTeal, 90f, 6f, 14).Emit();
				}
			}
			else if (c < ChargeAim + ChargeRun) {
				if (c == ChargeAim) {
					NPC.velocity = (mark - NPC.Center).SafeNormalize(Vector2.UnitX) * (SecondPhase ? 27f : 22f);
					SoundEngine.PlaySound(SoundID.NPCDeath6 with { Pitch = 0.25f, Volume = 0.7f }, NPC.Center);
					ElderFx.Blast(NPC.Center, SecondPhase, 1.4f);
				}
				Trail();
			}
			else {
				NPC.velocity *= 0.85f;
				if (c == ChargeAim + ChargeRun && !Main.dedServ) ElderFx.Blast(NPC.Center, SecondPhase, 1.1f);
				if (c == ChargeAim + ChargeRun && SecondPhase && Authority) Spawn<LanternPulse>(NPC.Center);
			}
			return false;
		}

		// A smear of dark smoke and cold fire along the run.
		private void Trail() {
			if (Main.dedServ) return;
			Color fire = SecondPhase ? BossColors.ElderViolet : BossColors.ElderTeal;
			for (int i = 0; i < 4; i++)
				new SmokeParticle(NPC.Center + Main.rand.NextVector2Circular(34f, 50f), -NPC.velocity * 0.05f, new Color(14, 10, 26) * ElderFx.Shade, 1f, 2.6f, 34).Emit();
			new GlowParticle(NPC.Center, Vector2.Zero, fire, 1.1f, 14).Emit();
			ElderFx.Trail(NPC.Center + Main.rand.NextVector2Circular(24f, 36f), NPC.velocity, SecondPhase, 5);
			ElderFx.Glow(NPC.Center, SecondPhase, 2.2f);
			new SparkParticle(NPC.Center + Main.rand.NextVector2Circular(30f, 40f), -NPC.velocity * 0.15f, fire, 0.9f, 14).Emit();
		}

		// Phase 2 begins with the fire tearing out of it.
		private void PhaseBurst() {
			if (Main.dedServ) return;
			for (int i = 0; i < 40; i++)
				new SmokeParticle(NPC.Center, Main.rand.NextVector2Circular(6f, 6f), new Color(30, 14, 46) * ElderFx.Shade, 1f, 3f, 60).Emit();
			// the lantern's fire turns: a flash, three violet shock rings and a wheel of flame thrown off the body
			VfxShake.At(NPC.Center, 6f, 0.6f, 1400f);
			new RoundGlowParticle(NPC.Center, Vector2.Zero, Color.White, 3f, 14).Emit();
			for (int r = 0; r < 3; r++)
				new RingParticle(NPC.Center, r == 1 ? Color.White : BossColors.ElderViolet, 10f, 180f + r * 90f, 26 + r * 8).Emit();
			for (int i = 0; i < 24; i++)
				ElderFx.Cone(NPC.Center, (i * MathHelper.TwoPi / 24f).ToRotationVector2(), 0.1f, 2, 9f, true);
		}

		// A living shroud of dark smoke curls off the coat; it turns violet and thicker in phase 2.
		private void DarkAura() {
			if (Main.dedServ) return;
			// while the specter hides, the shroud pours from the lantern instead
			Vector2 origin = Hidden ? LanternPos + new Vector2(0f, -20f) : NPC.Center;
			int count = SecondPhase ? 4 : 3;
			for (int i = 0; i < count; i++) {
				Vector2 at = origin + new Vector2(Main.rand.NextFloat(-52f, 52f), Main.rand.NextFloat(-30f, 80f));
				Color smoke = SecondPhase ? new Color(40, 18, 60) : new Color(14, 12, 22);
				new SmokeParticle(at, new Vector2(Main.rand.NextFloat(-0.4f, 0.4f), -Main.rand.NextFloat(0.6f, 1.4f)), smoke * ElderFx.Shade,
					0.8f, 2.2f, 50).Emit();
			}
			if (SecondPhase && Main.rand.NextBool(3))
				new GlowParticle(NPC.Center + Main.rand.NextVector2Circular(40f, 60f), new Vector2(0f, -1.5f), BossColors.ElderViolet, 0.45f, 30).Emit();
		}
	}
}
