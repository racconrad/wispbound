using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;

namespace Wispbound.Content.Tiles.Fae
{
	public static class FaeTileVisuals
	{
		private static uint _moteTick;
		private static int _motesThisTick;
		private const int MaxMotesPerTick = 6;

		public static Vector2 TileDrawOffset() =>
			Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange, Main.offScreenRange);

		public static void DrawGlowmask(int i, int j, Asset<Texture2D> glow, SpriteBatch sb, Color color, int frameHeight = 16, bool respectSlope = false) {
			if (glow == null || !glow.IsLoaded) return;
			Tile tile = Main.tile[i, j];
			if (!tile.HasTile) return;
			if (respectSlope && tile.Slope != SlopeType.Solid) return;

			int yOff = 0;
			int height = frameHeight;
			if (respectSlope && tile.IsHalfBlock) {
				yOff = 8;
				height = Math.Min(height, 8);
			}
			Vector2 pos = new Vector2(i * 16, j * 16 + yOff) - Main.screenPosition + TileDrawOffset();
			Rectangle src = new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, height);
			sb.Draw(glow.Value, pos, src, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
		}

		public static void DrawChestGlowmask(int i, int j, Asset<Texture2D> glow, SpriteBatch sb, Color color) {
			if (glow == null || !glow.IsLoaded) return;
			Tile tile = Main.tile[i, j];
			int left = i - tile.TileFrameX % 36 / 18;
			int top = j - tile.TileFrameY / 18;
			int chestIdx = Chest.FindChest(left, top);
			int frame = chestIdx >= 0 ? Main.chest[chestIdx].frame : 0;
			int height = tile.TileFrameY >= 18 ? 18 : 16;
			Vector2 pos = new Vector2(i * 16, j * 16) - Main.screenPosition + TileDrawOffset();
			Rectangle src = new Rectangle(tile.TileFrameX, tile.TileFrameY + frame * 38, 16, height);
			sb.Draw(glow.Value, pos, src, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
		}

		public static float PlayerProximity(int i, int j, float maxTiles) {
			Vector2 world = new Vector2(i * 16 + 8, j * 16 + 8);
			float best = maxTiles * 16f;
			float bestSq = best * best;
			for (int k = 0; k < Main.maxPlayers; k++) {
				Player p = Main.player[k];
				if (!p.active || p.dead) continue;
				float dSq = Vector2.DistanceSquared(p.Center, world);
				if (dSq < bestSq) bestSq = dSq;
			}
			float dist = MathF.Sqrt(bestSq);
			return dist >= best ? 0f : 1f - dist / best;
		}

		public static void TrySpawnMote(int i, int j, Color color, float chance = 0.0045f, float scaleMin = 0.65f, float scaleMax = 1.05f) {
			if (Main.dedServ || Main.gamePaused || !Common.Config.Effects.Ambient || Main.rand.NextFloat() >= chance) return;
			if (_moteTick != Main.GameUpdateCount) {
				_moteTick = Main.GameUpdateCount;
				_motesThisTick = 0;
			}
			if (_motesThisTick >= MaxMotesPerTick) return;
			_motesThisTick++;

			Vector2 pos = new Vector2(i * 16 + Main.rand.NextFloat(16f), j * 16 + Main.rand.NextFloat(16f));
			float scale = Main.rand.NextFloat(scaleMin, scaleMax);
			Dust d = Dust.NewDustPerfect(pos, DustID.TintableDustLighted, new Vector2(Main.rand.NextFloat(-0.22f, 0.22f), Main.rand.NextFloat(-0.48f, -0.14f)), 110, color, scale);
			d.noGravity = true;
			d.fadeIn = 1.15f;
		}

		public static void TrySpawnBlockMote(int i, int j, Color color, float chance = 0.0022f) {
			if (j <= 1 || Main.tile[i, j - 1].HasTile) return;
			TrySpawnMote(i, j - 1, color, chance);
		}
	}
}
