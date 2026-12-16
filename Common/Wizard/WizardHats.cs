using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

public class WizardHats : GlobalNPC
{
	public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
		if (!WizardWorld.On || npc.IsABestiaryIconDummy || npc.hide) return;
		Main.instance.LoadItem(ItemID.WizardHat);
		Texture2D hat = TextureAssets.Item[ItemID.WizardHat].Value;
		// The brim rests just below the top of the body, at the hat's real size on everyone.
		Vector2 brim = new(npc.Center.X, npc.position.Y + npc.gfxOffY + 6f);
		spriteBatch.Draw(hat, brim - screenPos, null, drawColor * npc.Opacity, 0f, new Vector2(hat.Width / 2f, hat.Height), 1f,
			npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}
}
