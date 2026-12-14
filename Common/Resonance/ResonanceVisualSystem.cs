using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Wispbound.Common.Resonance
{
	public class ResonanceVisualSystem : ModSystem
	{
		private struct RingEffect
		{
			public Vector2 Center;
			public Color Color;
			public float MaxRadius;
			public int Age;
			public int MaxAge;
			public bool Concord;
			public bool Pixel;
		}

		private struct ArcEffect
		{
			public Vector2 Start;
			public Vector2 End;
			public Color Color;
			public int Age;
			public int MaxAge;
		}

		private const int MaxEffects = 64;
		private static readonly List<RingEffect> Rings = new(MaxEffects);
		private static readonly List<ArcEffect> Arcs = new(MaxEffects);

		public static void AddRing(Vector2 center, Color color, float maxRadius, bool concord = false, bool pixel = false) {
			if (Main.dedServ || Rings.Count >= MaxEffects) return;
			Rings.Add(new RingEffect { Center = center, Color = color, MaxRadius = maxRadius, MaxAge = 18, Concord = concord, Pixel = pixel });
		}

		public static void AddArc(Vector2 start, Vector2 end, Color color) {
			if (Main.dedServ || Arcs.Count >= MaxEffects) return;
			Arcs.Add(new ArcEffect { Start = start, End = end, Color = color, MaxAge = 14 });
		}

		public override void PostSetupContent() {
			if (!Main.dedServ) { ResonanceDraw.LoadExtra(98); ResonanceDraw.LoadExtra(174); }
		}

		public override void OnWorldUnload() {
			Rings.Clear();
			Arcs.Clear();
		}

		public override void PostUpdateEverything() {
			for (int i = Rings.Count - 1; i >= 0; i--) {
				var r = Rings[i];
				if (++r.Age >= r.MaxAge) Rings.RemoveAt(i);
				else Rings[i] = r;
			}
			for (int i = Arcs.Count - 1; i >= 0; i--) {
				var a = Arcs[i];
				if (++a.Age >= a.MaxAge) Arcs.RemoveAt(i);
				else Arcs[i] = a;
			}
		}

		private readonly LegacyGameInterfaceLayer layer = new(
			"Wispbound: Resonance World FX",
			() => { DrawWorldFX(); return true; },
			InterfaceScaleType.Game);

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
			int idx = layers.FindIndex(l => l.Name.Equals("Vanilla: Entity Health Bars"));
			if (idx < 0) return;
			layer.Active = true;
			layers.Insert(idx, layer);
		}

		private static void DrawWorldFX() {
			if (Rings.Count == 0 && Arcs.Count == 0) return;
			Texture2D ring = ResonanceDraw.LoadExtra(174);

			Texture2D sparkle = ResonanceDraw.LoadExtra(98);
			if (ring == null || sparkle == null) return;

			SpriteBatch sb = Main.spriteBatch;
			Vector2 rgOrig = ring.Size() * 0.5f;
			Vector2 spOrig = sparkle.Size() * 0.5f;

			foreach (var r in Rings) {
				float p = r.Age / (float)r.MaxAge;
				float alpha = 1f - p;
				if (r.Pixel) { PixelRing(sb, r.Center, r.MaxRadius * (1f - (1f - p) * (1f - p)), r.Color, alpha); continue; }
				float scale = (r.MaxRadius * (0.25f + 0.75f * p)) / (ring.Width * 0.5f);
				Vector2 pos = r.Center - Main.screenPosition;
				Color glow = r.Color with { A = 0 } * alpha;
				sb.Draw(ring, pos, null, glow, p * 1.4f, rgOrig, scale, SpriteEffects.None, 0f);
				if (p < 0.6f)
					sb.Draw(sparkle, pos, null, glow * (1f - p / 0.6f), p * 2f, spOrig, scale * 1.1f, SpriteEffects.None, 0f);
				if (r.Concord) {
					Color gold = new Color(255, 235, 130) with { A = 0 } * alpha;
					sb.Draw(ring, pos, null, gold, -p * 2f, rgOrig, scale * 1.18f, SpriteEffects.None, 0f);
				}
			}

			foreach (var a in Arcs) {
				PixelBolt(sb, a.Start, a.End, a.Age / 3, a.Color, 1f - a.Age / (float)a.MaxAge);
			}
		}

		private static void Block(SpriteBatch sb, Vector2 world, Color color) {
			Vector2 s = world - Main.screenPosition;
			sb.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)MathF.Floor(s.X / 2f) * 2, (int)MathF.Floor(s.Y / 2f) * 2, 2, 2), new Rectangle(0, 0, 1, 1), color);
		}

		private static void PixelLine(SpriteBatch sb, Vector2 a, Vector2 b, Color color) {
			Vector2 d = b - a;
			int n = Math.Max(1, (int)(d.Length() / 2f));
			for (int i = 0; i <= n; i++) Block(sb, a + d * (i / (float)n), color);
		}

		/// <summary>Lightning drawn as 2x2 blocks: a coloured zigzag with a pale core, re-rolled every few ticks.</summary>
		public static void PixelBolt(SpriteBatch sb, Vector2 from, Vector2 to, int seed, Color color, float alpha) {
			Vector2 d = to - from;
			float len = d.Length();
			if (len < 4f) return;
			Vector2 side = new Vector2(-d.Y, d.X) / len;
			int nodes = Math.Max(2, (int)(len / 14f));
			Color glow = color with { A = 0 } * alpha, core = Color.Lerp(color, Color.White, 0.75f) with { A = 0 } * alpha;
			Vector2 prev = from;
			for (int i = 1; i <= nodes; i++) {
				float swing = i == nodes ? 0f : (Hash(seed * 31 + i) - 0.5f) * 16f;
				Vector2 next = Vector2.Lerp(from, to, i / (float)nodes) + side * swing;
				PixelLine(sb, prev, next, glow);
				PixelLine(sb, prev + side * 2f, next + side * 2f, core);
				prev = next;
			}
		}

		/// <summary>An expanding circle of 2x2 blocks with a pale leading edge.</summary>
		public static void PixelRing(SpriteBatch sb, Vector2 center, float radius, Color color, float alpha) {
			if (radius < 4f) return;
			int count = Math.Max(12, (int)(MathHelper.TwoPi * radius / 5f));
			Color glow = color with { A = 0 } * alpha, edge = Color.Lerp(color, Color.White, 0.7f) with { A = 0 } * alpha;
			for (int i = 0; i < count; i++) {
				if (Hash(i * 7 + (int)radius / 6) < 0.18f) continue;
				float ang = i * MathHelper.TwoPi / count;
				Vector2 dir = new(MathF.Cos(ang), MathF.Sin(ang));
				Block(sb, center + dir * radius, edge);
				Block(sb, center + dir * (radius - 3f), glow);
			}
		}

		private static float Hash(int n) {
			uint h = (uint)n * 2654435761u;
			h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
			return (h & 0xFFFF) / 65535f;
		}
	}
}
