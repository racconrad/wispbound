using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Systems.Cave;

// Life in the dark caves: will-o'-wisps that drift through unlit caverns and slip away when approached, and a soft
// glow with rising motes over underground water.
public class CaveAmbience : ModSystem
{
	private sealed class Wisp
	{
		public Vector2 At, Velocity;
		public int Age, Life;
		public Color Color;
	}

	private const int MaxWisps = 6;
	private static readonly List<Wisp> Wisps = new();
	private static readonly Color[] Colors = { new(120, 245, 240), new(170, 140, 255), new(255, 214, 120) };

	public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;
	public override void OnWorldUnload() => Wisps.Clear();

	public override void PostUpdateEverything() {
		Player player = Main.LocalPlayer;
		if (Main.gameMenu || !player.active || !Config.Effects.Ambient || player.Center.Y < Main.rockLayer * 16f) { Wisps.Clear(); return; }
		if (Wisps.Count < MaxWisps && Main.rand.NextBool(90)) TrySpawn(player);
		for (int i = Wisps.Count - 1; i >= 0; i--) {
			Wisp w = Wisps[i];
			Vector2 away = w.At - player.Center;
			// They drift and wander; when someone comes close they slip away and fade.
			if (away.LengthSquared() < 160f * 160f) { w.Velocity += away.SafeNormalize(Vector2.Zero) * 0.15f; w.Age += 3; }
			w.Velocity = (w.Velocity + Main.rand.NextVector2Circular(0.05f, 0.05f)) * 0.98f;
			w.At += w.Velocity;
			Lighting.AddLight(w.At, w.Color.ToVector3() * 0.35f * Alpha(w));
			if (++w.Age >= w.Life || Collision.SolidCollision(w.At - new Vector2(4f), 8, 8)) Wisps.RemoveAt(i);
		}
		if (Main.GameUpdateCount % 6 == 0) Pools(player);
	}

	private static float Alpha(Wisp w) => System.Math.Min(1f, System.Math.Min(w.Age / 40f, (w.Life - w.Age) / 40f));

	private static void TrySpawn(Player player) {
		Vector2 at = player.Center + Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(400f, 800f);
		Point tile = at.ToTileCoordinates();
		if (!WorldGen.InWorld(tile.X, tile.Y, 10) || Main.tile[tile.X, tile.Y].HasTile || Lighting.Brightness(tile.X, tile.Y) > 0.15f) return;
		Wisps.Add(new Wisp { At = at, Velocity = Main.rand.NextVector2Circular(0.6f, 0.6f), Life = Main.rand.Next(500, 900), Color = Colors[Main.rand.Next(Colors.Length)] });
	}

	// Underground water near the player glows faintly and gives off rising motes.
	private static void Pools(Player player) {
		for (int k = 0; k < 6; k++) {
			Point p = (player.Center + Main.rand.NextVector2Circular(600f, 400f)).ToTileCoordinates();
			if (!WorldGen.InWorld(p.X, p.Y, 10)) continue;
			Tile tile = Main.tile[p.X, p.Y];
			if (tile.LiquidAmount < 120 || tile.LiquidType != Terraria.ID.LiquidID.Water || Main.tile[p.X, p.Y - 1].LiquidAmount > 0) continue;
			Vector2 surface = new(p.X * 16f + Main.rand.NextFloat(16f), p.Y * 16f + (255 - tile.LiquidAmount) / 16f);
			Lighting.AddLight(surface, 0.05f, 0.2f, 0.22f);
			new WispOrbParticle(surface, new Vector2(0f, -0.3f), new Color(110, 230, 220), 2f, 40).Emit();
		}
	}

	public override void PostDrawTiles() {
		if (Wisps.Count == 0) return;
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.None,
			RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);
		foreach (Wisp w in Wisps)
			WispFlame.Orb(Main.spriteBatch, w.At, 5f + 1.5f * (float)System.Math.Sin(w.Age * 0.08f), w.Color, Alpha(w));
		Main.spriteBatch.End();
	}
}
