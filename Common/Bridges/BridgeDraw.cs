using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Wispbound.Content.Items.Bridges;

namespace Wispbound.Common.Bridges;

// What the local player sees while holding a bridge: the anchor marker and a ghost of the planks up to the cursor.
public class BridgeDraw : ModSystem
{
	private static readonly Color Good = new(140, 255, 150), Bad = new(255, 110, 110);

	public override void PostDrawTiles() {
		Player player = Main.LocalPlayer;
		if (player.dead || player.HeldItem.ModItem is not PortableBridge held) return;
		BridgePlayer bridge = player.GetModPlayer<BridgePlayer>();
		Point at = BridgePlan.Snap(Main.MouseWorld.ToTileCoordinates(), player);
		SpriteBatch batch = Main.spriteBatch;
		batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		if (!bridge.Active) Marker(batch, at, BridgePlan.Anchor(player, at) == BridgeFault.None ? Good : Bad);
		else Ghost(batch, player, bridge, held.Rope, at);
		batch.End();
	}

	private static void Ghost(SpriteBatch batch, Player player, BridgePlayer bridge, bool rope, Point end) {
		Plank[] path = BridgePlan.Path(bridge.Start, end, rope);
		BridgeFault fault = BridgePlan.Check(player, bridge.Start, end, path);
		Color tint = fault == BridgeFault.None ? Good : Bad;
		Texture2D texture = ModContent.Request<Texture2D>("Wispbound/Content/Tiles/Bridges/" + (rope ? "RopeBridgeTile" : "ObsidianBridgeTile")).Value;
		foreach (Plank p in path)
			batch.Draw(texture, new Vector2(p.X * 16f, p.Y * 16f) - Main.screenPosition, new Rectangle(0, 0, 16, 16), tint * 0.6f);
		Marker(batch, bridge.Start, Color.White);
		string text = Language.GetTextValue("Mods.Wispbound.Bridge.Planks", Math.Abs(end.X - bridge.Start.X) + 1);
		if (fault != BridgeFault.None) text += " - " + Language.GetTextValue("Mods.Wispbound.Bridge.Fault." + fault);
		Utils.DrawBorderString(batch, text, Main.MouseWorld - Main.screenPosition + new Vector2(16f, 16f), tint, 0.8f);
	}

	// A pole with a pulsing flag standing on the anchor tile.
	private static void Marker(SpriteBatch batch, Point tile, Color color) {
		Vector2 top = new Vector2(tile.X * 16f + 7f, tile.Y * 16f - 8f) - Main.screenPosition;
		float pulse = 0.65f + 0.35f * MathF.Sin(Main.GlobalTimeWrappedHourly * 6f);
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		batch.Draw(pixel, new Rectangle((int)top.X, (int)top.Y, 2, 24), color * 0.9f);
		batch.Draw(pixel, new Rectangle((int)top.X + 2, (int)top.Y, 10, 6), color * pulse);
	}
}
