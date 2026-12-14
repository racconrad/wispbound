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
	// Each attack moves the specter and fires the spawns; the lantern pose itself lives in ElderWisp.Lantern.cs.
	public partial class ElderWisp
	{
		private const int SkullGap = 60, BreathGap = 44;
		private int Count => SecondPhase ? 4 : 3;
		private bool Authority => Main.netMode != NetmodeID.MultiplayerClient;

		// The specter drifts behind and above the player, never on top of them.
		private void Follow(Player player, Vector2 offset, float speed = 0.03f) {
			Vector2 goal = player.Center + new Vector2(offset.X * (NPC.Center.X < player.Center.X ? -1f : 1f), offset.Y);
			NPC.velocity = Vector2.Lerp(NPC.velocity, (goal - NPC.Center) * 0.04f, speed * 3f);
		}

		private bool Hiding(Player player) {
			NPC.velocity = Vector2.Lerp(NPC.velocity, (lantern + new Vector2(0f, -90f) - NPC.Center) * 0.05f, 0.1f);
			int step = SecondPhase ? 60 : 70;
			float t = Timer - Windup;
			if (t >= -20f && t < step * Count && t % step >= step - 20 && !Main.dedServ)
				Telegraph(LanternPos + Main.rand.NextVector2Circular(14f, 14f), new Vector2(0f, -1.5f));
			if (t >= 0f && t < step * Count && t % step == step - 1 && Authority) {
				Spawn<ElderGhost>(LanternPos + new Vector2(0f, -30f), SecondPhase ? 1f : 0f, velocity: -Vector2.UnitY * 3f);
			}
			return t >= step * Count + 20;
		}

		// The lantern whirls on its chain around the body, then is flung at where the player stood and leaves fire there.
		private bool Swinging(Player player) {
			float t = Timer - Windup;
			if (t < SpinTicks) {
				Follow(player, new Vector2(0f, -130f), 0.04f);
				if (Authority && t == SpinTicks - 28) {
					mark = player.Center;
					NPC.netUpdate = true;
				}
			}
			else {
				NPC.velocity *= 0.9f;
			}
			if (t > SpinTicks - 28 && t < SpinTicks + ThrowTicks && !Main.dedServ && Timer % 3 == 0)
				Telegraph(mark + Main.rand.NextVector2Circular(24f, 10f), -Vector2.UnitY * 1.5f);
			if (t == SpinTicks - 28 || t == SpinTicks / 2) BossAudio.Play(BossAudio.LanternSwing, LanternPos);
			if (t == SpinTicks + ThrowTicks) {
				BossAudio.Play(BossAudio.ElderWispLantern with { Pitch = 0.1f }, LanternPos);
				if (Authority) {
					for (int side = -1; side <= 1; side += 2)
						Spawn<LanternFlame>(LanternPos + new Vector2(side * 60f, 0f));
					Spawn<LanternPulse>(LanternPos);
				}
			}
			return t >= SpinTicks + ThrowTicks + LandTicks + ReturnTicks;
		}

		// A few skulls, one at a time, out of the open lantern.
		private bool Summoning(Player player) {
			Follow(player, new Vector2(260f, -200f));
			float t = Timer - Windup;
			if (t >= 0f && t % SkullGap == 0 && t < SkullGap * Count && Authority) {
				Spawn<LanternSkull>(LanternPos, 0f, (t / SkullGap + step) % 4, velocity: LanternPos.DirectionTo(player.Center).RotatedByRandom(0.3f) * 5f);
				Spawn<LanternPulse>(LanternPos);
			}
			return t >= SkullGap * Count + 50;
		}

		// After every attack it stops, the lantern at its side: the time to hit it.
		private bool Resting(Player player) {
			Follow(player, new Vector2(240f, -150f), 0.02f);
			// How long it drifts depends on what it just did: a fan of flames flows on, lingering skulls need room.
			int pause = previous switch { Breath => 35, Swing => 55, Hands => 65, Charge => 70, Whirl => 90, Skulls => 105, _ => 45 };
			return Timer >= (SecondPhase ? pause * 3 / 4 : pause);
		}

		// Now and then the lantern spits fire at the player: fans of flames that fall and burn where they land.
		private bool Breathing(Player player) {
			Follow(player, new Vector2(280f, -190f));
			float t = Timer - Windup;
			if (t > -40f && t < 0f && !Main.dedServ && Timer % 4 == 0)
				Telegraph(LanternPos + Main.rand.NextVector2Circular(10f, 10f), LanternPos.DirectionTo(player.Center) * 3f);
			int volleys = SecondPhase ? 4 : 3;
			if (t >= 0f && t % BreathGap == 0 && t < BreathGap * volleys && Authority) {
				SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.4f }, LanternPos);
				int flames = SecondPhase ? 5 : 3;
				Vector2 aim = LanternPos.DirectionTo(player.Center);
				for (int i = 0; i < flames; i++) {
					Vector2 toss = aim.RotatedBy((i - (flames - 1) / 2f) * 0.3f) * 7f + new Vector2(0f, -3f);
					Spawn<LanternFlame>(LanternPos, 1f, velocity: toss);
				}
			}
			return t >= BreathGap * volleys + 40;
		}

		// The hands attack on their own (ElderHand); the body keeps its distance above the player and the lantern
		// stays on the ground, where it flares now and then after a warning.
		private bool HoverForHands(Player player) {
			NPC.velocity = (player.Center + new Vector2(0f, -250f) - NPC.Center) * 0.05f;
			if (Timer % 120 >= 90 && Timer % 120 < 120 && !Main.dedServ)
				new RingParticle(LanternPos, BossColors.ElderTeal, 4f, 130f * (Timer % 120 - 89f) / 30f, 6).Emit();
			if (Timer % 120 == 119 && Authority) Spawn<LanternPulse>(LanternPos);
			return Timer >= ElderHand.Length(SecondPhase);
		}

		private void Telegraph(Vector2 position, Vector2 velocity) {
			Dust dust = Dust.NewDustPerfect(position, DustID.BlueFairy, velocity, 0, default, 1.4f);
			dust.noGravity = true;
		}

		private void Spawn<T>(Vector2 position, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f, Vector2 velocity = default) where T : ModProjectile {
			Projectile.NewProjectile(NPC.GetSource_FromAI(), position, velocity,
				ModContent.ProjectileType<T>(), AttackDamage, 0f, Main.myPlayer, ai0, ai1, ai2);
		}
	}
}
