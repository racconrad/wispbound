using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Content.NPCs.Fae.Unseelie;

namespace Wispbound.Common.Vanilla.Looks;

// Draws the "_Glow" layer of a creature at full brightness, so only its eyes and crystals show in the dark.
public class CreatureGlow : GlobalNPC
{
	public override bool AppliesToEntity(NPC npc, bool lateInstantiation) =>
		lateInstantiation && npc.ModNPC?.Mod == Mod && ModContent.HasAsset(npc.ModNPC.Texture + "_Glow")
		// It fades out with distance, so it draws its own.
		&& npc.ModNPC is not ShroudFae;

	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		Texture2D glow = ModContent.Request<Texture2D>(npc.ModNPC.Texture + "_Glow").Value;
		// Same spot the game draws the sprite: bottom of the frame 4px under the hitbox.
		Vector2 at = npc.Bottom - screenPos + new Vector2(0f, 4f + npc.gfxOffY + npc.ModNPC.DrawOffsetY - npc.frame.Height * npc.scale * 0.5f);
		SpriteEffects flip = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		spriteBatch.Draw(glow, at, npc.frame, Color.White * npc.Opacity, npc.rotation, npc.frame.Size() * 0.5f, npc.scale, flip, 0f);
	}
}
