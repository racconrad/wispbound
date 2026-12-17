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

// Over the wielder, like the stack count of an inventory slot: the rounds left drawn as the ammunition that will be fired,
// and three pips that fill while a bow is drawn. A weapon that heats up shows it on the weapon itself.
public class AmmoHud : ModSystem
{
	// Rounds drawn one by one, and the tallest an icon gets.
	private const int Listed = 8, IconHeight = 18, Pips = 3;
	private static readonly Color Dark = new(20, 20, 20), Gold = new(255, 215, 110);

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
		int world = layers.FindIndex(l => l.Name == "Vanilla: Entity Health Bars");
		if (world >= 0) layers.Insert(world + 1, new LegacyGameInterfaceLayer("Wispbound: Ammunition", Draw, InterfaceScaleType.Game));
	}

	private static bool Draw() {
		Player player = Main.LocalPlayer;
		ArsenalPlayer arms = player.GetModPlayer<ArsenalPlayer>();
		ArmKind kind = arms.Holding;
		if (Main.playerInventory || Main.mapFullscreen || player.dead || kind == ArmKind.None) return true;
		// The game layer is in world pixels, so the cursor goes through the world too.
		Vector2 above = WispboundClientConfig.Now.AmmoAtCursor ? (Main.MouseWorld - Main.screenPosition + new Vector2(0f, -22f)).Floor()
			: (player.Top + new Vector2(0f, player.gfxOffY - 30f) - Main.screenPosition).Floor();
		(int rounds, _) = ArsenalRules.Magazine(kind, player.HeldItem);
		if (rounds > 0) Rounds(Main.spriteBatch, player, above, arms.Reloading > 0 ? (int)(arms.ReloadShare * rounds) : Math.Max(0, rounds - arms.Spent), rounds, arms.Sweet);
		else if (kind == ArmKind.Bow && arms.Drawn > 0) Draws(Main.spriteBatch, above, arms);
		return true;
	}

	private static void Rounds(SpriteBatch sb, Player player, Vector2 centre, int left, int rounds, bool sweet) {
		int type = PoseSprites.Ammo(player) ?? player.HeldItem.type;
		Texture2D icon = PoseSprites.Item(type);
		Rectangle frame = Main.itemAnimations[type]?.GetFrame(icon) ?? icon.Frame();
		// A tall ammo icon shows its bottom: an arrow is told apart by its head. The weapon, the fallback, is shrunk to fit.
		bool own = type == player.HeldItem.type;
		int height = own ? frame.Height : Math.Min(IconHeight, frame.Height);
		Rectangle source = new(frame.X, frame.Bottom - height, frame.Width, height);
		float scale = own ? Math.Min(1f, IconHeight / (float)Math.Max(frame.Width, frame.Height)) : 1f;
		int width = (int)(source.Width * scale), shown = Math.Min(rounds, Listed), step = Math.Min(width + 1, 10);
		int lit = rounds > Listed ? (int)Math.Ceiling(left * shown / (double)rounds) : left;
		float x = centre.X - (step * (shown - 1) + width) / 2f, top = centre.Y - source.Height * scale / 2f;
		// Inside the sweet spot of a reload the whole row blinks gold.
		bool blink = sweet && Main.GameUpdateCount % 8 < 4;
		for (int i = 0; i < shown; i++, x += step)
			sb.Draw(icon, new Vector2((int)x, (int)top), source, blink ? Gold : i < lit ? Color.White : Color.Black * 0.55f, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		if (rounds > Listed)
			Utils.DrawBorderString(sb, left.ToString(), new Vector2(x - step + width, top + source.Height * scale), left > 0 ? Color.White : Color.Gray, 0.75f, 1f, 1f);
	}

	// Pips light as the draw fills and flash white in the perfect window.
	private static void Draws(SpriteBatch sb, Vector2 centre, ArsenalPlayer arms) {
		int full = ArsenalRules.DrawTime(Main.LocalPlayer.HeldItem);
		bool perfect = arms.Drawn >= full && arms.Drawn < full + arms.PerfectTicks;
		float share = Math.Min(1f, arms.Drawn / (float)full);
		for (int i = 0; i < Pips; i++) {
			Color color = share < (i + 1f) / Pips - 0.01f ? Dark : perfect && arms.Drawn % 4 < 2 ? Color.White : Gold;
			Vector2 at = centre + new Vector2((i - (Pips - 1) / 2f) * 10f - 3f, -3f);
			Box(sb, at - Vector2.One, 8, Color.Black * 0.8f);
			Box(sb, at, 6, color);
		}
	}

	private static void Box(SpriteBatch sb, Vector2 at, int size, Color color) =>
		sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X, (int)at.Y, size, size), new Rectangle(0, 0, 1, 1), color);
}
