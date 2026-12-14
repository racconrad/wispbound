using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Audio;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Abyss;

public abstract partial class SovereignPiece
{
	// Each piece forms where it belongs: it fades in out of gathering fragments and settles slowly into its slot.
	private void Form(HollowSovereign master) {
		float t = SovereignRules.Arrival(Kind, master.Timer);
		NPC.dontTakeDamage = true;
		strike = false;
		vel = Vector2.Zero;
		NPC.Center = Rest(master) + FormFrom * (1f - t);
		drawRot = FormSpin * (1f - t);
		Array.Fill(trail, NPC.Center);
		formAlpha = t <= 0f ? 0f : Math.Clamp(t * 1.6f, 0f, 1f) * (t < 1f ? 0.82f + 0.18f * MathF.Sin(master.Timer * 0.7f) : 1f);
		if (master.Timer == SovereignRules.EyesTick)
			pop = 0.1f;
		pop *= 0.9f;
		if (t <= 0f)
			return;
		if (t < 1f) {
			if (!Main.dedServ && master.Timer % 2 == 0) {
				SovereignFx.Gather(NPC.Center, Main.rand.NextFloat(60f, 150f) * (1.3f - t), SovereignFx.Cyan);
			}
			if (master.Timer % 8 == 0)
				SovereignSignature.Burst(Kind, NPC.Center, 0.35f);
			Lighting.AddLight(NPC.Center, 0.1f * t, 0.3f * t, 0.4f * t);
		}
		else if (NPC.localAI[0] == 0f) {
			NPC.localAI[0] = 1f;
			Land();
		}
	}

	private void Land() {
		pop = 0.14f;
		if (Main.dedServ)
			return;
		BossAudio.Play(BossAudio.SovereignAssemble, NPC.Center);
		VfxShake.Cue(NPC.Center);
		SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
		SovereignSignature.Burst(Kind, NPC.Center, 2.2f);
	}

	// A piece crossing into a worse damage state cracks open: a flash, splinters and a jolt through the whole armour.
	private void Cracked(HollowSovereign master) {
		flash = 1f;
		pop = 0.1f;
		master.Recoil(new Vector2(0f, -3f));
		if (Main.dedServ)
			return;
		SovereignShade.Pulse(NPC.Center, ArtPath, State, drawRot);
		BossAudio.Play(BossAudio.SovereignBreak, NPC.Center);
		VfxShake.Cue(NPC.Center);
		SovereignSignature.Burst(Kind, NPC.Center, 1.8f);
		SovereignFx.Cracks(NPC.Bottom, 0.6f);
	}
}
