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
	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (formAlpha <= 0.01f)
			return false;
		int state = State;
		if (Shadowed)
			DrawShadows(spriteBatch, screenPos, state);
		float pulse = 0.65f + 0.35f * MathF.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI);
		SovereignArt.Draw(spriteBatch, screenPos, NPC.Center, ArtPath, state, drawRot, SpriteEffects.None,
			state == SovereignRules.Broken ? pulse * 0.6f : pulse, formAlpha);
		SovereignArt.Flash(spriteBatch, screenPos, NPC.Center, ArtPath, state, drawRot, Math.Max(flash * 0.8f, pop * 3f));
		DrawExtra(spriteBatch, screenPos);
		return false;
	}

	private void DrawShadows(SpriteBatch spriteBatch, Vector2 screenPos, int state) {
		float height = floorY - NPC.Center.Y;
		if (floorY > 0f && height is > 0f and < 520f)
			SovereignArt.GroundShadow(spriteBatch, screenPos, new Vector2(NPC.Center.X, floorY),
				NPC.width * 0.5f * (1f - height / 900f) + 6f, 0.5f * (1f - height / 520f) * formAlpha);
		for (int i = 0; i < TrailLength; i++) {
			float away = Math.Clamp((Vector2.Distance(trail[i], NPC.Center) - 14f) / 90f, 0f, 1f);
			float alpha = away * 0.5f * (1f - i / (float)TrailLength) * formAlpha;
			if (alpha > 0.02f)
				SovereignArt.Shade(spriteBatch, screenPos, trail[i], ArtPath, state, drawRot, alpha);
		}
	}

	protected virtual void DrawExtra(SpriteBatch spriteBatch, Vector2 screenPos) { }
}
