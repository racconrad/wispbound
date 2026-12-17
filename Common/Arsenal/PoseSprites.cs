using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Wispbound.Common.Arsenal;

// What the charge and reload poses share: item sprites at their own size, placed around the wielder.
internal static class PoseSprites
{
	public static Texture2D Item(int type) {
		Main.instance.LoadItem(type);
		return TextureAssets.Item[type].Value;
	}

	// The round that would be fired right now; null for weapons that need none or have run out.
	public static int? Ammo(Player player) => player.HeldItem.useAmmo > 0 ? player.ChooseAmmo(player.HeldItem)?.type : null;

	// The offset is mirrored with the wielder: positive X is always forward.
	public static void Add(ref PlayerDrawSet drawInfo, Texture2D texture, Vector2 offset, float rotation, float scale = 1f, Color? tint = null) {
		Player player = drawInfo.drawPlayer;
		Vector2 at = player.MountedCenter + new Vector2(offset.X * player.direction, offset.Y) - Main.screenPosition;
		drawInfo.DrawDataCache.Add(new DrawData(texture, at.Floor(), null, tint ?? Lighting.GetColor(player.Center.ToTileCoordinates()),
			rotation * player.direction, texture.Size() / 2f, scale,
			player.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0));
	}
}
