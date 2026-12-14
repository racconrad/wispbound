using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Wispbound.Common.Vfx.Kit.World;

internal sealed class VaporParticle : WispParticle
{
	public override BlendState BlendState => BlendState.AlphaBlend;

	internal VaporParticle(Vector2 position, Color color) {
		Position = position;
		Velocity = new Vector2(0.1f, -0.45f);
		DrawColor = color;
		Lifetime = 16;
	}

	public override void Update() {
		if (Main.dedServ || Main.gameMenu) return;
		Opacity = (1f - LifetimeRatio) * 0.28f;
	}

	public override void Draw(SpriteBatch spriteBatch) {
		if (Main.dedServ) return;
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, Position - Main.screenPosition,
			new Rectangle(0, 0, 1, 1), DrawColor * Opacity, 0f, new Vector2(0.5f),
			Vector2.One * (2f + LifetimeRatio * 3f), SpriteEffects.None, 0f);
	}
}
