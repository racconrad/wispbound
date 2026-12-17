using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Projectiles;

namespace Wispbound.Common.Gems;

internal static class GemSocketHelper
{
	public static void AddTooltips(Mod mod, IGemSocketed item, List<TooltipLine> tooltips) {
		for (int i = 0; i < item.Sockets; i++) {
			int gem = GemPack.Get(item.Packed, i);
			tooltips.Add(new TooltipLine(mod, "Socket" + i, gem < 0 ? Language.GetTextValue("Mods.Wispbound.Gems.Empty")
				: Lang.GetItemNameValue(GemTraits.ItemOf(gem)) + ": " + Language.GetTextValue("Mods.Wispbound.Gems." + (item.Hard ? "Hard." : "Effect.") + gem)) {
				OverrideColor = GemTraits.ColorOf(gem)
			});
		}
	}

	public static void DrawDots(IGemSocketed item, SpriteBatch sb, Vector2 position) {
		for (int i = 0; i < item.Sockets; i++) {
			int gem = GemPack.Get(item.Packed, i);
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)position.X + 6 + i * 8, (int)position.Y + 4, 6, 6),
				gem < 0 ? new Color(40, 40, 50) : GemTraits.ColorOf(gem));
		}
	}

	public static void ModifyDamage(IGemSocketed item, ref StatModifier damage) =>
		damage += 0.12f * GemPack.Count(item.Packed, 5) + (GemPack.Distinct(item.Packed) >= 4 ? 0.2f : 0f);

	public static void ModifyCrit(IGemSocketed item, ref float crit) =>
		crit += 8f * GemPack.Count(item.Packed, 5);

	public static void FireFan(IGemSocketed item, IEntitySource source, Vector2 position, Vector2 velocity, int damage, float knockback, int owner, DamageClass kind) {
		int bolts = 1 + GemPack.Count(item.Packed, 1);
		int projType = ModContent.ProjectileType<GemBolt>();
		for (int i = 0; i < bolts; i++) {
			Projectile p = Projectile.NewProjectileDirect(source, position, velocity.RotatedBy((i - (bolts - 1) / 2f) * 0.14f),
				projType, damage, knockback, owner, item.Packed, item.Hard ? 1 : 0);
			p.DamageType = kind;
		}
	}
}
