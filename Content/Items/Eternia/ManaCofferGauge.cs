using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace Wispbound.Content.Items.Eternia;

// The mana crystal floating over a coffer and, for whoever stands near, the total it holds.
internal static class ManaCofferGauge
{
	private const float Near = 480f;

	// shift: the offset of the tile render target.
	internal static void Draw(SpriteBatch batch, Vector2 world, Vector2 shift, int stored, int capacity) {
		bool near = Main.LocalPlayer.Distance(world) <= Near;
		if (stored <= 0 && !near) return;
		Main.instance.LoadItem(ItemID.DD2EnergyCrystal);
		Texture2D crystal = TextureAssets.Item[ItemID.DD2EnergyCrystal].Value;
		Rectangle frame = Main.itemAnimations[ItemID.DD2EnergyCrystal]?.GetFrame(crystal) ?? crystal.Frame();
		Vector2 at = world - Main.screenPosition + shift;
		batch.Draw(crystal, at, frame, Color.White * (stored > 0 ? 1f : 0.45f), 0f, frame.Size() / 2f, 1f, SpriteEffects.None, 0f);
		if (near) Utils.DrawBorderString(batch, stored.ToString(), at - new Vector2(0f, 30f),
			stored >= capacity ? Color.Gold : Color.White, 0.8f, 0.5f);
	}
}
