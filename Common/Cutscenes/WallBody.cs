using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Cutscenes;

/// <summary>The Wall of Flesh is not a strip: more of its flesh fills everything behind it.</summary>
public class WallBody : ModSystem
{
	// The sheet is 190 wide, but solid flesh only runs from 46 to 146.
	private const int Slice = 28, Margin = 44, Flesh = 104, Overlap = 8;

	public override void Load() {
		if (Main.dedServ) return;
		On_Main.DrawWOFBody += orig => {
			if (Main.wofNPCIndex >= 0 && Main.npc[Main.wofNPCIndex].active) Draw(Main.npc[Main.wofNPCIndex], orig);
			else orig();
		};
	}

	private static void Draw(NPC wall, On_Main.orig_DrawWOFBody strip) {
		Texture2D texture = TextureAssets.Wof.Value;
		SpriteEffects flip = wall.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		// Where the front strip's flesh ends at its back; the columns go on from there.
		float front = wall.position.X - (wall.direction > 0 ? 80f : 0f);
		float back = -wall.direction;
		float edge = front + (wall.spriteDirection == 1 ? texture.Width - Margin : Margin);
		// Whoever has got behind the Wall still has to see where they are.
		float opacity = (Main.LocalPlayer.Center.X - edge) * back > 0f ? 0.4f : 1f;
		int column = 0;
		for (float x = back < 0 ? edge - Flesh : edge; Visible(x, back); x += back * (Flesh - Overlap), column++)
			// Each column starts at a different height, so the lumps do not line up into stripes.
			if (x <= Main.screenPosition.X + Main.screenWidth && x + Flesh >= Main.screenPosition.X)
				Column(texture, x, Margin, Flesh, column * 52, 0.3f, opacity, flip, column + 1);
		// While it dies the front strip is drawn here too, so its burst sections can be left out.
		if (WallDying.Current(out _, out _)) Column(texture, front, 0, texture.Width, 0, 0f, 1f, flip);
		else strip();
	}

	// Like the game's own strip: from above the screen down past its bottom.
	private static void Column(Texture2D texture, float x, int margin, int width, int shift, float dim, float opacity, SpriteEffects flip, int grain = 0) {
		int frame = texture.Height / 3, shown = Main.wofDrawFrameIndex / 6 % 3;
		float top = Main.wofDrawAreaTop + (float)Math.Floor((Main.screenPosition.Y - frame - Main.wofDrawAreaTop) / frame) * frame - shift % frame;
		float bottom = Main.screenPosition.Y + Main.screenHeight + frame;
		for (float y = top; y < bottom; y += frame)
			for (int inside = 0; inside < frame; inside += Slice) {
				if (WallDying.Gone(y + inside + Slice / 2f, grain)) continue;
				Rectangle source = new(margin, shown * frame + inside, width, Math.Min(Slice, frame - inside));
				Color light = Lighting.GetColor((int)(x + width / 2f) / 16, (int)(y + inside) / 16);
				Main.spriteBatch.Draw(texture, new Vector2(x, y + inside) - Main.screenPosition, source,
					Color.Lerp(light, Color.Black, dim) * opacity, 0f, Vector2.Zero, 1f, flip, 0f);
			}
	}

	// Columns run on until they have left the screen on the far side.
	private static bool Visible(float x, float back) =>
		back < 0 ? x + Flesh > Main.screenPosition.X : x < Main.screenPosition.X + Main.screenWidth;
}
