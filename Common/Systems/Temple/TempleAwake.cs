using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Wispbound.Common.Systems.Temple;

/// <summary>Opening the seal wakes the building: its floors stammer alight, then every edge shines and flames stand.</summary>
public class TempleAwake : ModSystem
{
	private const int ReachX = 62, ReachY = 36, FlameEvery = 13;
	private static readonly Color Gold = new(255, 168, 56);
	private float glow;

	// The floors answer while the two meet; walls and flames once the light has struck.
	private static bool Waking => TempleSeal.Open && TempleUnlock.Dark;
	private static bool Lit => TempleSeal.Open && !TempleUnlock.Dark;

	public override void ClearWorld() => glow = 0f;

	public override void PostUpdateEverything() {
		if (Main.dedServ || Main.gameMenu) return;
		Player player = Main.LocalPlayer;
		glow = MathHelper.Clamp(glow + (Lit && player.ZoneLihzhardTemple ? 0.008f : -0.03f), 0f, 1f);
		Point at = player.Center.ToTileCoordinates();
		if (Waking && player.ZoneLihzhardTemple)
			for (int x = at.X - ReachX; x <= at.X + ReachX; x += 3)
				for (int y = at.Y - ReachY; y <= at.Y + ReachY; y++)
					if (WorldGen.InWorld(x, y, 5) && Brick(x, y) && Open(x, y - 1))
						Lighting.AddLight(new Vector2(x * 16f + 8f, y * 16f - 8f), Gold.ToVector3() * 0.55f * Flicker(x));
		if (glow <= 0f) return;
		for (int x = at.X - ReachX; x <= at.X + ReachX; x++)
			for (int y = at.Y - ReachY; y <= at.Y + ReachY; y++)
				if (Flame(x, y)) Burn(x, y);
	}

	private static bool Flame(int x, int y) => WorldGen.InWorld(x, y, 5) && (x * 7 + y * 3) % FlameEvery == 0
		&& Brick(x, y) && !Main.tile[x, y - 1].HasTile && !Main.tile[x, y - 2].HasTile;

	private void Burn(int x, int y) {
		var foot = new Vector2(x * 16f + 8f, y * 16f);
		Lighting.AddLight(foot - new Vector2(0f, 10f), Gold.ToVector3() * 0.75f * glow);
		if (!Main.rand.NextBool(3) || Main.rand.NextFloat() > glow) return;
		Dust flame = Dust.NewDustPerfect(foot + new Vector2(Main.rand.NextFloat(-4f, 4f), -3f), DustID.Torch,
			new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), -Main.rand.NextFloat(0.6f, 1.4f)), 0, default, 1.7f);
		flame.noGravity = true;
	}

	// Stretches of floor blink on their own, steadier the closer the light comes.
	private static float Flicker(int x) {
		float charge = TempleUnlock.Charge;
		if (charge >= 1f) return 1f;
		int stretch = x / 5;
		double beat = Math.Sin(Main.GameUpdateCount * 0.45 + stretch * 2.4) + Math.Sin(Main.GameUpdateCount * 0.17 + stretch);
		return charge * (beat > 1.4 - 2.6 * charge ? 1f : 0.12f);
	}

	public override void PostDrawTiles() {
		bool waking = Waking && Main.LocalPlayer.ZoneLihzhardTemple;
		if (glow <= 0f && !waking) return;
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
			Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
		Texture2D pixel = TextureAssets.MagicPixel.Value;
		Point first = Main.screenPosition.ToTileCoordinates();
		for (int x = first.X - 1; x <= first.X + Main.screenWidth / 16 + 2; x++)
			for (int y = first.Y - 1; y <= first.Y + Main.screenHeight / 16 + 2; y++) {
				if (!WorldGen.InWorld(x, y, 5) || !Brick(x, y)) continue;
				// A slow wave runs along the edges; no alpha, so it adds light over the dark.
				float wave = 0.55f + 0.45f * (float)Math.Sin(Main.GameUpdateCount * 0.05f - (x + y) * 0.22f);
				Color color = new Color(Gold.R, Gold.G, Gold.B, 0) * (glow * wave);
				Vector2 corner = new Vector2(x * 16, y * 16) - Main.screenPosition;
				if (waking) {
					if (!Open(x, y - 1)) continue;
					Color spark = new Color(Gold.R, Gold.G, Gold.B, 0) * Flicker(x);
					Edge(pixel, corner, 16, 2, spark);
					Edge(pixel, corner - new Vector2(0f, 4f), 16, 4, spark * 0.3f);
					continue;
				}
				if (Open(x, y - 1)) Edge(pixel, corner, 16, 2, color);
				if (Open(x, y + 1)) Edge(pixel, corner + new Vector2(0f, 14f), 16, 2, color);
				if (Open(x - 1, y)) Edge(pixel, corner, 2, 16, color);
				if (Open(x + 1, y)) Edge(pixel, corner + new Vector2(14f, 0f), 2, 16, color);
			}
		Main.spriteBatch.End();
	}

	private static void Edge(Texture2D pixel, Vector2 at, int width, int height, Color color) =>
		Main.spriteBatch.Draw(pixel, new Rectangle((int)at.X, (int)at.Y, width, height), new Rectangle(0, 0, 1, 1), color);

	private static bool Brick(int x, int y) => Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.LihzahrdBrick;

	private static bool Open(int x, int y) => !Main.tile[x, y].HasTile || !Main.tileSolid[Main.tile[x, y].TileType];
}
