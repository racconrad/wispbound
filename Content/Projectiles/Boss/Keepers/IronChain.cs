using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Content.Projectiles.Boss.Keepers;

// Chains the Custodian fights with are rows of the IronLink sprite at its real size.
internal static class IronChain
{
	private const float Step = 40f;

	public static void Link(Vector2 at, float axis, float opacity) {
		Texture2D link = TextureAssets.Projectile[ModContent.ProjectileType<IronLink>()].Value;
		Color light = Lighting.GetColor(at.ToTileCoordinates()) * opacity;
		Main.spriteBatch.Draw(link, at - Main.screenPosition, null, light, axis + MathHelper.PiOver2, link.Size() / 2f, 1f, SpriteEffects.None, 0f);
	}

	// A straight run of links from one point to another.
	public static void Draw(Vector2 from, Vector2 to, float opacity = 1f) {
		Vector2 span = to - from;
		float len = span.Length(), axis = span.ToRotation();
		for (float d = 0f; d <= len; d += Step) Link(from + span * (d / len), axis, opacity);
	}
}
