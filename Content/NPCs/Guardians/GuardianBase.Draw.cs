using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

public abstract partial class GuardianBase
{
	private void Shine() {
		if (Main.dedServ) return;
		Lighting.AddLight(NPC.Center, Element.Mid.ToVector3() * 0.9f);
		Condense();
		if (!VfxArt.Visible(NPC.Center, 200f)) return;

		if (State == Serene) {
			// Pixie dust: a soft pair of lights that fall behind her.
			if (Main.rand.NextBool(2)) new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(9f, 9f),
				new Vector2(Main.rand.NextFloat(-0.25f, 0.25f), Main.rand.NextFloat(0.4f, 0.9f)), Element.Light, 0.4f, 44).Emit();
			if (Main.rand.NextBool(5)) new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(12f, 12f),
				new Vector2(0f, Main.rand.NextFloat(0.3f, 0.7f)), Element.Mid, 0.7f, 38, 0.98f, 0.02f).Emit();
		}
		else if (Main.rand.NextBool(6)) new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(20f, 20f), -Vector2.UnitY * 0.4f, Element.Light, 0.45f, 30).Emit();
		if (NPC.velocity.LengthSquared() > 2f && Main.GameUpdateCount % 2 == 0) {
			Vector2 behind = NPC.Center + Main.rand.NextVector2Circular(14f, 14f);
			Vector2 drift = -NPC.velocity * 0.12f + Main.rand.NextVector2Circular(0.6f, 0.6f);
			switch (Element.Shape) {
				case MoteShape.Leaf: new RoundGlowParticle(behind, drift, Element.Mid, 0.5f, 30, 0.95f, 0.03f).Emit(); break;
				case MoteShape.Bubble: new RingParticle(behind, Element.Light, 2f, 7f, 28) { Velocity = drift }.Emit(); break;
				default: new RoundGlowParticle(behind, drift, Element.Mid, 0.9f, 22, 0.94f, -0.05f).Emit(); break;
			}
		}
		if (State == Serene && NPC.ai[3] > 0f) {
			NPC victim = Main.npc[(int)NPC.ai[1]];
			for (int i = 0; i < 3; i++)
				new RoundGlowParticle(Vector2.Lerp(NPC.Center, victim.Center, Main.rand.NextFloat()), Vector2.Zero, Element.Light, 0.6f, 14).Emit();
		}
	}

	private void ScreamBurst() {
		if (Main.dedServ) return;
		new RingParticle(NPC.Center, Element.Light, 12f, 150f, 26).Emit();
		new RingParticle(NPC.Center, Element.Mid, 6f, 100f, 34).Emit();
		for (int i = 0; i < 18; i++)
			new RoundGlowParticle(NPC.Center, (i * MathHelper.TwoPi / 18f).ToRotationVector2() * 7f, Element.Mid, 1.2f, 22).Emit();
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (NPC.IsABestiaryIconDummy) return true;
		CastPose pose = CastPose.Of(charge, recoilLeft / (float)RecoilTicks, aim);
		Vector2 center = NPC.Center - screenPos + pose.Offset;
		float reveal = Reveal;
		if (reveal < 1f) SpiritCore(spriteBatch, center, Appear * (1f - reveal));
		if (reveal > 0f) {
			// the true form condenses around the core in a white flash that cools to its element
			Color flash = Color.Lerp(Color.White, Element.Light * pose.Flash, reveal);
			GuardianOrb.Fairy(spriteBatch, Element.Fairy.Value, center, NPC.frame.Y / NPC.frame.Height,
				NPC.spriteDirection, NPC.velocity.X * 0.02f, Main.npcFrameCount[Type], Appear * reveal, flash);
		}
		return false;
	}

	// 0 while serene (spirit form), rising through the scream, 1 once fighting in the true form.
	protected float Reveal => State switch {
		Serene => 0f,
		Screaming => MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp((NPC.ai[1] - 15f) / 35f, 0f, 1f)),
		_ => 1f
	};

	// The spirit form: the guardian's own core, bobbing and breathing inside a small sphere of element motes.
	private void SpiritCore(SpriteBatch batch, Vector2 center, float opacity) {
		float time = Main.GlobalTimeWrappedHourly * 2f + NPC.whoAmI;
		float pulse = 1f + 0.1f * MathF.Sin(time * 2.2f);
		center.Y += MathF.Sin(time * 1.3f) * 3f;
		Texture2D core = ModContent.Request<Texture2D>($"Wispbound/Content/NPCs/Guardians/{Element.Name}Guardian_Core").Value;
		GuardianOrb.Glow(batch, center, Element, 16f * opacity, pulse);
		GuardianOrb.Motes(batch, center, Element, 22f, time, false, 10, 0.8f * opacity);
		batch.Draw(core, center, null, Color.White * opacity, 0f, core.Size() * 0.5f, 1f, SpriteEffects.None, 0f);
		GuardianOrb.Motes(batch, center, Element, 22f, time, true, 10, 0.8f * opacity);
	}
}
