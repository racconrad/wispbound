using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Content.NPCs.Marble.Serpent;

internal static class SerpentArt
{
	// Vanilla hangs a sprite from the hitbox's feet, which pulls a turning chain apart: each piece turns about its own joint.
	public static bool Draw(NPC npc, SpriteBatch batch, Vector2 screenPos, Color color, float joint) {
		Texture2D texture = TextureAssets.Npc[npc.type].Value;
		Vector2 origin = new(texture.Width / 2f, joint);
		batch.Draw(texture, npc.Center - screenPos, npc.frame, color, npc.rotation, origin, npc.scale, SpriteEffects.None, 0f);
		return false;
	}

	public static void Crumble(NPC npc) {
		for (int i = 0; i < (npc.life > 0 ? 3 : 14); i++) Dust.NewDust(npc.position, npc.width, npc.height, Terraria.ID.DustID.Marble);
	}
}
