using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;

namespace Wispbound.Common.Arsenal;

// The bow held out while the right button draws it, seen by everyone.
internal static class ChargePoses
{
	public static void Draw(ref PlayerDrawSet drawInfo, float share) {
		Player player = drawInfo.drawPlayer;
		float shake = share >= 1f ? MathF.Sin(Main.GameUpdateCount * 1.3f) * 0.06f : 0f;
		// Only the owner has a cursor; others are seen level.
		Vector2 aim = player.whoAmI == Main.myPlayer
			? (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction) : Vector2.UnitX * player.direction;
		float level = MathF.Atan2(aim.Y, MathF.Abs(aim.X));
		PoseSprites.Add(ref drawInfo, PoseSprites.Item(player.HeldItem.type), new Vector2(12f, 0f) - new Vector2(MathF.Abs(aim.X), aim.Y) * (6f * share), level + shake);
	}
}
