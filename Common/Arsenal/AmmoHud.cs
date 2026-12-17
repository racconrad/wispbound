using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;
using Wispbound.Common.Config;

namespace Wispbound.Common.Arsenal;

// Over the wielder: rounds left, drawn as the ammunition that will be fired, and the charge, reload or heat gauge.
public class AmmoHud : ModSystem
{
	// shortcut: up to this many rounds are drawn one by one; larger magazines show one icon and a count.
	private const int Listed = 12, IconHeight = 18;
	private static readonly Color Plain = new(255, 170, 80), Dark = new(20, 20, 20);

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int world = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
		if (world >= 0) layers.Insert(world + 1, new LegacyGameInterfaceLayer("Wispbound: Ammunition", Draw, InterfaceScaleType.Game));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = arms.Holding;
		if (player.dead || kind == ArmKind.None) return true;
		SpriteBatch sb = Main.spriteBatch;
		Vector2 above = WispboundClientConfig.Now.AmmoAtCursor ? (Main.MouseScreen + new Vector2(0f, -22f)).Floor()
			: (player.Top + new Vector2(0f, player.gfxOffY - 36f) - Main.screenPosition).Floor();
		(int rounds, int time) = ArsenalRules.Magazine(kind, player.HeldItem);
		if (rounds > 0) Rounds(sb, player, above - new Vector2(0f, 14f), Math.Max(0, rounds - arms.Spent), rounds);
		if (arms.Drawn > 0) {
			int full = ArsenalRules.ChargeTime(player.HeldItem);
			bool perfect = arms.Drawn >= full && arms.Drawn < full + ArsenalRules.Perfect;
			Bar(sb, above, arms.Drawn / (float)full, perfect ? Color.White : new Color(255, 215, 110));
		}
		else if (arms.Reloading > 0) {
			Bar(sb, above, arms.Reloading / (float)time, Plain);
			// The stretch where a right click finishes early.
			if (!ArsenalRules.Draws(kind)) Box(sb, above + new Vector2(0f, 6f), 10, 2, Color.White);
		}
		else if (ArsenalRules.Heats(kind) && arms.Heat > 0)
			Bar(sb, above, arms.Heat / (float)ArsenalRules.Heat, Color.Lerp(new Color(255, 220, 90), new Color(255, 60, 30), arms.Heat / (float)ArsenalRules.Heat));
		return true;
	}

	private static void Rounds(SpriteBatch sb, Player player, Vector2 centre, int left, int rounds) {
		Texture2D icon = null;
		Rectangle source = default;
		if (PoseSprites.Ammo(player) is int type) {
			icon = PoseSprites.Item(type);
			Rectangle frame = Main.itemAnimations[type]?.GetFrame(icon) ?? icon.Frame();
			// The bottom of a tall icon: an arrow is told apart by its head, which points down.
			int height = Math.Min(IconHeight, frame.Height);
			source = new Rectangle(frame.X, frame.Bottom - height, frame.Width, height);
		}
		int width = icon == null ? 4 : source.Width;
		if (rounds > Listed) {
			if (icon != null) sb.Draw(icon, centre + new Vector2(-width - 18f, -source.Height / 2f), source, Color.White);
			Utils.DrawBorderString(sb, left + "/" + rounds, centre + new Vector2(-14f, -10f), left > 0 ? Color.White : Color.Gray, 0.8f);
			return;
		}
		int step = Math.Min(width + 1, 10);
		float x = centre.X - (step * (rounds - 1) + width) / 2f;
		for (int i = 0; i < rounds; i++, x += step) {
			if (icon == null) Box(sb, new Vector2(x, centre.Y - 4f), 4, 8, i < left ? Plain : Dark);
			else sb.Draw(icon, new Vector2((int)x, (int)(centre.Y - source.Height / 2f)), source, i < left ? Color.White : Color.Black * 0.55f);
		}
	}

	private static void Bar(SpriteBatch sb, Vector2 centre, float fill, Color color) {
		Vector2 left = centre - new Vector2(20f, 0f);
		Box(sb, left - new Vector2(2f, 2f), 44, 8, Dark);
		Box(sb, left, (int)(40 * MathHelper.Clamp(fill, 0f, 1f)), 4, color);
	}

	private static void Box(SpriteBatch sb, Vector2 at, int width, int height, Color color) =>
		sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X, (int)at.Y, width, height), new Rectangle(0, 0, 1, 1), color);
}
