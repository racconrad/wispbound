using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

public partial class ThresholdGuardian
{
	// Gold fractures open from her heart as the end nears.
	private void DrawCracks(SpriteBatch batch, Vector2 center) {
		float k = NPC.ai[1] / DeathTicks;
		for (int c = 0; c < 10; c++) {
			Vector2 from = center;
			float heading = c * MathHelper.TwoPi / 10f + c * 0.23f;
			for (int step = 0; step < 6; step++) {
				float len = Math.Clamp(k * 6f * 34f - step * 34f, 0f, 34f);
				if (len < 2f) break;
				Vector2 to = from + (heading + MathF.Sin(c * 5.1f + step * 3.7f) * 0.7f).ToRotationVector2() * len;
				VfxArt.Line(batch, from, to, Gold, 8f - step, 0.3f);
				VfxArt.Line(batch, from, to, Pale, 2f, 0.9f);
				from = to;
			}
		}
	}

	private static readonly (GuardianElement Element, float Radius, float Spin, int Count)[] Shells = {
		(GuardianElement.Desert, 62f, 1.5f, 16), (GuardianElement.Ocean, 80f, -1.15f, 18),
		(GuardianElement.Forest, 98f, 0.85f, 18), (GuardianElement.Holy, 118f, -0.6f, 26)
	};
	private void ScreamBurst() {
		if (Main.dedServ) return;
		VfxShake.BossPhase(NPC.Center);
		for (int i = 0; i < Shells.Length; i++) {
			new RingParticle(NPC.Center, Shells[i].Element.Mid, 10f, 130f + i * 45f, 26 + i * 5).Emit();
			for (int j = 0; j < 10; j++)
				new RoundGlowParticle(NPC.Center, Main.rand.NextVector2Circular(11f, 11f), Shells[i].Element.Mid, 1.3f, 26).Emit();
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (NPC.IsABestiaryIconDummy) return true;
		Vector2 center = NPC.Center - screenPos;
		float fade = State == Leaving ? 1f - NPC.ai[1] / LeaveTicks : 1f;
		DrawGlow(spriteBatch, center, screenPos, fade);
		// While she falls the sprite trembles harder as the end nears.
		Vector2 shake = IsDying ? Main.rand.NextVector2Circular(1f, 1f) * (1f + NPC.ai[1] / DeathTicks * 5f) : Vector2.Zero;
		Vector2 body = center + shake + new Vector2(0f, MathF.Sin(Main.GlobalTimeWrappedHourly * 2.6f) * 5f);
		float lean = MathHelper.Clamp(NPC.velocity.X * 0.025f, -0.3f, 0.3f);
		Texture2D texture = TextureAssets.Npc[Type].Value;
		int frame = NPC.frame.Y / NPC.frame.Height;
		// Hops and dodges leave her fading copies behind.
		if (NPC.velocity.LengthSquared() > 16f)
			for (int i = 3; i >= 1; i--)
				GuardianOrb.Fairy(spriteBatch, texture, body - NPC.velocity * (i * 1.6f), frame, 1, lean, Main.npcFrameCount[Type], fade * 0.3f / i);
		CastPose pose = CastPose.Of(Gather, Spent, aim);
		Color flash = (LastCast >= 0 && Spent > 0f ? ElementColor(LastCast) : ElementColor((int)NPC.ai[2])) * pose.Flash;
		GuardianOrb.Fairy(spriteBatch, texture, body + pose.Offset, frame, 1, lean, Main.npcFrameCount[Type], fade, flash);
		if (IsDying) DrawCracks(spriteBatch, center);
		return false;
	}

}
