using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;

namespace Wispbound.Common.Arsenal;

// How each family is held while the right button gathers strength.
internal static class ChargePoses
{
	public static void Draw(ref PlayerDrawSet drawInfo, ArmKind kind, int drawn) {
		Player player = drawInfo.drawPlayer;
		Texture2D weapon = PoseSprites.Item(player.HeldItem.type);
		float share = Math.Min(1f, drawn / (float)ArsenalRules.ChargeTime(player.HeldItem));
		float shake = share >= 1f ? MathF.Sin(Main.GameUpdateCount * 1.3f) * 0.06f : 0f;
		// Only the local player has a cursor; the pose of others is never drawn, their charge is not sent.
		Vector2 aim = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
		float level = MathF.Atan2(aim.Y, MathF.Abs(aim.X));
		switch (kind) {
			case ArmKind.Blade:
				Blade(ref drawInfo, weapon, share, shake);
				break;
			case ArmKind.Staff:
				// Raised upright: the sprite is drawn on the diagonal.
				PoseSprites.Add(ref drawInfo, weapon, new Vector2(14f, -6f - 6f * share), -MathHelper.PiOver4 + shake);
				break;
			case ArmKind.Tome:
				// Held open before the chest, lifting as it fills.
				PoseSprites.Add(ref drawInfo, weapon, new Vector2(14f, 2f + MathF.Sin(Main.GameUpdateCount * 0.1f) * 2f - 8f * share), shake);
				break;
			case ArmKind.Caster:
				// Twirled faster and faster, ending level with the aim after two turns.
				PoseSprites.Add(ref drawInfo, weapon, new Vector2(14f, aim.Y * 14f), level + MathHelper.TwoPi * 2f * share * share + shake);
				break;
			default:
				PoseSprites.Add(ref drawInfo, weapon, new Vector2(12f, 0f) - new Vector2(MathF.Abs(aim.X), aim.Y) * Math.Min(6f, drawn * 0.15f), level + shake);
				break;
		}
	}

	// Drawn back over the shoulder by the grip, further the longer it is held, trembling once full.
	private static void Blade(ref PlayerDrawSet drawInfo, Texture2D texture, float share, float shake) {
		Player player = drawInfo.drawPlayer;
		bool right = player.direction > 0;
		Vector2 grip = new(right ? 0f : texture.Width, texture.Height);
		drawInfo.DrawDataCache.Add(new DrawData(texture, (player.MountedCenter - Main.screenPosition).Floor(), null,
			Lighting.GetColor(player.Center.ToTileCoordinates()), -player.direction * (0.4f + 0.9f * share + shake), grip,
			player.GetAdjustedItemScale(player.HeldItem), right ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0));
	}
}
