using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Wispbound.Common.Vfx.Kit;
using Wispbound.Common.Vfx;

namespace Wispbound.Content.NPCs.Boss
{
	public partial class ElderWisp
	{
		// The specter is a dim shape behind its lantern (NPC.localAI[3] is the fade); the lantern is drawn by ElderLanternBody.
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (NPC.IsABestiaryIconDummy || lantern == Vector2.Zero) {
				return true;
			}
			float fade = NPC.localAI[3];
			// the eyes burn under the brim
			Color eye = SecondPhase ? BossColors.ElderViolet : new Color(120, 200, 255);
			float pulse = (0.7f + 0.3f * MathF.Sin(Main.GameUpdateCount * 0.12f)) * EyeFade * fade * 1.4f;
			for (int side = -1; side <= 1; side += 2)
				Common.Vfx.Kit.PixelShapes.Disc(spriteBatch, NPC.Center + new Vector2(side * 10f, -36f), 4f, eye with { A = 0 } * MathF.Min(1f, pulse));
			if (IsDying) {
				DrawDeath(spriteBatch, screenPos);
				return false;
			}
			SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			spriteBatch.Draw(TextureAssets.Npc[Type].Value, NPC.Center - screenPos, NPC.frame, Color.White * fade, 0f,
				NPC.frame.Size() * 0.5f, NPC.scale, effects, 0f);
			return false;
		}
	}
}
