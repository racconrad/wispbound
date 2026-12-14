using Terraria.ModLoader;
using ReLogic.Content;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Utilities;

namespace Wispbound.Common.Vfx;

internal static class VfxArt
{
	private const int DustPerTick = 144;
	private const int AmbientDustPerTick = 36;
	private static readonly UnifiedRandom Random = new();
	private static int dustLeft;
	private static int ambientLeft;
	private static ulong dustTick = ulong.MaxValue;

	public static bool Visible(Vector2 center, float margin) {
		if (Main.dedServ) return false;
		Vector2 pos = center - Main.screenPosition;
		return pos.X >= -margin && pos.X <= Main.screenWidth + margin
			&& pos.Y >= -margin && pos.Y <= Main.screenHeight + margin;
	}

	public static void Flare(SpriteBatch batch, Vector2 pos, Color color, float angle, Vector2 size, float strength) =>
		Draw(batch, VfxTextures.SoftGlow.Value, pos, color, angle, size, strength);

	public static void Ring(SpriteBatch batch, Vector2 pos, Color color, float angle, float radius, float strength) =>
		SoftRing(batch, pos, color, radius, Math.Max(2f, radius * 0.14f), strength, angle, Vector2.One);

	// Vanilla Extra_197 is a bright core fading out on both sides over black, so it is drawn additively:
	// lines get soft edges instead of the hard, clipped look of a stretched pixel.
	private const float BandCore = 32f;

	public static void Line(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float strength) {
		if (strength <= 0f) return;
		Vector2 span = to - from;
		float len = span.Length();
		if (len < 0.5f) return;
		Texture2D band = TextureAssets.Extra[197].Value;
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		batch.Draw(band, from, null, light, span.ToRotation(), new Vector2(0f, band.Height * 0.5f),
			new Vector2(len / band.Width, Math.Max(1f, width) / BandCore), SpriteEffects.None, 0f);
	}


	// A line with rounded ends, for beams: Line alone stops in a straight cut.
	public static void Beam(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float strength) {
		Line(batch, from, to, color, width, strength);
		Caps(batch, from, to, color, width, strength);
	}

	public static void Caps(SpriteBatch batch, Vector2 from, Vector2 to, Color color, float width, float strength) {
		if (strength <= 0f) return;
		cap ??= ModContent.Request<Texture2D>("Wispbound/Assets/Vfx/BeamCap", AssetRequestMode.ImmediateLoad);
		Texture2D tex = cap.Value;
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		float angle = (to - from).ToRotation();
		Vector2 origin = new(0f, tex.Height * 0.5f), scale = new Vector2(0.5f, 1f) * (Math.Max(1f, width) / BandCore);
		batch.Draw(tex, to, null, light, angle, origin, scale, SpriteEffects.None, 0f);
		batch.Draw(tex, from, null, light, angle + MathHelper.Pi, origin, scale, SpriteEffects.None, 0f);
	}

	// Line width over radius of each cell in Rings.png, in sheet order.
	private static readonly float[] RingRatios = { 0.02f, 0.03f, 0.045f, 0.06f, 0.08f, 0.1f, 0.12f, 0.15f, 0.18f, 0.22f, 0.27f, 0.33f };
	private const int RingCell = 256, RingColumns = 4;
	private const float RingEdge = 126f;
	private static Asset<Texture2D> rings, cap;

	// One baked sprite per ring: a ring made of line segments shows a wedge-shaped gap at every joint.
	public static void SoftRing(SpriteBatch batch, Vector2 pos, Color color, float radius, float width, float strength,
		float angle, Vector2 aspect) {
		if (strength <= 0f || radius < 1f) return;
		rings ??= ModContent.Request<Texture2D>("Wispbound/Assets/Vfx/Rings", AssetRequestMode.ImmediateLoad);
		float ratio = width / radius;
		int cell = 0;
		for (int i = 1; i < RingRatios.Length; i++)
			if (Math.Abs(RingRatios[i] - ratio) < Math.Abs(RingRatios[cell] - ratio)) cell = i;
		Rectangle source = new(cell % RingColumns * RingCell, cell / RingColumns * RingCell, RingCell, RingCell);
		float bakedRadius = RingEdge / (1f + 4f * RingRatios[cell]);
		batch.Draw(rings.Value, pos, source, new Color(color.R, color.G, color.B, 0) * strength, angle,
			new Vector2(RingCell * 0.5f), aspect * (radius / bakedRadius), SpriteEffects.None, 0f);
	}

	// A small round mote of light (was a diamond outline: the mod draws no rhombus shapes). thickness is unused by a ring.
	public static void Mote(SpriteBatch batch, Vector2 pos, Color color, float angle, float radius, float thickness, float strength) {
		if (strength <= 0f || radius < 1f) return;
		Ring(batch, pos, color, angle, radius * 0.8f, strength);
	}

	public static void DarkRing(SpriteBatch batch, Vector2 pos, float angle, float radius, float strength) {
		if (strength <= 0f || radius < 1f) return;
		Texture2D tex = TextureAssets.Extra[174].Value;
		Vector2 dims = tex.Size();
		Color dark = new Color(10, 4, 18) * strength;
		batch.Draw(tex, pos, null, dark, angle, dims * 0.5f, new Vector2(radius * 2f) / dims, SpriteEffects.None, 0f);
	}

	private static void Draw(SpriteBatch batch, Texture2D texture, Vector2 pos, Color color, float angle,
		Vector2 size, float strength) {
		if (strength <= 0f) return;
		Vector2 dimensions = texture.Size();
		// Alpha-zero RGB adds light without ending Terraria's premultiplied batch.
		Color light = new Color(color.R, color.G, color.B, 0) * strength;
		batch.Draw(texture, pos, null, light, angle, dimensions * 0.5f, size / dimensions, SpriteEffects.None, 0f);
	}

	public static bool TryTakeDust(Vector2 center, float margin, int count, bool ambient) {
		if (!Visible(center, margin) || ambient && !Config.Effects.Ambient || !Config.Effects.Roll()) return false;
		if (dustTick != Main.GameUpdateCount) {
			dustTick = Main.GameUpdateCount;
			dustLeft = DustPerTick;
			ambientLeft = AmbientDustPerTick;
		}
		int avail = ambient ? Math.Min(dustLeft, ambientLeft) : dustLeft;
		if (avail < count) return false;
		dustLeft -= count;
		if (ambient) ambientLeft -= count;
		return true;
	}

	public static void SpawnDust(Vector2 pos, Vector2 vel, int dustType, Color color, float scale, bool ambient = true, bool noGravity = true) {
		if (!TryTakeDust(pos, 120f, 1, ambient)) return;
		Dust dust = Dust.NewDustPerfect(pos, dustType, vel, 0, color, scale);
		dust.noGravity = noGravity;
	}

	public static void DustBurst(Vector2 center, Color color, int count, float spread, float speed,
		float scale, float lift = 0f, bool ambient = false) {
		if (!Visible(center, spread + 120f)) return;
		if (dustTick != Main.GameUpdateCount) {
			dustTick = Main.GameUpdateCount;
			dustLeft = DustPerTick;
			ambientLeft = AmbientDustPerTick;
		}
		count = Math.Min(count, ambient ? Math.Min(dustLeft, ambientLeft) : dustLeft);
		dustLeft -= count;
		if (ambient) ambientLeft -= count;
		for (int i = 0; i < count; i++) {
			Vector2 dir = Random.NextFloat(MathHelper.TwoPi).ToRotationVector2();
			Dust dust = Dust.NewDustPerfect(center + dir * (spread * Random.NextFloat()),
				DustID.TintableDustLighted, dir * (speed * Random.NextFloat(0.28f, 1f)) - Vector2.UnitY * lift,
				0, color, scale * Random.NextFloat(0.7f, 1.25f));
			dust.noGravity = true;
		}
	}
}
