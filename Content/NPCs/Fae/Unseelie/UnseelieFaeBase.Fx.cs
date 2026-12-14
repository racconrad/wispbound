using Microsoft.Xna.Framework;
using Terraria;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Fae.Unseelie;

// What makes a fae read as a magical creature: pixie dust off the wings, twinkles, a dark shade under the glow,
// a streak while she charges, and motes of her own element.
public abstract partial class UnseelieFaeBase
{
	protected virtual void ElementMote(Vector2 at) { }

	private void Sparkle() {
		if (!VfxArt.Visible(NPC.Center, 200f)) return;
		Vector2 wing = NPC.Center + Main.rand.NextVector2Circular(10f, 8f);
		if (Main.rand.NextBool(3))
			new RoundGlowParticle(wing, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(0.3f, 0.9f)) - NPC.velocity * 0.1f,
				GlowColor, 0.45f, 40, 0.97f).Emit();
		if (Main.rand.NextBool(7))
			new RoundGlowParticle(NPC.Center + Main.rand.NextVector2Circular(18f, 18f), Vector2.Zero, Color.White, 0.35f, 14, 1f).Emit();
		if (Main.rand.NextBool(9))
			new SmokeParticle(NPC.Center + Main.rand.NextVector2Circular(8f, 8f), -NPC.velocity * 0.05f, Color.Lerp(GlowColor, Color.Black, 0.85f), 0.3f, 1f, 30).Emit();
		if (Main.rand.NextBool(5)) ElementMote(wing);
		bool charging = NPC.ai[0] >= 144f && NPC.velocity.LengthSquared() > 16f;
		if (charging && Main.GameUpdateCount % 2 == 0)
			new RibbonParticle(NPC.Center, -NPC.velocity * 0.15f, GlowColor, 6f, 18, Main.rand.NextFloat(-0.05f, 0.05f)).Emit();
		// the wind-up gathers light into her before she strikes
		if (NPC.ai[0] is >= 120f and < 144f) {
			Vector2 from = NPC.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * 40f;
			new RoundGlowParticle(from, (NPC.Center - from) / 10f, GlowColor, 0.5f, 10, 1f).Emit();
		}
	}
}
