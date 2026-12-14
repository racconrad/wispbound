using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Wispbound.Common.Vfx.Kit;

namespace Wispbound.Common.Vfx;

internal enum VfxBeat { Spawn, Impact, Death, Intro, Phase, Dissolve }

internal sealed class VfxBurst
{
	private const int Capacity = 84;
	private readonly Burst[] bursts = new Burst[Capacity];
	private int nextSlot;

	private struct Burst
	{
		public Vector2 Center;
		public Color Color;
		public float Radius;
		public int Age;
		public int Lifetime;
		public VfxBeat Beat;
		public VfxStyle Style;
	}

	public bool Active { get; private set; }

	public void Add(Vector2 center, Color color, float radius, VfxBeat beat, VfxStyle style = VfxStyle.Default) {
		var (lifetime, dust, speed, scale) = beat switch {
			VfxBeat.Spawn => (14, 4, 2.4f, 0.92f),
			VfxBeat.Impact => (18, 7, 4.2f, 1.08f),
			_ => (24, 11, 4f, 1.12f),
		};

		bursts[nextSlot] = new Burst { Center = center, Color = color, Radius = radius, Beat = beat, Style = style, Lifetime = lifetime };
		nextSlot = (nextSlot + 1) % Capacity;
		Active = true;

		VfxProfile.EmitBurstDust(style, center, color, radius, dust, speed, scale, 0f);
		VfxOrchestra.Play(center, Vector2.Zero, style, beat);
		if (beat is VfxBeat.Impact or VfxBeat.Death)
			EmitParticles(style, center, color, radius, beat == VfxBeat.Death);
	}

	public void Clear() {
		Array.Clear(bursts);
		nextSlot = 0;
		Active = false;
	}

	public void Update() {
		if (!Active) return;
		Active = false;
		foreach (ref Burst b in bursts.AsSpan()) {
			if (b.Lifetime == 0) continue;
			if (++b.Age >= b.Lifetime) b = default;
			else Active = true;
		}
	}

	public void Draw(SpriteBatch batch) {
		foreach (ref readonly Burst b in bursts.AsSpan()) {
			if (b.Lifetime == 0 || !VfxArt.Visible(b.Center, b.Radius * 2f + 70f)) continue;
			float progress = b.Age / (float)b.Lifetime;
			float fade = 1f - progress;
			Vector2 pos = b.Center - Main.screenPosition;
			float ease = 1f - fade * fade;
			float angle = progress * 1.5f;

			if (!VfxProfile.DrawBurst(b.Style, batch, pos, b.Color, b.Radius, progress, fade))
				DrawWave(batch, pos, b, ease, angle, fade);
		}
	}

	private static void EmitParticles(VfxStyle style, Vector2 c, Color color, float radius, bool death) {
		int n = death ? 4 : 2;
		switch (style) {
			case VfxStyle.Haunt:
				for (int i = 0; i < n; i++)
					new GlowParticle(c, new Vector2(Main.rand.NextFloat(-2f, 2f), -Main.rand.NextFloat(1.2f, 3f)), color, 0.78f, 18, 0.93f, -0.02f).Emit();
				if (death) new RibbonParticle(c, Main.rand.NextVector2CircularEdge(3f, 3f), color, 6f, 18, 0.1f).Emit();
				break;
			case VfxStyle.Spore:
				for (int i = 0; i < n; i++)
					new SmokeParticle(c, Main.rand.NextVector2Circular(2.4f, 1.8f), color, 0.5f, 1.35f, 24, 0.91f, 0.03f, additive: true).Emit();
				break;
			case VfxStyle.Shard:
				for (int i = 0; i < n; i++)
					new ShardParticle(c, Main.rand.NextVector2CircularEdge(4f, 4f), color, 0.85f, 16, 0.9f, 0.04f).Emit();
				break;
			case VfxStyle.Static:
				for (int i = 0; i < n + 1; i++)
					new SparkParticle(c, Main.rand.NextVector2CircularEdge(5.8f, 5.8f), color, 0.9f, 12, 0.86f).Emit();
				break;
			case VfxStyle.Void:
				new RingParticle(c, color, radius * 1.15f, 4f, 15, darkCore: true).Emit();
				for (int i = 0; i < n; i++) {
					Vector2 off = Main.rand.NextVector2CircularEdge(radius * 0.9f, radius * 0.9f);
					new GlowParticle(c + off, -off * 0.12f, color, 0.75f, 14, 0.9f).Emit();
				}
				break;
		}
	}

	private static void DrawWave(SpriteBatch batch, Vector2 pos, in Burst b, float ease, float angle, float fade) {
		float radius = b.Radius * (0.16f + 0.84f * ease);
		VfxArt.Ring(batch, pos, b.Color, angle, radius, fade * 0.72f);
		if (b.Beat != VfxBeat.Spawn)
			VfxArt.Ring(batch, pos, b.Color, -angle, radius * 0.7f, fade * 0.28f);
		if (fade < 0.64f) return;

		float flash = (fade - 0.64f) * 1.6f;
		Vector2 size = new(b.Radius * 2f, b.Radius * 0.82f);
		VfxArt.Flare(batch, pos, b.Color, angle, size, flash);
		VfxArt.Flare(batch, pos, b.Color, angle + MathHelper.PiOver2, size, flash);
	}
}
