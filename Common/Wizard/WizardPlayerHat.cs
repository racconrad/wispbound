using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Wizard;

public class WizardPlayerHat : PlayerDrawLayer
{
	public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.Head);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => WizardWorld.On && !drawInfo.drawPlayer.dead;

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Player player = drawInfo.drawPlayer;
		Main.instance.LoadItem(ItemID.WizardHat);
		Texture2D hat = TextureAssets.Item[ItemID.WizardHat].Value;
		bool upright = player.gravDir == 1f;
		Vector2 brim = drawInfo.Position - Main.screenPosition + new Vector2(player.width / 2f, upright ? 10f : player.height - 10f);
		SpriteEffects flip = (player.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None)
			| (upright ? SpriteEffects.None : SpriteEffects.FlipVertically);
		drawInfo.DrawDataCache.Add(new DrawData(hat, brim.Floor(), null, drawInfo.colorArmorHead, 0f,
			new Vector2(hat.Width / 2f, upright ? hat.Height : 0f), 1f, flip));
	}
}
