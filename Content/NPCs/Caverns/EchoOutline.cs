using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Content.Buffs.Caverns;

namespace Wispbound.Content.NPCs.Caverns;

public class EchoOutline : ModSystem
{
	public override void PostDrawTiles() {
		bool drawing = false;
		Rectangle view = new((int)Main.screenPosition.X - 80, (int)Main.screenPosition.Y - 80,
			Main.screenWidth + 160, Main.screenHeight + 160);
		foreach (NPC npc in Main.ActiveNPCs) {
			if (!npc.HasBuff<Echoed>() || !view.Intersects(npc.Hitbox) || npc.frame.IsEmpty)
				continue;

			var asset = TextureAssets.Npc[npc.type];
			if (asset == null || !asset.IsLoaded)
				continue;
			if (!drawing) {
				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
					DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
				drawing = true;
			}

			Vector2 origin = npc.frame.Size() * 0.5f;
			Vector2 position = npc.Bottom - Main.screenPosition - new Vector2(0, origin.Y * npc.scale - 4f - npc.gfxOffY);
			SpriteEffects effect = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			for (int i = 0; i < 4; i++) {
				Vector2 offset = (i * MathHelper.PiOver2).ToRotationVector2() * 2f;
				Main.spriteBatch.Draw(asset.Value, position + offset, npc.frame, new Color(119, 221, 227),
					npc.rotation, origin, npc.scale, effect, 0f);
			}
			Main.spriteBatch.Draw(asset.Value, position, npc.frame, new Color(28, 52, 65),
				npc.rotation, origin, npc.scale, effect, 0f);
		}
		if (drawing)
			Main.spriteBatch.End();
	}
}
