using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// How she shouts, how she falls and how she leaves.
public partial class ThresholdGuardian
{
	private const int DeathTicks = 180, LeaveTicks = 150;
	private static readonly Color Gold = new(255, 214, 110), Pale = new(255, 248, 225);

	private bool IsDying => State == Dying;

	private static void Say(string key) {
		NetworkText text = NetworkText.FromKey(key);
		if (Main.netMode == NetmodeID.Server) ChatHelper.BroadcastChatMessage(text, Gold);
		else if (Main.netMode == NetmodeID.SinglePlayer) Main.NewText(text.ToString(), Gold);
	}

	// She does not drop: her life holds at 1 while the fall plays, and only the last tick of it kills her.
	public override bool CheckDead() {
		if (IsDying && NPC.ai[1] >= DeathTicks) return true;
		if (!IsDying) {
			NPC.ai[0] = Dying;
			NPC.ai[1] = NPC.ai[3] = 0f;
			NPC.netUpdate = true;
			Say("Mods.Wispbound.Seal.Dying");
		}
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		return false;
	}

	private void Die() {
		int t = (int)++NPC.ai[1];
		NPC.life = 1;
		NPC.dontTakeDamage = true;
		NPC.velocity *= 0.9f;
		if (!Main.dedServ) {
			float k = t / (float)DeathTicks;
			Lighting.AddLight(NPC.Center, 1.6f * (0.6f + k), 1.3f * (0.6f + k), 0.9f);
			VfxShake.At(NPC.Center, 1f + 7f * k, 0.3f, 1400f);
			if (t % 14 == 0) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f + k * 0.9f, Volume = 0.8f }, NPC.Center);
				new RingParticle(NPC.Center, t % 28 == 0 ? Gold : Pale, 10f, 90f + t * 0.8f, 26).Emit();
			}
			for (int i = 0; i < 2; i++)
				new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(50f, 50f), Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(1f, 3f + 5f * k),
					Main.rand.NextBool() ? Gold : Pale, 0.7f, 40).Emit();
			if (t % 45 == 0) Shed(2, false);
		}
		if (t != DeathTicks) return;
		Finale();
		if (Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.dontTakeDamage = false;
		NPC.life = 0;
		NPC.checkDead();
	}

	// The last tick: everything she was is released at once.
	private void Finale() {
		SoundEngine.PlaySound(SoundID.Item122 with { Volume = 1.2f }, NPC.Center);
		if (Main.dedServ) return;
		VfxShake.BossPhase(NPC.Center);
		for (int i = 0; i < 5; i++)
			new RingParticle(NPC.Center, i % 2 == 0 ? Gold : Pale, 10f, 220f + i * 90f, 30 + i * 8).Emit();
		for (int i = 0; i < 60; i++)
			new RoundGlowParticle(NPC.Center, Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 14f),
				i % 3 == 0 ? Pale : Shells[i % Shells.Length].Element.Mid, 1.2f, 50, 0.96f).Emit();
	}

	// She rises in a column of light and dissolves.
	private void Leave() {
		int t = (int)++NPC.ai[1];
		NPC.dontTakeDamage = true;
		NPC.velocity = new Vector2(NPC.velocity.X * 0.95f, -0.4f - t * 0.03f);
		if (t == 1) Say("Mods.Wispbound.Seal.Leaving");
		if (!Main.dedServ) {
			Lighting.AddLight(NPC.Center, 1.4f, 1.2f, 0.8f);
			if (t % 16 == 0) new RingParticle(NPC.Center, Gold, 10f, 120f + t, 26).Emit();
			new RoundGlowParticle(NPC.Center + new Vector2(Main.rand.NextFloat(-40f, 40f), Main.rand.NextFloat(0f, 80f)), new Vector2(0f, -Main.rand.NextFloat(1f, 4f)),
				Main.rand.NextBool() ? Gold : Pale, 0.8f, 40).Emit();
			if (t == LeaveTicks - 1) Finale();
		}
		if (t < LeaveTicks || Main.netMode == NetmodeID.MultiplayerClient) return;
		NPC.active = false;
		if (Main.netMode == NetmodeID.Server) NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
	}

	// Her cast is a shout: the voice, a shock ring and, now and then, the words.
	private void Shout() {
		SoundEngine.PlaySound(SoundID.ForceRoarPitched with { Pitch = 0.1f + Phase * 0.12f, Volume = 0.9f }, NPC.Center);
		if (Main.dedServ) return;
		VfxShake.At(NPC.Center, 2f + Phase, 0.4f, 1200f);
		new RingParticle(NPC.Center, Gold, 20f, 150f + Phase * 40f, 22).Emit();
		ReleaseBurst();
		if (Main.rand.NextBool(2))
			CombatText.NewText(NPC.Hitbox, Gold, Language.GetTextValue("Mods.Wispbound.Seal.Shout" + Main.rand.Next(4)), true);
	}
}
