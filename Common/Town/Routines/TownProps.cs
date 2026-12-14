using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Town.Routines;

/// <summary>The game's own items and dust around a busy townsperson.</summary>
internal static class TownProps
{
	public static void Sparkle(NPC npc, in Activity activity) {
		if (activity.Dust < 0 || !Main.rand.NextBool(10)) return;
		Vector2 at = npc.Center + new Vector2(npc.direction * Main.rand.NextFloat(10f, 24f), Main.rand.NextFloat(-8f, 8f));
		Dust dust = Dust.NewDustPerfect(at, activity.Dust, new Vector2(0f, -0.6f));
		dust.noGravity = true;
	}

	public static void DrawHeld(NPC npc, in Activity activity, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		int item = activity.Where == Place.Here && activity.Emote < 0 ? Activities.Of(npc.type).Item : activity.Item;
		if (item <= 0) return;
		Main.instance.LoadItem(item);
		Texture2D texture = TextureAssets.Item[item].Value;
		// Animated items stack their frames; show the first one.
		Rectangle frame = Main.itemAnimations[item]?.GetFrame(texture) ?? texture.Frame();
		Vector2 hand = npc.Center + new Vector2(npc.direction * 12f, 2f + npc.gfxOffY);
		spriteBatch.Draw(texture, (hand - screenPos).Floor(), frame, drawColor, 0f, frame.Size() / 2f, 1f,
			npc.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}
}
