using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx.Bosses;

// What an entrance scene draws with. Positions are screen pixels; sprites are drawn at their real size.
internal sealed partial class IntroStage(SpriteBatch batch, NPC boss, int age, Color color)
{
	public int T => age;
	public NPC Actor => boss;
	public Color Color => color;
	public Vector2 Boss => boss.Center - Main.screenPosition;
	public Vector2 Player => Main.LocalPlayer.Center - Main.screenPosition;
	private float Fade => Math.Min(Math.Clamp(age / 10f, 0f, 1f), Math.Clamp((135 - age) / 30f, 0f, 1f));

	// Eased progress from one tick to another: 0 before, 1 after.
	public float P(float from, float to) {
		float p = Math.Clamp((age - from) / (to - from), 0f, 1f);
		return p * p * (3f - 2f * p);
	}

	// A fixed random number for the i-th actor, so it keeps its place between frames.
	public static float Seed(int i) {
		float v = MathF.Sin(i * 12.9898f + 4.1414f) * 43758.547f;
		return v - MathF.Floor(v);
	}

	public static Vector2 Around(float angle, float radius) => angle.ToRotationVector2() * radius;

	public void Npc(int type, Vector2 at, float rotation = 0f, float alpha = 1f, int frame = 0, bool flip = false, Color? tint = null) {
		Main.instance.LoadNPC(type);
		Sheet(TextureAssets.Npc[type].Value, Main.npcFrameCount[type], frame, at, rotation, alpha, flip, tint);
	}

	public void Proj(int type, Vector2 at, float rotation = 0f, float alpha = 1f, int frame = 0, Color? tint = null) {
		Main.instance.LoadProjectile(type);
		Sheet(TextureAssets.Projectile[type].Value, Main.projFrames[type], frame, at, rotation, alpha, false, tint);
	}

	public void Item(int type, Vector2 at, float rotation = 0f, float alpha = 1f, Color? tint = null) {
		Main.instance.LoadItem(type);
		Sheet(TextureAssets.Item[type].Value, 1, 0, at, rotation, alpha, false, tint);
	}

	public void Own(string path, Vector2 at, float rotation = 0f, float alpha = 1f, int frames = 1, int frame = 0) =>
		Sheet(ModContent.Request<Texture2D>("Wispbound/Content/" + path, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value,
			frames, frame, at, rotation, alpha, false, null);

	private void Sheet(Texture2D texture, int frames, int frame, Vector2 at, float rotation, float alpha, bool flip, Color? tint) {
		int count = Math.Max(1, frames), height = texture.Height / count;
		Rectangle source = new(0, height * (Math.Abs(frame) % count), texture.Width, height);
		batch.Draw(texture, at, source, (tint ?? Color.White) * (alpha * Fade), rotation, source.Size() * 0.5f, 1f,
			flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
	}

	public void Line(Vector2 from, Vector2 to, float width, Color tint, float alpha = 1f) {
		Vector2 d = to - from;
		batch.Draw(TextureAssets.MagicPixel.Value, from, new Rectangle(0, 0, 1, 1), tint * (alpha * Fade), d.ToRotation(),
			new Vector2(0f, 0.5f), new Vector2(d.Length(), width), SpriteEffects.None, 0f);
	}

	public void Box(float x, float y, float width, float height, Color tint, float alpha = 1f) =>
		batch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x, (int)y, (int)width, (int)height), new Rectangle(0, 0, 1, 1), tint * (alpha * Fade));

	// A filled ellipse in two-pixel rows.
	public void Disc(Vector2 center, float radius, Color tint, float alpha = 1f, float squash = 1f) {
		float tall = radius * squash;
		for (float y = -tall; y < tall; y += 2f) {
			float half = radius * MathF.Sqrt(Math.Max(0f, 1f - y * y / (tall * tall)));
			Box(center.X - half, center.Y + y, half * 2f, 2f, tint, alpha);
		}
	}

	public void Ring(Vector2 center, float radius, float width, Color tint, float alpha = 1f) =>
		VfxArt.SoftRing(batch, center, tint, radius, width * 2f, alpha * Fade, 0f, Vector2.One);

	// Jagged lightning that changes shape every few ticks.
	public void Bolt(Vector2 from, Vector2 to, int seed, Color tint, float alpha = 1f) {
		Vector2 last = from, side = (to - from).SafeNormalize(Vector2.UnitY).RotatedBy(MathHelper.PiOver2);
		for (int i = 1; i <= 10; i++) {
			Vector2 next = Vector2.Lerp(from, to, i / 10f) + side * (i == 10 ? 0f : (Seed(seed * 31 + i + age / 4) - 0.5f) * 70f);
			Line(last, next, 8f, tint, alpha * 0.5f);
			Line(last, next, 3f, Color.White, alpha);
			last = next;
		}
	}

	public void Glow(Vector2 at, float radius, Color tint, float strength = 1f) => VfxTextures.Bloom(batch, at, tint, radius, strength * Fade);
}
