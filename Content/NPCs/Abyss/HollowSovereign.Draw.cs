using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Wispbound.Content.NPCs.Abyss
{
	public partial class HollowSovereign
	{
		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (NPC.IsABestiaryIconDummy) {
				return true;
			}
			int state = SovereignRules.DamageState(NPC.life, NPC.lifeMax);
			float pulse = 0.7f + 0.3f * MathF.Sin(Main.GlobalTimeWrappedHourly * 2.2f);
			SovereignArt.Draw(spriteBatch, screenPos, NPC.Center, Texture, state, tilt, SpriteEffects.None,
				state == SovereignRules.Broken ? pulse * 0.6f : pulse, NPC.Opacity);
			SovereignArt.Flash(spriteBatch, screenPos, NPC.Center, Texture, state, tilt, flash * 0.7f);
			return false;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.dedServ) {
				return;
			}
			if (NPC.life > 0) {
				// The chest answers each blow: a flash, a shove and a tilt toward the side it came from.
				flash = 1f;
				NPC.velocity.X += hit.HitDirection * 1.5f;
				tilt += hit.HitDirection * 0.04f;
				return;
			}
			SovereignShade.Release(NPC.Center, Texture, tilt, NPC.width, NPC.height);
			SovereignScrap.Spill(NPC, Terraria.ModLoader.ModContent.GoreType<SovereignChestGore>());
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.ModNPC is SovereignPiece piece && (int)other.ai[0] == NPC.whoAmI) {
					SovereignScrap.Spill(other, piece.ScrapType);
				}
			}
		}
	}
}
