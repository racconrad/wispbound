using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Wispbound.Content.Tiles.Fae;

namespace Wispbound.Content.Tiles.Cave;

// Cave plants lean with the wind and bend away from the player, like Terraria's own foliage.
internal static class FloraSway
{
    public static float Offset(int i, int j, float weight) {
        float wind = Main.WindForVisuals * 2.2f + MathF.Sin(Main.GlobalTimeWrappedHourly * 1.7f + i * 0.9f + j * 0.35f) * 0.7f;
        Vector2 away = new Vector2(i * 16 + 8, j * 16 + 8) - Main.LocalPlayer.Center;
        float push = MathF.Abs(away.X) < 22f && MathF.Abs(away.Y) < 30f ? MathF.Sign(away.X) * (1f - MathF.Abs(away.X) / 22f) * 4f : 0f;
        return (wind + push) * weight;
    }

    public static void Draw(int i, int j, SpriteBatch spriteBatch, Texture2D texture, Color color, float weight) {
        Tile tile = Main.tile[i, j];
        Vector2 position = new Vector2(i * 16 + Offset(i, j, weight), j * 16) - Main.screenPosition + FaeTileVisuals.TileDrawOffset();
        spriteBatch.Draw(texture, position, new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 16), color);
    }

    public static void DrawGlow(int i, int j, SpriteBatch spriteBatch, Asset<Texture2D> glow, float weight) {
        if (glow == null || !glow.IsLoaded) return;
        Draw(i, j, spriteBatch, glow.Value, Color.White, weight);
    }

    public static Texture2D Texture(int i, int j) => TextureAssets.Tile[Main.tile[i, j].TileType].Value;
}
