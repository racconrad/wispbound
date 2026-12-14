using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Content.NPCs.Guardians;

// She is never just her sprite: afterimages trail behind, motes circle her and sparks jump off.
public partial class StormGuardian
{
	private const int TrailLength = 12, TrailStep = 3;

	public override void SetStaticDefaults() {
		base.SetStaticDefaults();
		NPCID.Sets.TrailCacheLength[Type] = TrailLength;
		NPCID.Sets.TrailingMode[Type] = 0;
	}

	public override void PostAI() {
		if (Main.dedServ || !Main.rand.NextBool(IsFighting ? 3 : 8)) return;
		Vector2 off = Main.rand.NextVector2CircularEdge(34f, 34f);
		new SparkParticle(NPC.Center + off, off * 0.08f, Main.rand.NextBool() ? Element.Mid : Element.Light, 0.7f, 16).Emit();
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (NPC.IsABestiaryIconDummy) return true;
		Texture2D texture = Element.Fairy.Value;
		Rectangle source = NPC.frame;
		SpriteEffects effects = NPC.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		for (int i = TrailLength - 1; i >= TrailStep; i -= TrailStep) {
			if (NPC.oldPos[i] == Vector2.Zero) continue;
			float fade = 1f - i / (float)TrailLength;
			Color ghost = Color.Lerp(new Color(80, 150, 255), Element.Mid, fade) with { A = 0 };
			spriteBatch.Draw(texture, NPC.oldPos[i] + NPC.Size * 0.5f - screenPos, source, ghost * (fade * 0.7f * Appear * Reveal),
				0f, source.Size() * 0.5f, 1f, effects, 0f);
		}
		Vector2 center = NPC.Center - screenPos;
		float time = Main.GlobalTimeWrappedHourly * 2.4f;
		GuardianOrb.Glow(spriteBatch, center, Element, 34f * Reveal, 1f);
		GuardianOrb.Motes(spriteBatch, center, Element, 42f, time, false, 18, Reveal);
		base.PreDraw(spriteBatch, screenPos, drawColor);
		GuardianOrb.Motes(spriteBatch, center, Element, 42f, time, true, 18, Reveal);
		return false;
	}
}
