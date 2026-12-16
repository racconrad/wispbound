using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Wispbound.Common.Vfx;
using Wispbound.Common.Vfx.Weapons;

namespace Wispbound.Common.Legends;

// The weapon in hand shines: a soft rim of its own shape around whatever the game has just drawn.
public class HeldGlowLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && Effects.Weapons;

	private static Color? Light(Item item) {
		if (item.ModItem == null) return LegendRules.Is(item.type) ? LegendRules.Light(item.type) : null;
		if (item.ModItem.Mod is not Wispbound || item.damage <= 0 || item.pick > 0 || item.axe > 0 || item.hammer > 0) return null;
		return WeaponLooks.For(item)?.Primary ?? Shine.Of(TextureAssets.Item[item.type].Value);
	}

	protected override void Draw(ref PlayerDrawSet drawInfo) {
		Item item = drawInfo.drawPlayer.HeldItem;
		if (item.IsAir || Light(item) is not { } light) return;
		Texture2D texture = TextureAssets.Item[item.type].Value;
		// Taken from what was drawn, so it sits exactly on it whatever the use style.
		for (int i = drawInfo.DrawDataCache.Count - 1; i >= 0; i--) {
			DrawData held = drawInfo.DrawDataCache[i];
			if (held.texture != texture) continue;
			float pulse = 0.3f + 0.08f * System.MathF.Sin(Main.GameUpdateCount * 0.12f);
			held.color = light with { A = 0 } * pulse;
			Vector2 at = held.position;
			for (int k = 0; k < 4; k++) {
				held.position = at + (k * MathHelper.PiOver2).ToRotationVector2() * 2f;
				drawInfo.DrawDataCache.Add(held);
			}
			return;
		}
	}
}
