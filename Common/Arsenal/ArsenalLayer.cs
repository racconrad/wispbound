using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Arsenal;

// The weapon being readied, seen by everyone, and a small gauge over its owner: draw, rounds, reload or heat.
public class ArsenalLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead;

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Player player = drawInfo.drawPlayer;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = arms.Holding;
		if (kind == ArmKind.None) return;
		bool mine = player.whoAmI == Main.myPlayer;
		if (arms.Drawn > 0 || arms.Loading) Weapon(ref drawInfo, arms, mine);
		if (!mine) return;
		(int rounds, int time) = ArsenalRules.Magazine(kind);
		Vector2 above = (player.MountedCenter - Main.screenPosition).Floor() - new Vector2(0f, 42f);
		if (arms.Drawn > 0) {
			bool perfect = arms.Drawn >= ArsenalRules.Draw && arms.Drawn < ArsenalRules.Draw + ArsenalRules.Perfect;
			Bar(ref drawInfo, above, arms.Drawn / (float)ArsenalRules.Draw, perfect ? Color.White : new Color(255, 215, 110));
		}
		else if (arms.Reloading > 0) {
			Bar(ref drawInfo, above, arms.Reloading / (float)time, new Color(255, 170, 80));
			// The stretch where a right click finishes early.
			Box(ref drawInfo, above + new Vector2(0f, 6f), 10, 2, Color.White);
		}
		else if (rounds > 0 && arms.Spent > 0) {
			int left = Math.Max(0, rounds - arms.Spent);
			if (rounds > 12) Bar(ref drawInfo, above, left / (float)rounds, new Color(255, 170, 80));
			else for (int i = 0; i < rounds; i++) {
				Vector2 at = above + new Vector2((i - rounds / 2f) * 6f, 0f);
				Box(ref drawInfo, at, 4, 8, i < left ? new Color(255, 170, 80) : new Color(20, 20, 20));
			}
		}
		else if (ArsenalRules.Heats(kind) && arms.Heat > 0)
			Bar(ref drawInfo, above, arms.Heat / (float)ArsenalRules.Heat, Color.Lerp(new Color(255, 220, 90), new Color(255, 60, 30), arms.Heat / (float)ArsenalRules.Heat));
	}

	// Tipped down and rocking while it reloads, raised toward the cursor while drawn.
	private static void Weapon(ref PlayerDrawSet drawInfo, ArsenalPlayer arms, bool mine) {
		Player player = drawInfo.drawPlayer;
		Main.instance.LoadItem(player.HeldItem.type);
		Texture2D texture = TextureAssets.Item[player.HeldItem.type].Value;
		Vector2 aim = mine ? (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX) : Vector2.UnitX * player.direction;
		bool loading = arms.Loading;
		float rotation = loading ? player.direction * (0.6f + 0.15f * MathF.Sin(Main.GameUpdateCount * 0.35f))
			: aim.X < 0f ? aim.ToRotation() + MathHelper.Pi : aim.ToRotation();
		if (ArsenalRules.Kind(player.HeldItem) == ArmKind.Staff) rotation += MathHelper.PiOver4 * player.direction;
		Vector2 at = player.MountedCenter - Main.screenPosition + new Vector2(player.direction * 12f, loading ? 6f : 0f);
		if (!loading) at -= aim * Math.Min(6f, arms.Drawn * 0.15f);
		SpriteEffects flip = player.direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		drawInfo.DrawDataCache.Add(new DrawData(texture, at.Floor(), null, Lighting.GetColor(player.Center.ToTileCoordinates()), rotation,
			texture.Size() / 2f, 1f, flip, 0));
	}

	private static void Bar(ref PlayerDrawSet drawInfo, Vector2 centre, float fill, Color color) {
		Vector2 left = centre - new Vector2(20f, 0f);
		Box(ref drawInfo, left - new Vector2(2f, 2f), 44, 8, new Color(20, 20, 20));
		Box(ref drawInfo, left, (int)(40 * MathHelper.Clamp(fill, 0f, 1f)), 4, color);
	}

	private static void Box(ref PlayerDrawSet drawInfo, Vector2 at, int width, int height, Color color) =>
		drawInfo.DrawDataCache.Add(new DrawData(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X, (int)at.Y, width, height),
			new Rectangle(0, 0, 1, 1), color));
}
