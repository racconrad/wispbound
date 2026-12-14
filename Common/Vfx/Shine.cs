using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Wispbound.Common.Vfx;

// Shared light for sprites: real Terraria lighting around them and a faint additive copy of the sprite on top. The colour is read once from the texture itself.
internal static class Shine
{
	private static readonly Dictionary<Texture2D, Color> Colors = new();

	// Average of the texture's bright, saturated pixels, pushed toward full brightness: the colour its light should be.
	public static Color Of(Texture2D texture) {
		if (Colors.TryGetValue(texture, out Color cached)) return cached;
		Color[] data = new Color[texture.Width * texture.Height];
		texture.GetData(data);
		Vector3 sum = Vector3.Zero;
		float weight = 0f;
		foreach (Color c in data) {
			if (c.A < 128) continue;
			Vector3 v = c.ToVector3();
			float max = Math.Max(v.X, Math.Max(v.Y, v.Z)), min = Math.Min(v.X, Math.Min(v.Y, v.Z));
			float w = max * max * (0.2f + max - min); // bright and coloured pixels decide
			sum += v * w;
			weight += w;
		}
		Vector3 avg = weight > 0f ? sum / weight : Vector3.One;
		float peak = Math.Max(avg.X, Math.Max(avg.Y, avg.Z));
		Color result = peak > 0.01f ? new Color(avg / peak) : Color.White;
		Colors[texture] = result;
		return result;
	}


	// Reading a texture back stalls the graphics card, so every mod creature and projectile is read while loading.
	public static void Warm(Mod mod) => Main.QueueMainThreadAction(() => {
		foreach (ModNPC npc in mod.GetContent<ModNPC>()) Warm(npc.Texture);
		foreach (ModProjectile projectile in mod.GetContent<ModProjectile>()) Warm(projectile.Texture);
	});

	private static void Warm(string path) {
		if (ModContent.HasAsset(path) && !path.StartsWith("Terraria/", StringComparison.Ordinal))
			Of(ModContent.Request<Texture2D>(path, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value);
	}

	// Light the way Terraria lights glowing things: real tile light around the entity, no drawn bloom.
	public static void Light(Vector2 worldPos, Color color, float strength) =>
		Lighting.AddLight(worldPos, color.ToVector3() * strength * 0.5f);

	// Faint additive copy of the sprite: its bright parts read as light.
	public static void Overlay(SpriteBatch batch, Texture2D texture, Vector2 screenPos, Rectangle frame, Color color, float rotation,
		Vector2 origin, float scale, SpriteEffects effects, float strength, int seed) {
		batch.Draw(texture, screenPos, frame, (color with { A = 0 }) * strength * 0.18f, rotation, origin, scale, effects, 0f);
	}

	// True if the mod type draws itself (overrides PreDraw): then only the halo is safe, its texture may not be its look.
	// Asked for every projectile drawn each frame: the reflection answer is cached per type.
	private static readonly System.Collections.Generic.Dictionary<Type, bool> DrawsItselfCache = new();

	public static bool DrawsItself(Type type, Type baseType) {
		if (DrawsItselfCache.TryGetValue(type, out bool known)) return known;
		var method = type.GetMethod("PreDraw");
		bool draws = method != null && method.DeclaringType != baseType;
		DrawsItselfCache[type] = draws;
		return draws;
	}
}
