using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.SuperHot;

// While time holds, every hostile thing shows the path it is about to take as a faint white streak.
public class SuperHotTrails : ModSystem
{
	private const float Reach = 6f, Thin = 2f;

	public override void PostDrawTiles() {
		float still = SuperHotTime.Stillness;
		if (!SuperHotWorld.On || Main.gameMenu || still < 0.05f) return;
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		Color color = Color.White * (0.4f * still);
		foreach (NPC npc in Main.ActiveNPCs)
			if (!npc.friendly && npc.damage > 0) Streak(batch, npc.Center, npc.velocity, color);
		foreach (Projectile shot in Main.ActiveProjectiles)
			if (shot.hostile) Streak(batch, shot.Center, shot.velocity, color);
		batch.End();
	}

	private static void Streak(SpriteBatch batch, Vector2 at, Vector2 velocity, Color color) {
		float length = velocity.Length() * Reach;
		if (length < 4f) return;
		batch.Draw(TextureAssets.MagicPixel.Value, at - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, velocity.ToRotation() + MathHelper.Pi,
			new Vector2(0f, 0.5f), new Vector2(length, Thin), SpriteEffects.None, 0f);
	}
}
