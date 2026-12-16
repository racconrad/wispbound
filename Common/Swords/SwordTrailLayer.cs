using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ModLoader;
using Wispbound.Common.Arsenal;
using Wispbound.Common.Config;

namespace Wispbound.Common.Swords;

// The smear of a cut: the sword's own sprite, at its swinging size, fading along where it just was.
public class SwordTrailLayer : PlayerDrawLayer
{
	// Copies between two ticks, so the smear reads as one motion and not as separate blades.
	private const int Steps = 3, Cut = 4;

	public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.HeldItem);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) =>
		drawInfo.shadow == 0f && !drawInfo.drawPlayer.dead && Effects.Weapons && WispboundWorldConfig.Now.Swords;

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Player player = drawInfo.drawPlayer;
		SwordTrailPlayer trail = player.GetModPlayer<SwordTrailPlayer>();
		if (trail.Count < 2) return;
		bool heavy = player.GetModPlayer<SwordPlayer>().Finishing || player.GetModPlayer<ArsenalPlayer>().Charged > 0f;
		int length = System.Math.Min(trail.Count, heavy ? SwordTrailPlayer.Size : Cut);
		Item item = player.HeldItem;
		Main.instance.LoadItem(item.type);
		Texture2D texture = TextureAssets.Item[item.type].Value;
		Rectangle frame = Main.itemAnimations[item.type]?.GetFrame(texture) ?? texture.Frame();
		Vector2 origin = new(frame.Width * 0.5f - frame.Width * 0.5f * player.direction, player.gravDir == -1f ? 0f : frame.Height);
		float scale = player.GetAdjustedItemScale(item);
		Color tint = Color.Lerp(ItemRarity.GetColor(item.rare), Color.White, heavy ? 0.45f : 0.2f);
		// Matches whatever offset the game applies to the held item this frame.
		Vector2 centre = player.MountedCenter + (drawInfo.ItemLocation - player.itemLocation) - Main.screenPosition;

		for (int age = length - 2; age >= 0; age--) {
			var from = trail.Pose(age + 1);
			var to = trail.Pose(age);
			for (int step = 0; step < Steps; step++) {
				float t = step / (float)Steps;
				float fade = 1f - (age + 1 - t) / length;
				Color color = tint * (fade * (heavy ? 0.45f : 0.3f));
				color.A /= 2;
				drawInfo.DrawDataCache.Add(new DrawData(texture, (centre + Vector2.Lerp(from.Offset, to.Offset, t)).Floor(), frame, color,
					from.Rotation + MathHelper.WrapAngle(to.Rotation - from.Rotation) * t, origin, scale, drawInfo.itemEffect));
			}
		}
	}
}
